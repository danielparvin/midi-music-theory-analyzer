using System.IO.Compression;
using Microsoft.Extensions.Options;
using MidiMusicTheoryAnalyzer.Api.Infrastructure;

namespace MidiMusicTheoryAnalyzer.Api.Services;

public sealed record UploadedMidiFile(string Name, byte[] Content);

/// <summary>Turns an uploaded .mid, .midi, or .zip file into the MIDI files it contains.</summary>
public sealed class UploadExtractor(IOptions<UploadOptions> options)
{
    /// <returns>The MIDI files, sorted by name. Within a ZIP file, the last of several same-named files wins.</returns>
    /// <exception cref="UploadRejectedException">The upload contains no usable MIDI files.</exception>
    public async Task<IReadOnlyList<UploadedMidiFile>> ExtractAsync(
        string uploadName, Stream content, CancellationToken cancellationToken)
    {
        var name = GetBaseName(uploadName);
        if (HasMidiExtension(name))
        {
            using var buffer = new MemoryStream();
            await content.CopyToAsync(buffer, cancellationToken);
            return [new UploadedMidiFile(name, buffer.ToArray())];
        }

        if (HasExtension(name, "zip"))
        {
            return await ExtractZipAsync(content, cancellationToken);
        }

        throw new UploadRejectedException("Uploaded file must be a .MID, .MIDI, or .ZIP file!");
    }

    private async Task<IReadOnlyList<UploadedMidiFile>> ExtractZipAsync(Stream content, CancellationToken cancellationToken)
    {
        var files = new SortedDictionary<string, byte[]>(StringComparer.Ordinal);
        var remainingBytes = options.Value.MaxExtractedBytes;
        try
        {
            await using var archive = await ZipArchive.CreateAsync(content, ZipArchiveMode.Read, false, null, cancellationToken);
            foreach (var entry in archive.Entries)
            {
                var name = GetBaseName(entry.FullName);
                if (!HasMidiExtension(name))
                {
                    continue;
                }

                var bytes = await ReadEntryAsync(entry, remainingBytes, cancellationToken);
                remainingBytes -= bytes.Length;
                files[name] = bytes;
            }
        }
        // Which of these a corrupt archive raises depends on how it is corrupt and on the stream's seek behavior.
        catch (Exception exception) when (exception is InvalidDataException or IOException or ArgumentOutOfRangeException)
        {
            throw new UploadRejectedException("Upload failed!");
        }

        return files.Count == 0
            ? throw new UploadRejectedException("No MIDI file found in ZIP file!")
            : files.Select(file => new UploadedMidiFile(file.Key, file.Value)).ToList();
    }

    /// <summary>Enforces the limit while reading, because a ZIP entry's declared length can't be trusted.</summary>
    private static async Task<byte[]> ReadEntryAsync(ZipArchiveEntry entry, long maxBytes, CancellationToken cancellationToken)
    {
        await using var source = await entry.OpenAsync(cancellationToken);
        using var destination = new MemoryStream();
        var chunk = new byte[81920];
        int read;
        while ((read = await source.ReadAsync(chunk, cancellationToken)) > 0)
        {
            if (destination.Length + read > maxBytes)
            {
                throw new UploadRejectedException("The ZIP file's contents are too large to analyze!");
            }

            destination.Write(chunk, 0, read);
        }

        return destination.ToArray();
    }

    private static string GetBaseName(string path) => path.Replace('\\', '/').Split('/')[^1];

    private static bool HasMidiExtension(string fileName) =>
        HasExtension(fileName, "mid") || HasExtension(fileName, "midi");

    private static bool HasExtension(string fileName, string extension)
    {
        var dotIndex = fileName.LastIndexOf('.');
        return dotIndex > 0 && fileName[(dotIndex + 1)..].Equals(extension, StringComparison.OrdinalIgnoreCase);
    }
}
