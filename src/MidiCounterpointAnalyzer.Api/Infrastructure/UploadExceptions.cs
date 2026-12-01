namespace MidiMusicTheoryAnalyzer.Api.Infrastructure;

/// <summary>The upload cannot be analyzed. The message is safe to show to the user.</summary>
public class UploadRejectedException(string message) : Exception(message);

public sealed class UploadTooLargeException(long maxUploadBytes)
    : UploadRejectedException($"The file exceeds the maximum file size of {maxUploadBytes / 1024}KB!");
