using MidiMusicTheoryAnalyzer.Api.Midi;
using MidiMusicTheoryAnalyzer.Api.Models;

namespace MidiMusicTheoryAnalyzer.Api.Services;

/// <summary>Performs counterpoint analysis on a MIDI file's tracks.</summary>
public sealed class CounterpointAnalyzer
{
    /// <summary>Compares each track to each other (e.g. 0:1, 0:2, 0:3, 1:2, 1:3, 2:3 for four tracks).</summary>
    public IReadOnlyList<TrackPairAnalysis> AnalyzeAllTracks(string fileName, MidiSequence sequence)
    {
        var tracks = sequence.Tracks;
        var intervals = tracks.Select(track => GetIntervalEvents(track.Notes)).ToList();
        var analyses = new List<TrackPairAnalysis>();
        for (var track = 0; track < tracks.Count; track++)
        {
            for (var comparison = track + 1; comparison < tracks.Count; comparison++)
            {
                analyses.Add(new TrackPairAnalysis(
                    track,
                    comparison,
                    fileName,
                    GetMotionEvents(intervals[track], intervals[comparison]),
                    Math.Max(tracks[track].Ticks, tracks[comparison].Ticks)));
            }
        }

        return analyses;
    }

    /// <summary>
    /// Determines the motion between two intervals. The motion is considered parallel if the two intervals
    /// are exactly the same or within a half step.
    /// </summary>
    public static ContrapuntalMotion GetContrapuntalMotion(int interval, int comparisonInterval)
    {
        var highest = Math.Max(interval, comparisonInterval);
        var lowest = Math.Min(interval, comparisonInterval);
        if (interval == 0 || comparisonInterval == 0)
        {
            return ContrapuntalMotion.Oblique;
        }

        if (interval == comparisonInterval)
        {
            return ContrapuntalMotion.Parallel;
        }

        if (highest > 0 && lowest < 0)
        {
            return ContrapuntalMotion.Contrary;
        }

        return highest - lowest == 1 ? ContrapuntalMotion.Parallel : ContrapuntalMotion.Similar;
    }

    /// <summary>
    /// Calculates the intervals from the first note to the second note, on to the last note.
    /// When a later note of a chord is higher than the one before it, it replaces that tick's interval.
    /// </summary>
    public static IReadOnlyList<IntervalEvent> GetIntervalEvents(IReadOnlyList<NotePlayedEvent> notes)
    {
        var intervals = new List<IntervalEvent>();
        for (var i = 1; i < notes.Count; i++)
        {
            var (previous, current) = (notes[i - 1], notes[i]);
            if (current.Tick > previous.Tick)
            {
                intervals.Add(new IntervalEvent(current.Note - previous.Note, current.Tick));
            }
            else if (current.Note > previous.Note && intervals.Count > 0)
            {
                // A chord on the track's first tick has no earlier note to form an interval with, so it adds nothing.
                intervals[^1] = new IntervalEvent(current.Note - previous.Note, current.Tick);
            }
        }

        return intervals;
    }

    private static List<MotionEvent> GetMotionEvents(
        IReadOnlyList<IntervalEvent> intervals, IReadOnlyList<IntervalEvent> comparisonIntervals)
    {
        var motionEvents = new List<MotionEvent>();
        var next = 0;
        var comparison = new IntervalEvent(0, -1);
        foreach (var interval in intervals)
        {
            while (next < comparisonIntervals.Count && comparison.Tick < interval.Tick)
            {
                comparison = comparisonIntervals[next++];
            }

            if (interval.Tick == comparison.Tick)
            {
                motionEvents.Add(new MotionEvent(
                    GetContrapuntalMotion(interval.Interval, comparison.Interval), comparison.Tick));
            }
        }

        return motionEvents;
    }
}
