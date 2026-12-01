
using Melanchall.DryWetMidi.Core;
using MidiMusicTheoryAnalyzer.Api.Midi;
using MidiMusicTheoryAnalyzer.Api.Models;
using MidiMusicTheoryAnalyzer.Api.Services;
using static MidiMusicTheoryAnalyzer.Api.Models.DissonanceCharacteristic;

namespace MidiMusicTheoryAnalyzer.Tests
{
    public class DissonanceAnalyzerTests
    {
        private const int C4 = 60;
        private const int D4 = 62;
        private const int E4 = 64;
        private const int G4 = 67;
        private const int C5 = 72;

        private static MidiTrack Track(long Ticks, params (int Note, long Start, long End)[] Notes) => new([], Notes.Select(note => new NoteSpan(note.Note, 0, note.Start, note.End)).ToList(), Ticks);

        private static IReadOnlyList<DissonanceSegment> Analyze(params MidiTrack[] Tracks) => new DissonanceAnalyzer().Analyze("a.mid", new MidiSequence(Tracks)).Segments;

        [Theory]
        [InlineData(new int[0], Silence)]
        [InlineData(new[] { 60 }, Unison)]
        [InlineData(new[] { 60, 72 }, Unison)] // octave
        [InlineData(new[] { 60, 64, 67 }, Consonance)] // major triad
        [InlineData(new[] { 60, 66 }, Consonance)] // tritone
        [InlineData(new[] { 60, 63, 66, 69 }, Consonance)] // diminished seventh chord
        [InlineData(new[] { 60, 61 }, Dissonance)] // minor second
        [InlineData(new[] {60, 62}, Dissonance)] // major second
        [InlineData(new[] {60, 70}, Dissonance)] // minor seventh
        [InlineData(new[] {60, 71}, Dissonance)] // major seventh
        [InlineData(new[] {60, 74}, Dissonance)] // major ninth
        [InlineData(new[] {60, 64, 67, 71}, Dissonance)] // major seventh chord
        public void GetDissonanceCharacteristic_classifies_the_notes_sounding_together(int[] Notes, DissonanceCharacteristic Expected)
        {
            Assert.Equal(Expected, DissonanceAnalyzer.GetDissonanceCharacteristic(PitchClassSet.FromNotes(Notes)));
        }

        [Fact]
        public void Analyze_returns_no_segments_when_the_file_has_no_length()
        {
            Assert.Empty(Analyze());
            Assert.Empty(Analyze(Track(0)));
        }

        [Fact]
        public void Analyze_reports_silence_when_a_track_has_no_notes()
        {
            Assert.Equal([new DissonanceSegment(0, 7, Silence)], Analyze(Track(7)));
        }

        [Fact]
        public void Analyze_reports_a_single_note_as_unison_then_silence_until_the_end_of_the_file()
        {
            Assert.Equal([new DissonanceSegment(0, 4, Unison), new DissonanceSegment(4, 8, Silence)], Analyze(Track(8, (C4, 0, 4))));
        }

        [Fact]
        public void Analyze_reports_silence_before_the_first_note()
        {
            Assert.Equal([new DissonanceSegment(0, 3, Silence), new DissonanceSegment(3, 5, Unison)], Analyze(Track(5, (C4, 3, 5))));
        }

        [Fact]
        public void Analyze_keeps_the_length_of_a_rest_between_notes()
        {
            Assert.Equal([new DissonanceSegment(0, 1, Unison), new DissonanceSegment(1, 4, Silence), new DissonanceSegment(4, 5, Unison)], Analyze(Track(5, (C4, 0, 1), (E4, 4, 5))));
        }

        [Fact]
        public void Analyze_combines_the_notes_of_every_track()
        {
            Assert.Equal([new DissonanceSegment(0, 4, Consonance)], Analyze(Track(4, (C4, 0, 4)), Track(4, (E4, 0, 4)), Track(4, (G4, 0, 4))));
        }

        [Fact]
        public void Analyze_lines_up_tracks_that_start_at_different_times()
        {
            Assert.Equal([new DissonanceSegment(0, 3, Unison), new DissonanceSegment(3, 6, Dissonance)], Analyze(Track(6, (C4, 0, 6)), Track(6, (D4, 3, 6))));
        }

        [Fact]
        public void Analyze_continues_to_the_end_of_the_longest_track()
        {
            Assert.Equal([new DissonanceSegment(0, 4, Dissonance), new DissonanceSegment(4, 8, Unison)], Analyze(Track(4, (C4, 0, 4)), Track(8, (D4, 0, 8))));
        }

        [Fact]
        public void Analyze_follows_a_held_note_while_other_notes_enter_and_leave()
        {
            Assert.Equal(
                [
                new DissonanceSegment(0, 1, Unison),
                new DissonanceSegment(1, 2, Consonance),
                new DissonanceSegment(2, 3, Dissonance),
                new DissonanceSegment(3, 5, Unison),
                ],
                Analyze(Track(5, (C4, 0, 5)), Track(5, (E4, 1, 2), (D4, 2, 3))));
        }

        [Fact]
        public void Analyze_reports_the_same_note_in_two_octaves_as_unison()
        {
            Assert.Equal([new DissonanceSegment(0, 4, Unison)], Analyze(Track(4, (C4, 0, 4), (C5, 0, 4))));
        }

        [Fact]
        public void Analyze_keeps_a_note_sounding_while_it_is_still_held_in_another_octave()
        {
            // C4 stops at tick 2, but C5 keeps clashing with D4 until tick 4.
            Assert.Equal(
                [new DissonanceSegment(0, 4, Dissonance)],
                Analyze(Track(4, (C4, 0, 2), (C5, 0, 4), (D4, 0, 4))));
        }

        [Fact]
        public void Analyze_joins_neighbouring_segments_when_the_characteristic_stays_the_same()
        {
            Assert.Equal([new DissonanceSegment(0, 4, Unison)], Analyze(Track(4, (C4, 0, 2), (E4, 2, 4))));
        }

        [Fact]
        public void Analyze_ignores_a_note_that_has_no_length()
        {
            Assert.Equal([new DissonanceSegment(0, 4, Silence)], Analyze(Track(4, (C4, 2, 2))));
        }

        [Fact]
        public void Analyze_plays_the_tracks_one_after_another_when_they_are_sequential()
        {
            var sequence = new MidiSequence(
                [Track(4, (C4, 0, 2)), Track(4, (C4, 0, 4), (D4, 0, 4))], TracksAreSequential: true);

            var analysis = new DissonanceAnalyzer().Analyze("a.mid", sequence);

            Assert.Equal(8, analysis.Ticks);
            Assert.Equal(
                [new DissonanceSegment(0, 2, Unison), new DissonanceSegment(2, 4, Silence), new DissonanceSegment(4, 8, Dissonance)],
                analysis.Segments);
        }
    }
}
