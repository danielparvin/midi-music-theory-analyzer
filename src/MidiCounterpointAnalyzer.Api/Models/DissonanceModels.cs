namespace MidiMusicTheoryAnalyzer.Api.Models
{
    public enum DissonanceCharacteristic
    {
        /// <summary>
        /// Nothing is sounding.
        /// </summary>
        Silence,
        /// <summary>
        /// One note, or the same note in several octaves.
        /// </summary>
        Unison,
        /// <summary>
        /// Different notes, none of them a second or a seventh apart.
        /// </summary>
        Consonance,
        /// <summary>
        /// At least two notes are a second or a seventh apart.
        /// </summary>
        Dissonance,
    }

    /// <summary>
    /// A stretch of time during which the characteristic doesn't change.
    /// </summary>
    /// <param name="StartTick"></param>
    /// <param name="EndTick">The first tick after the stretch.</param>
    /// <param name="Characteristic"></param>
    public readonly record struct DissonanceSegment(long StartTick, long EndTick, DissonanceCharacteristic Characteristic);

    /// <summary>
    /// 
    /// </summary>
    /// <param name="FileName"></param>
    /// <param name="Segments">Segments in order, covering the file from tick zero to <paramref name="Ticks"/> without gaps.</param>
    /// <param name="Ticks">The length of the file.</param>
    public sealed record FileDissonanceAnalysis(string FileName, IReadOnlyList<DissonanceSegment> Segments, long Ticks);
}
