using MidiMusicTheoryAnalyzer.Api.Models;

namespace MidiMusicTheoryAnalyzer.Api.Services
{
    /// <summary>
    /// Reduces per-file dissonance analyses to the totals and histogram shown to the user.
    /// </summary>
    public sealed class DissonanceSummaryBuilder
    {
        private const int HistogramBinSize = 10;
        private const int HistogramBinCount = 100 / HistogramBinSize;
        private static readonly int CharacteristicCount = Enum.GetValues<DissonanceCharacteristic>().Length;

        public DissonanceSummary Build(IReadOnlyList<string> FileNames, IReadOnlyList<string> Warnings, IReadOnlyList<FileDissonanceAnalysis> Analyses)
        {
            // bins[bin, characteristic] is the number of ticks that characteristic lasts within that bin.
            var bins = new double[HistogramBinCount, CharacteristicCount];
            foreach (var analysis in Analyses)
            {
                foreach (var segment in analysis.Segments)
                {
                    AddToBins(bins, segment, analysis.Ticks);
                }
            }

            var histogram = Enumerable.Range(0, HistogramBinCount)
                .Select(bin => new DissonanceBin(
                    bin * HistogramBinSize,
                    (bin + 1) * HistogramBinSize,
                    bins[bin, (int)DissonanceCharacteristic.Silence],
                    bins[bin, (int)DissonanceCharacteristic.Unison],
                    bins[bin, (int)DissonanceCharacteristic.Consonance],
                    bins[bin, (int)DissonanceCharacteristic.Dissonance]))
                .ToList();
            var totals = new DissonanceTotals(
                histogram.Sum(bin => bin.Silence),
                histogram.Sum(bin => bin.Unison),
                histogram.Sum(bin => bin.Consonance),
                histogram.Sum(bin => bin.Dissonance));
            return new DissonanceSummary(FileNames, Warnings, totals, histogram);
        }

        /// <summary>
        /// A segment can cross bin boundaries, so each bin gets only the part of the segment that lies within it.
        /// </summary>
        /// <param name="Bins"></param>
        /// <param name="Segment"></param>
        /// <param name="FileTicks"></param>
        private static void AddToBins(double[,] Bins, DissonanceSegment Segment, long FileTicks)
        {
            // A bin is a tenth of the file, which is rarely a whole number of ticks.
            var binTicks = FileTicks / (double)HistogramBinCount;
            for (var bin = 0; bin < HistogramBinCount; bin++)
            {
                var overlapStart = Math.Max(Segment.StartTick, bin * binTicks);
                var overlapEnd = Math.Min(Segment.EndTick, (bin + 1) * binTicks);
                if (overlapEnd > overlapStart)
                {
                    Bins[bin, (int)Segment.Characteristic] += overlapEnd - overlapStart;
                }
            }
        }
    }
}
