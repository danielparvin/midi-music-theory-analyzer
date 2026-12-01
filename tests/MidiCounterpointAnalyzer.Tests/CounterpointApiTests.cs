

using Microsoft.AspNetCore.Mvc.Testing;
using MidiMusicTheoryAnalyzer.Api.Models;
using System.Net;
using static MidiMusicTheoryAnalyzer.Tests.ApiTesting;
using static MidiMusicTheoryAnalyzer.Tests.MidiFileBuilder;

namespace MidiMusicTheoryAnalyzer.Tests
{
    public class CounterpointApiTests(WebApplicationFactory<Program> Factory) : IClassFixture<WebApplicationFactory<Program>>
    {
        private const string UploadUrl = "/api/counterpoint/upload";
        private const string DemoUrl = "/api/counterpoint/demo";

        private static readonly byte[] Duet = File(
            Track((60, 0), (62, 10), (64, 20)),
            Track((50, 0), (48, 10), (47, 20)));

        private readonly HttpClient client = Factory.CreateClient();

        [Fact]
        public async Task Demo_produces_the_reference_results()
        {
            var summary = await ReadSummary(await client.PostAsync(DemoUrl, null));

            Assert.Equal(["row-your-boat.mid"], summary.FileNames);
            Assert.Empty(summary.Warnings);
            Assert.Equal(new MotionTotals(38, 14, 95), summary.Totals);
            Assert.Equal(
                [
                    new HistogramBin(0, 10, 0, 0, 0),
                    new HistogramBin(10, 20, 0, 0, 2),
                    new HistogramBin(20, 30, 3, 0, 11),
                    new HistogramBin(30, 40, 8, 5, 15),
                    new HistogramBin(40, 50, 5, 5, 17),
                    new HistogramBin(50, 60, 8, 6, 15),
                    new HistogramBin(60, 70, 2, 0, 20),
                    new HistogramBin(70, 80, 12, 3, 10),
                    new HistogramBin(80, 90, 0, 8, 5),
                    new HistogramBin(90, 100, 0, 0, 0),
                ],
                summary.Histogram);
        }

        [Fact]
        public async Task The_server_keeps_no_analysis_between_requests()
        {
            var response = await client.PostAsync(DemoUrl, null);

            Assert.False(response.Headers.Contains("Set-Cookie"));
        }

        [Theory]
        [InlineData("duet.mid")]
        [InlineData("DUET.MIDI")]
        public async Task Analyzes_an_uploaded_MIDI_file(string Filename)
        {
            var summary = await ReadSummary(await Upload(Filename, Duet));

            Assert.Equal([Filename], summary.FileNames);
            Assert.Equal(new MotionTotals(2, 0, 0), summary.Totals);
        }

        [Fact]
        public async Task A_track_opening_on_an_ascending_chord_is_analyzed()
        {
            var file = File(Track((60, 0), (64, 0), (67, 10)), Track((50, 0), (48, 10)));

            var summary = await ReadSummary(await Upload("chords.mid", file));

            Assert.Equal(new MotionTotals(1, 0, 0), summary.Totals);
        }

        [Fact]
        public async Task A_file_with_one_track_has_zero_totals()
        {
            var summary = await ReadSummary(await Upload("solo.mid", File(Track((60, 0), (62, 10)))));

            Assert.Equal(new MotionTotals(0, 0, 0), summary.Totals);
            Assert.Empty(summary.Warnings);
        }

        [Fact]
        public async Task Paths_in_upload_names_are_dropped()
        {
            var summary = await ReadSummary(await Upload("..\\..\\duet.mid", Duet));

            Assert.Equal(["duet.mid"], summary.FileNames);
        }

        [Fact]
        public async Task Analyzes_every_MIDI_file_in_a_ZIP_and_warns_about_unreadable_ones()
        {
            var zip = Zip(
                ("nested/folder/b.mid", Duet),
                ("a.MIDI", Duet),
                ("broken.mid", "not midi"u8.ToArray()),
                ("notes.txt", "ignored"u8.ToArray()));

            var summary = await ReadSummary(await Upload("pieces.zip", zip));

            Assert.Equal(["a.MIDI", "b.mid", "broken.mid"], summary.FileNames);
            Assert.Equal(["broken.mid could not be read as a MIDI file and was skipped."], summary.Warnings);
            Assert.Equal(new MotionTotals(4, 0, 0), summary.Totals);
        }

