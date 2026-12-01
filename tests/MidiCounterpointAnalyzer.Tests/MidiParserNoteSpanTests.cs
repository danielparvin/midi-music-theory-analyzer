using MidiMusicTheoryAnalyzer.Api.Midi;

using static MidiMusicTheoryAnalyzer.Tests.MidiFileBuilder;

namespace MidiMusicTheoryAnalyzer.Tests
{
    public class MidiParserNoteSpanTests
    {
        private readonly MidiParser parser = new();

        private IReadOnlyList<NoteSpan> ParseSpans(params byte[] trackContent) => parser.Parse(File(Chunk("MTrk", [.. trackContent, .. EndOfTrack]))).Tracks.Single().Spans;

        [Fact]
        public void Parse_ends_each_note_at_its_note_off()
        {
            var track = parser.Parse(File(HeldNotes((60, 0, 10), (64, 10, 30)))).Tracks.Single();

            Assert.Equal([new NoteSpan(60, 0, 0, 10), new NoteSpan(64, 0, 10, 30)], track.Spans);
        }

        [Fact]
        public void Parse_ends_a_note_at_a_note_on_with_zero_velocity()
        {
            var spans = ParseSpans(0x00, 0x90, 60, 0x40, 0x0A, 0x90, 60, 0x00);

            Assert.Equal([new NoteSpan(60, 0, 0, 10)], spans);
        }

        [Fact]
        public void Parse_ends_a_note_at_the_end_of_the_track_when_it_is_never_released()
        {
            // The End of Track event comes 16 ticks after the note starts.
            byte[] content = [0x00, 0x90, 60, 0x40, 0x10, 0xFF, 0x2F, 0x00];

            var track = parser.Parse(File(Chunk("MTrk", content))).Tracks.Single();

            Assert.Equal([new NoteSpan(60, 0, 0, 16)], track.Spans);
        }

        [Fact]
        public void Parse_keeps_a_note_sounding_until_its_last_note_off_when_it_is_struck_twice()
        {
            // Note On at 0 and 5, Note Off at 10 and 20.
            var spans = ParseSpans(0x00, 0x90, 60, 0x40, 0x05, 0x90, 60, 0x40, 0x05, 0x80, 60, 0x40, 0x0A, 0x80, 60, 0x40);

            Assert.Equal([new NoteSpan(60, 0, 0, 10), new NoteSpan(60, 0, 5, 20)], spans);
        }

        [Fact]
        public void Parse_releases_only_the_note_on_the_same_channel()
        {
            // The same note starts on channels 0 and 1. Channel 1 releases it at tick 5, channel 0 at tick 9.
            var spans = ParseSpans(0x00, 0x90, 60, 0x40, 0x00, 0x91, 60, 0x40, 0x05, 0x81, 60, 0x40, 0x04, 0x80, 60, 0x40);

            Assert.Equal([new NoteSpan(60, 1, 0, 5), new NoteSpan(60, 0, 0, 9)], spans);
        }

        [Fact]
        public void Parse_releases_only_the_note_in_the_same_octave()
        {
            // C4 and C5 start together. C5 is released at tick 5, C4 at tick 9.
            var spans = ParseSpans(0x00, 0x90, 60, 0x40, 0x00, 0x90, 72, 0x40, 0x05, 0x80, 72, 0x40, 0x04, 0x80, 60, 0x40);

            Assert.Equal([new NoteSpan(72, 0, 0, 5), new NoteSpan(60, 0, 0, 9)], spans);
        }

        [Fact]
        public void Parse_ignores_a_note_off_if_the_note_is_not_sounding()
        {
            Assert.Empty(ParseSpans(0x05, 0x80, 60, 0x40));
        }

        [Theory]
        [InlineData(1, false)]
        [InlineData(2, true)]
        public void Parse_marks_the_tracks_as_sequential_when_the_file_is_format_2(int format, bool expected)
        {
            var file = Concat(Header(2, format), Track((60, 0)), Track((62, 0)));

            Assert.Equal(expected, parser.Parse(file).TracksAreSequential);
        }
    }
}
