namespace MidiMusicTheoryAnalyzer.Api.Models;

/// <summary>
/// The types of contrapuntal motion. Similar and parallel are considered distinct, exclusive types of motion.
/// </summary>
public enum ContrapuntalMotion
{
    Oblique,
    Similar,
    Parallel,
    Contrary,
}

/// <summary>The interval (in positive or negative half steps) from the previous note to the note at <paramref name="Tick"/>.</summary>
public readonly record struct IntervalEvent(int Interval, long Tick);

/// <summary>A <see cref="ContrapuntalMotion"/> occurring at a specific time.</summary>
public readonly record struct MotionEvent(ContrapuntalMotion Motion, long Tick);

/// <summary>The counterpoint analysis of two MIDI tracks.</summary>
public sealed record TrackPairAnalysis(
    int TrackNumber,
    int ComparisonTrackNumber,
    string FileName,
    IReadOnlyList<MotionEvent> MotionEvents,
    long Ticks);
