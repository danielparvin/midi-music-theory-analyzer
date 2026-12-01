namespace MidiMusicTheoryAnalyzer.Api.Infrastructure;

public sealed class UploadOptions
{
    public const string SectionName = "Upload";

    /// <summary>Largest accepted request body.</summary>
    public long MaxUploadBytes { get; set; } = 128 * 1024;

    /// <summary>Largest total size of the MIDI files extracted from one ZIP upload.</summary>
    public long MaxExtractedBytes { get; set; } = 16 * 1024 * 1024;
}
