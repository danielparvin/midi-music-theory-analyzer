namespace MidiMusicTheoryAnalyzer.Api.Models
{
    /// <summary>
    /// The pitch classes (C, C#, D, ... B) sounding at one moment, whatever their octave. Each pitch class is one bit, so comparing every note with every other note is a single rotate and AND.
    /// </summary>
    public readonly record struct PitchClassSet
    {
        private const int PitchClassCount = 12;
        private const int AllPitchClasses = (1 << PitchClassCount) - 1;

        // Bit 0 is C, bit 1 is C#, and so on up to bit 11 for B.
        private readonly int mask;

        private PitchClassSet(int mask) => this.mask = mask;

        public static PitchClassSet Empty => default;

        public bool IsEmpty => mask == 0;

        /// <summary>
        /// Whether every sounding note has the same name: one note, or the same note in several octaves.
        /// </summary>
        public bool IsSinglePitchClass => mask != 0 && (mask & (mask - 1)) == 0;

        /// <summary>
        /// Whether any two notes are a major or minor second apart. Octaves are ignored, so this is also true of their inversions, the minor and major seventh.
        /// </summary>
        public bool ContainsSecond => ContainsInterval(1) || ContainsInterval(2);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="notes">MIDI note numbers (0-127).</param>
        /// <returns></returns>
        public static PitchClassSet FromNotes(params IEnumerable<int> notes) => notes.Aggregate(Empty, (set, note) => set.With(note));

        /// <summary>
        /// 
        /// </summary>
        /// <param name="note">A MIDI note number (0-127).</param>
        /// <returns></returns>
        public PitchClassSet With(int note) => new(mask | (1 << (note % PitchClassCount)));

        public bool ContainsInterval(int semitones)
        {
            // -1 and 13 are both a semitone once octaves are ignored.
            var steps = ((semitones % PitchClassCount) + PitchClassCount) % PitchClassCount;
            if (steps == 0)
            {
                return !IsEmpty;
            }

            // Rotating moves every note up by the interval. A note that lands on another note is that far from it.
            var transposed = ((mask << steps) | (mask >> (PitchClassCount - steps))) & AllPitchClasses;
            return (mask & transposed) != 0;
        }
    }
}
