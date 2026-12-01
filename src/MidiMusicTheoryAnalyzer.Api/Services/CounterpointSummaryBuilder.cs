using MidiMusicTheoryAnalyzer.Api.Models;

namespace MidiMusicTheoryAnalyzer.Api.Services;

/// <summary>Reduces track-pair analyses to the totals and histogram shown to the user.</summary>
public sealed class CounterpointSummaryBuilder
{
    private const int HistogramBinSize = 10;
    private const int HistogramBinCount = 100 / HistogramBinSize;

    public CounterpointSummary Build(
        IReadOnlyList<string> fileNames, IReadOnlyList<string> warnings, IReadOnlyList<TrackPairAnalysis> analyses) =>
        new(fileNames, warnings, CountTotals(analyses), BuildHistogram(analyses));

    /// <summary>Parallel events are not part of any total: only the histogram's similar series includes them.</summary>
    private static MotionTotals CountTotals(IReadOnlyList<TrackPairAnalysis> analyses)
    {
        var events = analyses.SelectMany(analysis => analysis.MotionEvents).ToList();
        return new MotionTotals(
            events.Count(e => e.Motion == ContrapuntalMotion.Contrary),
            events.Count(e => e.Motion == ContrapuntalMotion.Similar),
            events.Count(e => e.Motion == ContrapuntalMotion.Oblique));
    }

    private static List<HistogramBin> BuildHistogram(IReadOnlyList<TrackPairAnalysis> analyses)
    {
        var contrary = new int[HistogramBinCount];
        var similar = new int[HistogramBinCount];
        var oblique = new int[HistogramBinCount];
        foreach (var analysis in analyses)
        {
            foreach (var motionEvent in analysis.MotionEvents)
            {
                var series = motionEvent.Motion switch
                {
                    ContrapuntalMotion.Contrary => contrary,
                    ContrapuntalMotion.Oblique => oblique,
                    _ => similar,
                };
                series[GetBin(motionEvent.Tick / (double)analysis.Ticks * 100.0)]++;
            }
        }

        return Enumerable.Range(0, HistogramBinCount)
            .Select(bin => new HistogramBin(
                bin * HistogramBinSize, (bin + 1) * HistogramBinSize, contrary[bin], similar[bin], oblique[bin]))
            .ToList();
    }

    private static int GetBin(double normalizedTiming) =>
        Math.Min((int)(normalizedTiming / HistogramBinSize), HistogramBinCount - 1);
}
