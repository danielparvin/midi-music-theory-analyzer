using MidiMusicTheoryAnalyzer.Api.Midi;
using MidiMusicTheoryAnalyzer.Api.Models;

namespace MidiMusicTheoryAnalyzer.Api.Services
{
    /// <summary>
    /// Finds when the notes of a piece, across all of its tracks, are silent, in unison, consonant, or dissonant.
    /// </summary>
    public sealed class DissonanceAnalyzer
    {
        private const int PitchClassCount = 12;

        public FileDissonanceAnalysis Analyze(string FileName, MidiSequence Sequence)
        {
            var changes = new List<(long Tick, int PitchClass, int Change)>();
            var ticks = 0L;
            foreach (var track in Sequence.Tracks)
            {
                // Sequential tracks each start where the previous one ended. Tracks played together all start at zero.
                var offset = Sequence.TracksAreSequential ? ticks : 0;
                foreach (var span in track.Spans)
                {
                    changes.Add((offset + span.StartTick, span.Note % PitchClassCount, 1));
                    changes.Add((offset + span.EndTick, span.Note % PitchClassCount, -1));
                }

                ticks = Sequence.TracksAreSequential ? ticks + track.Ticks : Math.Max(ticks, track.Ticks);
            }

            return new FileDissonanceAnalysis(FileName, GetSegments(changes, ticks), ticks);
        }

        
        public static DissonanceCharacteristic GetDissonanceCharacteristic(PitchClassSet notes)
        {
            if (notes.IsEmpty)
            {
                return DissonanceCharacteristic.Silence;
            }

            if (notes.IsSinglePitchClass)
            {
                return DissonanceCharacteristic.Unison;
            }

            return notes.ContainsSecond ? DissonanceCharacteristic.Dissonance : DissonanceCharacteristic.Consonance;
        }

        private static List<DissonanceSegment> GetSegments(List<(long Tick, int PitchClass, int Change)> Changes, long Ticks)
        {
            var segments = new List<DissonanceSegment>();
            // Counts, not flags: when C4 stops while C5 is still held, C is still sounding.
            var sounding = new int[PitchClassCount];
            var segmentStart = 0L;
            foreach (var changesAtTick in Changes.GroupBy(change => change.Tick).OrderBy(group => group.Key))
            {
                AddSegment(segments, segmentStart, changesAtTick.Key, sounding);
                foreach (var (_, pitchClass, change) in changesAtTick)
                {
                    sounding[pitchClass] += change;
                }
                segmentStart = changesAtTick.Key;
            }

            // Every note has stopped by now, so this is the silence between the last note and the end of the file.
            AddSegment(segments, segmentStart, Ticks, sounding);
            return segments;
        }

        private static void AddSegment(List<DissonanceSegment> Segments, long Start, long End, int[] Sounding)
        {
            if (End <= Start)
            {
                return;
            }

            var notes = PitchClassSet.FromNotes(Enumerable.Range(0, PitchClassCount).Where(pitchClass => Sounding[pitchClass] > 0));
            var characteristic = GetDissonanceCharacteristic(notes);
            if (Segments.Count > 0 && Segments[^1].Characteristic == characteristic)
            {
                // A change of notes that doesn't change the characteristic continues the same segment.
                Segments[^1] = Segments[^1] with { EndTick = End };
            } else
            {
                Segments.Add(new DissonanceSegment(Start, End, characteristic));
            }
        }
    }
}
