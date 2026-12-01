
using MidiMusicTheoryAnalyzer.Api.Models;

namespace MidiMusicTheoryAnalyzer.Tests
{
    public class PitchClassSetTests
    {
        private const int C4 = 60;
        private const int D4 = 62;
        private const int E4 = 64;
        private const int G4 = 67;
        private const int B4 = 71;
        private const int C5 = 72;

        [Fact]
        public void FromNotes_ignores_the_octave_of_each_note()
        {
            Assert.Equal(PitchClassSet.FromNotes(C4, E4), PitchClassSet.FromNotes(C5, E4, C4));
        }

        [Fact]
        public void IsEmpty_is_true_only_when_no_note_is_sounding()
        {
            Assert.True(PitchClassSet.Empty.IsEmpty);
            Assert.True(PitchClassSet.FromNotes().IsEmpty);
            Assert.False(PitchClassSet.FromNotes(C4).IsEmpty);
        }

        [Theory]
        [InlineData(new int[0], false)]
        [InlineData(new[] { C4 }, true)]
        [InlineData(new[] { C4, C5 }, true)]
        [InlineData(new[] { C4, E4 }, false)]
        public void IsSinglePitchClass_is_true_when_every_note_has_the_same_name(int[] notes, bool expected)
        {
            Assert.Equal(expected, PitchClassSet.FromNotes(notes).IsSinglePitchClass);
        }

        [Theory]
        [InlineData(4, true)] // C up to E
        [InlineData(3, true)] // E up to G
        [InlineData(7, true)] // C up to G
        [InlineData(5, true)] // G up to C: an interval and its inversion are the same once octaves are ignored
        [InlineData(1, false)]
        [InlineData(2, false)]
        [InlineData(6,false)]
        public void ContainsInterval_finds_the_interval_between_any_two_notes(int semitones, bool expected)
        {
            Assert.Equal(expected, PitchClassSet.FromNotes(C4, E4, G4).ContainsInterval(semitones));
        }

        [Theory]
        [InlineData(-4)]
        [InlineData(16)]
        [InlineData(-8)]
        public void ContainsInterval_treats_descending_and_compound_intervals_as_their_simple_form(int semitones)
        {
            Assert.True(PitchClassSet.FromNotes(C4, E4).ContainsInterval(semitones));
        }

        [Fact]
        public void ContainsInterval_finds_a_unison_when_any_note_is_sounding()
        {
            Assert.True(PitchClassSet.FromNotes(C4).ContainsInterval(0));
            Assert.True(PitchClassSet.FromNotes(C4).ContainsInterval(12));
            Assert.False(PitchClassSet.Empty.ContainsInterval(0));
        }

        [Theory]
        [InlineData(new[] { C4, D4 }, true)] // major second
        [InlineData(new[] { B4, C5 }, true)] // minor second
        [InlineData(new[] { C4, B4 }, true)] // major seventh, the inversion of a minor second
        [InlineData(new[] { C4, E4, G4 }, false)]
        [InlineData(new[] { C4 }, false)]
        public void ContainsSecond_is_true_when_two_notes_are_a_second_or_a_seventh_apart(int[] notes, bool expected)
        {
            Assert.Equal(expected, PitchClassSet.FromNotes(notes).ContainsSecond);
        }
    }
}
