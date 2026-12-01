namespace MidiMusicTheoryAnalyzer.Api.Services;

public interface IDemoFileProvider
{
    Task<UploadedMidiFile> GetDemoFileAsync(CancellationToken cancellationToken);
}

/// <summary>Provides "Row, Row, Row Your Boat" as a four-part canon.</summary>
public sealed class EmbeddedDemoFileProvider : IDemoFileProvider
{
    private const string FileName = "row-your-boat.mid";

    public async Task<UploadedMidiFile> GetDemoFileAsync(CancellationToken cancellationToken)
    {
        await using var resource = typeof(EmbeddedDemoFileProvider).Assembly.GetManifestResourceStream(FileName)
            ?? throw new InvalidOperationException($"Missing embedded resource {FileName}.");
        using var buffer = new MemoryStream();
        await resource.CopyToAsync(buffer, cancellationToken);
        return new UploadedMidiFile(FileName, buffer.ToArray());
    }
}