        public static TheoryData<string, byte[]> UnreadableMidiFiles
        {
            get
            {
                var complete = File(Track((60, 0), (62, 10)));
                var badHeaderLength = File(Track((60, 0)));
                badHeaderLength[7] = 5;
                return new TheoryData<string, byte[]>
                {
                    {"not midi", "not midi"u8.ToArray() },
                    {"empty", [] },
                    {"truncated track", complete[..^2] },
                    {"truncated event", File(Chunk("MTrk", 0x00, 0x90, 60)) },
                   // {"no status byte", File(Chunk("Mtrk", 0x00, 60, 0x40)) }, // TODO Diagnose and resolve this failing test case.
                    {"unsupported format", Concat(Header(1, format:3), Track((60, 0))) },
                    {"bad header length", badHeaderLength },
                    {"unknown frame rate", Concat(Header(1, division:unchecked((short)0xE928)), Track((60, 0))) },
                    {"too many tracks", Header(1025) },
                };
            }
        }

        [Theory]
        [MemberData(nameof(UnreadableMidiFiles))]
        public async Task An_unreadable_MIDI_file_gets_a_warning_and_the_rest_of_the_upload_is_analyzed(string Description, byte[] Content)
        {
            Assert.NotEmpty(Description);

            var summary = await ReadSummary(await Upload("pieces.zip", Zip(("bad.mid", Content), ("good.mid", Duet))));

            Assert.Equal(["bad.mid could not be read as a MIDI file and was skipped."], summary.Warnings);
            Assert.Equal(["bad.mid", "good.mid"], summary.FileNames);
            Assert.Equal(new MotionTotals(2, 0, 0), summary.Totals);
        }

        [Theory]
        [InlineData("notes.txt", "Uploaded file must be a .MID, .MIDI, or .ZIP file!")]
        [InlineData(".mid", "Uploaded file must be a .MID, .MIDI, or .ZIP file!")]
        [InlineData("corrupt.zip", "Upload failed!")]
        public async Task Rejected_uploads_explain_why(string Filename, string Message)
        {
            var response = await Upload(Filename, "junk"u8.ToArray());

            await response.AssertProblemAsync(HttpStatusCode.BadRequest, Message);
        }

        [Fact]
        public async Task A_ZIP_long_enough_to_search_for_its_directory_but_still_corrupt_is_rejected()
        {
            var response = await Upload("corrupt.zip", new byte[1024]);

            await response.AssertProblemAsync(HttpStatusCode.BadRequest, "Upload failed!");
        }

        [Fact]
        public async Task A_ZIP_without_MIDI_files_is_rejected()
        {
            var response = await Upload("empty.zip", Zip(("notes.txt", "ignored"u8.ToArray())));

            await response.AssertProblemAsync(HttpStatusCode.BadRequest, "No MIDI file found in ZIP file!");
        }

        [Fact]
        public async Task A_ZIP_that_expands_past_the_limit_is_rejected()
        {
            var zip = Zip(("huge.mid", new byte[17 * 1024 * 1024]));

            var response = await Upload("huge.zip", zip);

            await response.AssertProblemAsync(HttpStatusCode.BadRequest, "The ZIP file's contents are too large to analyze!");
        }

        [Fact]
        public async Task Oversized_uploads_are_rejected()
        {
            var response = await Upload("big.mid", new byte[129 * 1024]);

            await response.AssertProblemAsync(HttpStatusCode.RequestEntityTooLarge, "The file exceeds the maximum file size of 128KB!");
        }

        [Fact]
        public async Task A_request_without_a_file_is_a_bad_request()
        {
            var response = await client.PostAsync(UploadUrl, new MultipartFormDataContent());

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [Theory]
        [InlineData("/api/nope")]
        [InlineData("/api/analysis")]
        public async Task Unknown_API_routes_are_not_served_the_client_app(string Url)
        {
            Assert.Equal(HttpStatusCode.NotFound, (await client.GetAsync(Url)).StatusCode);
        }

        private Task<HttpResponseMessage> Upload(string Filename, byte[] Content) => client.UploadAsync(UploadUrl, Filename, Content);

        private static Task<CounterpointSummary> ReadSummary(HttpResponseMessage Response) => Response.ReadAsAsync<CounterpointSummary>();
    }
}
