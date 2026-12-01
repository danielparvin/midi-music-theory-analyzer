using MidiMusicTheoryAnalyzer.Api.Models;
using MidiMusicTheoryAnalyzer.Api.Services;

namespace MidiMusicTheoryAnalyzer.Tests;

public class CounterpointSummaryBuilderTests
{
    private static TrackPairAnalysis Analysis(long ticks, params MotionEvent[] events) => new(0, 1, "a.mid", events, ticks);

    [Fact]
    public void Parallel_events_count_toward_the_similar_histogram_series_but_no_total()
    {
        var summary = new CounterpointSummaryBuilder().Build(["a.mid"], [], [Analysis(
            100,
            new(ContrapuntalMotion.Parallel, 5),
            new(ContrapuntalMotion.Similar, 6),
            new(ContrapuntalMotion.Contrary, 7),
            new(ContrapuntalMotion.Oblique, 8))]);

        Assert.Equal(new MotionTotals(1, 1, 1), summary.Totals);
        Assert.Equal(new HistogramBin(0, 10, 1, 2, 1), summary.Histogram[0]);
    }

    [Fact]
    public void Timing_is_normalized_per_analysis_and_the_very_end_falls_in_the_last_bin()
    {
        var summary = new CounterpointSummaryBuilder().Build(["a.mid", "b.mid"], [],
        [
            Analysis(1000, new MotionEvent(ContrapuntalMotion.Contrary, 100)),
            Analysis(50, new MotionEvent(ContrapuntalMotion.Contrary, 50), new MotionEvent(ContrapuntalMotion.Oblique, 49)),
        ]);

        Assert.Equal(10, summary.Histogram.Count);
        Assert.Equal(1, summary.Histogram[1].Contrary);
        Assert.Equal(1, summary.Histogram[9].Contrary);
        Assert.Equal(1, summary.Histogram[9].Oblique);
    }
}
