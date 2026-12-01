using MidiMusicTheoryAnalyzer.Api.Models;
using MidiMusicTheoryAnalyzer.Api.Services;
using static MidiMusicTheoryAnalyzer.Api.Models.DissonanceCharacteristic;

namespace MidiMusicTheoryAnalyzer.Tests
{
    public sealed class DissonanceSummaryBuilderTests
    {
        private static FileDissonanceAnalysis Analysis(long Ticks, params DissonanceSegment[] Segments) => new("a.mid", Segments, Ticks);

        private static DissonanceSummary Build(params FileDissonanceAnalysis[] Analyses) => new DissonanceSummaryBuilder().Build(["a.mid"], [], Analyses);

        [Fact]
        public void Build_returns_ten_empty_bins_when_there_is_nothing_to_summarize()
        {
            var summary = Build();

            Assert.Equal(10, summary.Histogram.Count);
            Assert.Equal(new DissonanceBin(0, 10, 0, 0, 0, 0), summary.Histogram[0]);
            Assert.Equal(new DissonanceBin(90, 100, 0, 0, 0, 0), summary.Histogram[9]);
            Assert.Equal(new DissonanceTotals(0, 0, 0, 0), summary.Totals);
        }

        [Fact]
        public void Build_splits_a_segment_between_the_bins_it_crosses()
        {
            var summary = Build(Analysis(
                100,
                new DissonanceSegment(0, 5, Silence),
                new DissonanceSegment(5, 25, Dissonance),
                new DissonanceSegment(25, 60, Consonance),
                new DissonanceSegment(60, 100, Unison)));

            Assert.Equal(new DissonanceBin(0, 10, Silence: 5, Unison: 0, Consonance: 0, Dissonance: 5), summary.Histogram[0]);
            Assert.Equal(new DissonanceBin(10, 20, Silence: 0, Unison: 0, Consonance: 0, Dissonance: 10), summary.Histogram[1]);
            Assert.Equal(new DissonanceBin(20, 30, Silence: 0, Unison: 0, Consonance: 5, Dissonance: 5), summary.Histogram[2]);
            Assert.Equal(new DissonanceTotals(Silence: 5, Unison: 40, Consonance: 35, Dissonance: 20), summary.Totals);
        }

        [Fact]
        public void Build_places_each_file_by_its_own_length()
        {
            var summary = Build(
                Analysis(1000, new DissonanceSegment(0, 900, Silence), new DissonanceSegment(900, 1000, Dissonance)),
                Analysis(10, new DissonanceSegment(0, 9, Silence), new DissonanceSegment(9, 10, Dissonance)));

            Assert.Equal(101, summary.Histogram[9].Dissonance);
            Assert.Equal(0, summary.Histogram[8].Dissonance);
            Assert.Equal(101, summary.Totals.Dissonance);
        }

        [Fact]
        public void Build_shares_ticks_between_bins_when_a_bin_is_not_a_whole_number_of_ticks()
        {
            var summary = Build(Analysis(5, new DissonanceSegment(0, 5, Unison)));

            Assert.All(summary.Histogram, bin => Assert.Equal(0.5, bin.Unison));
            Assert.Equal(5, summary.Totals.Unison);
        }
    }
}
