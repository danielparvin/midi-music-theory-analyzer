namespace MidiMusicTheoryAnalyzer.Api.Models;

/// <summary>The result of analyzing every file in an upload. This is what the client renders and saves.</summary>
/// <param name="FileNames">Every MIDI file in the upload, sorted by name.</param>
/// <param name="Warnings">Problems with individual files that did not stop the rest of the analysis.</param>
public sealed record CounterpointSummary(
    IReadOnlyList<string> FileNames,
    IReadOnlyList<string> Warnings,
    MotionTotals Totals,
    IReadOnlyList<HistogramBin> Histogram);

public sealed record MotionTotals(long Contrary, long Similar, long Oblique);

/// <summary>Event counts for one slice of the pieces' normalized length.</summary>
/// <param name="Start">Start of the bin, as a percentage of total length.</param>
/// <param name="End">End of the bin, as a percentage of total length.</param>
public sealed record HistogramBin(double Start, double End, int Contrary, int Similar, int Oblique);
