namespace MidiMusicTheoryAnalyzer.Api.Models
{
    /// <summary>
    /// The result of analyzing every file in an upload. This is what the client renders and saves.
    /// </summary>
    /// <param name="FileNames">Every MIDI file in the upload, sorted by name.</param>
    /// <param name="Warnings">Problems with individual files that did not stop the rest of the analysis.</param>
    /// <param name="Totals"></param>
    /// <param name="Histogram"></param>
    public sealed record DissonanceSummary(
        IReadOnlyList<string> FileNames,
        IReadOnlyList<string> Warnings,
        DissonanceTotals Totals,
        IReadOnlyList<DissonanceBin> Histogram);

    /// <summary>
    /// How long each characteristic lasts, in ticks.
    /// </summary>
    /// <param name="Silence"></param>
    /// <param name="Unison"></param>
    /// <param name="Consonance"></param>
    /// <param name="Dissonance"></param>
    public sealed record DissonanceTotals(double Silence, double Unison, double Consonance, double Dissonance);

    /// <summary>
    /// How long each characteristic lasts, in ticks, within one slice of the pieces' normalized length.
    /// </summary>
    /// <param name="Start">Start of the bin, as a percentage of total length.</param>
    /// <param name="End">End of the bin, as a percentage of total length.</param>
    /// <param name="Silence"></param>
    /// <param name="Unison"></param>
    /// <param name="Consonance"></param>
    /// <param name="Dissonance"></param>
    public sealed record DissonanceBin(double Start, double End, double Silence, double Unison, double Consonance, double Dissonance);
}
