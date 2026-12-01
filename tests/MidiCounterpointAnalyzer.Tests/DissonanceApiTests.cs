using Microsoft.AspNetCore.Mvc.Testing;
using MidiMusicTheoryAnalyzer.Api.Models;
using Xunit.Sdk;
using static MidiMusicTheoryAnalyzer.Tests.ApiTesting;
using static MidiMusicTheoryAnalyzer.Tests.MidiFileBuilder;

namespace MidiMusicTheoryAnalyzer.Tests
{
    public sealed class DissonanceApiTests(WebApplicationFactory<Program> Factory) : IClassFixture<WebApplicationFactory<Program>>
    {
        private const string UploadUrl = "/api/dissonance/upload";
        private const string DemoUrl = "/api/dissonance/demo";

        private static readonly byte[] Duet = File(HeldNotes((60, 0, 20)), HeldNotes((64, 0, 10), (62, 10, 20)));

        private readonly HttpClient client = Factory.CreateClient();

        [Fact]
        public async Task Demo_produces_the_reference_results()
        {
            var summary = await ReadSummary(await client.PostAsync(DemoUrl, null));

            Assert.Equal(["row-your-boat.mid"], summary.FileNames);
            Assert.Empty(summary.Warnings);
            Assert.Equal(new DissonanceTotals(Silence: 41, Unison: 4333, Consonance: 13407, Dissonance: 3339), summary.Totals);
        }

        [Theory]
        [InlineData("duet.mid")]
        [InlineData("DUET.MIDI")]
        public async Task Upload_reports_how_long_each_characteristic_lasts(string Filename)
        {
            var summary = await ReadSummary(await Upload(Filename, Duet));

            Assert.Equal([Filename], summary.FileNames);
            Assert.Equal(new DissonanceTotals(Silence: 0, Unison: 0, Consonance: 10, Dissonance: 10), summary.Totals);
            Assert.Equal(new DissonanceBin(0, 10, Silence: 0, Unison: 0, Consonance: 2, Dissonance: 0), summary.Histogram[0]);
            Assert.Equal(new DissonanceBin(90, 100, Silence: 0, Unison: 0, Consonance: 0, Dissonance: 2), summary.Histogram[9]);
        }

        [Fact]
        public async Task Upload_analyzes_a_file_with_one_track()
        {
            var summary = await ReadSummary(await Upload("solo.mid", File(HeldNotes((60, 0, 10), (62, 10, 20)))));

            Assert.Equal(new DissonanceTotals(Silence: 0, Unison: 20, Consonance: 0, Dissonance: 0), summary.Totals);
        }

        [Fact]
        public async Task Upload_adds_up_every_MIDI_file_in_a_ZIP_and_warns_about_unreaable_ones()
        {
            var zip = Zip(("b.mid", Duet), ("a.mid", Duet), ("broken.mid", "not midi"u8.ToArray()));

            var summary = await ReadSummary(await Upload("pieces.zip", zip));

            Assert.Equal(["a.mid", "b.mid", "broken.mid"], summary.FileNames);
            Assert.Equal(["broken.mid could not be read as a MIDI file and was skipped."], summary.Warnings);
            Assert.Equal(new DissonanceTotals(Silence: 0, Unison: 0, Consonance: 20, Dissonance: 20), summary.Totals);
        }

        [Fact]
        public async Task Upload_rejects_the_file_if_it_is_not_a_MIDI_or_ZIP_file()
        {
            var response = await Upload("notes.txt", "junk"u8.ToArray());

            await response.AssertProblemAsync(System.Net.HttpStatusCode.BadRequest, "Uploaded file must be a .MID, .MIDI, or .ZIP file!");
        }

        [Fact]
        public async Task Upload_rejects_the_file_if_it_exceeds_the_size_limit()
        {
            var response = await Upload("big.mid", new byte[129 * 1024]);

            await response.AssertProblemAsync(System.Net.HttpStatusCode.RequestEntityTooLarge, "The file exceeds the maximum file size of 128KB!");
        }

        private Task<HttpResponseMessage> Upload(string Filename, byte[] Content) => client.UploadAsync(UploadUrl, Filename, Content);

        private static Task<DissonanceSummary> ReadSummary(HttpResponseMessage Response) => Response.ReadAsAsync<DissonanceSummary>();
    }
}
