using System.Buffers.Binary;
using Melanchall.DryWetMidi.Core;

namespace MidiMusicTheoryAnalyzer.Api.Midi;

/// <summary>Reads Standard MIDI Files with DryWetMIDI.</summary>
public sealed class MidiParser
{
    // Every pair of tracks is compared, so an unbounded track count would let a small upload consume the CPU.
    public const int MaxTracks = 1024;

    private const int HeaderLengthOffset = 4;
    private const int HeaderContentOffset = 8;
    private const int MinHeaderLength = 6;
    private const int TrackCountOffset = 10;
    private const int TrackCountEnd = 12;

    private static readonly ReadingSettings ReadingSettings = new()
    {
        // A track's length is the tick of its End of Track event, which is omitted by default.
        EndOfTrackStoringPolicy = EndOfTrackStoringPolicy.Store,
        // (A Note On message with a velocity of zero often substitutes for a Note Off message.)
        SilentNoteOnPolicy = SilentNoteOnPolicy.NoteOff,
        // Real files can have padding after a track's End of Track event, or after the declared tracks.
        InvalidChunkSizePolicy = InvalidChunkSizePolicy.Ignore,
        StopReadingOnExpectedTrackChunksCountReached = true,
        ExtraTrackChunkPolicy = ExtraTrackChunkPolicy.Skip,
        UnknownChunkIdPolicy = UnknownChunkIdPolicy.Skip,
        UnknownFileFormatPolicy = UnknownFileFormatPolicy.Abort,
        // Analysis doesn't use these events' values, so a bad one shouldn't lose the whole file.
        InvalidMetaEventParameterValuePolicy = InvalidMetaEventParameterValuePolicy.SnapToLimits,
        InvalidSystemCommonEventParameterValuePolicy = InvalidSystemCommonEventParameterValuePolicy.SnapToLimits,
    };

    /// <exception cref="InvalidMidiDataException">The file can't be read or analyzed.</exception>
    public MidiSequence Parse(ReadOnlySpan<byte> file)
    {
        ValidateHeader(file);
        var midiFile = Read(file.ToArray());
        return new MidiSequence(midiFile.Chunks.OfType<TrackChunk>()
            .Select(ToMidiTrack)
            .ToList(), midiFile.OriginalFormat == MidiFileFormat.MultiSequence);
    }

    /// <summary>Checks what the reading settings leave open, before spending any time on the tracks.</summary>
    private static void ValidateHeader(ReadOnlySpan<byte> file)
    {
        if (file.Length < TrackCountEnd || !file[..4].SequenceEqual("MThd"u8))
        {
            return; // DryWetMIDI reports these.
        }

        var headerLength = BinaryPrimitives.ReadInt32BigEndian(file[HeaderLengthOffset..]);
        if (headerLength < MinHeaderLength || headerLength > file.Length - HeaderContentOffset)
        {
            throw new InvalidMidiDataException("Invalid MIDI header length.");
        }

        if (BinaryPrimitives.ReadUInt16BigEndian(file[TrackCountOffset..]) > MaxTracks)
        {
            throw new InvalidMidiDataException($"MIDI files with more than {MaxTracks} tracks are not supported.");
        }
    }

    private static MidiFile Read(byte[] file)
    {
        try
        {
            using var stream = new MemoryStream(file);
            return MidiFile.Read(stream, ReadingSettings);
        }
        // DryWetMIDI's exceptions share no base type, and whatever untrusted bytes make it throw, the file is unreadable.
        catch (Exception exception) when (exception is not OutOfMemoryException)
        {
            throw new InvalidMidiDataException($"The MIDI file could not be read: {exception.Message}");
        }
    }

    private static MidiTrack ToMidiTrack(TrackChunk chunk)
    {
        var notes = new List<NotePlayedEvent>();
        var spans = new List<NoteSpan>();
        // The same note can be struck again before it is released, so each key holds every unreleased start.
        var sounding = new Dictionary<(int Channel, int Note), Queue<long>> ();
        var tick = 0L;
        foreach (var midiEvent in chunk.Events)
        {
            tick += midiEvent.DeltaTime;
            switch (midiEvent)
            {
                case NoteOnEvent noteOn:
                    notes.Add(new NotePlayedEvent(noteOn.NoteNumber, tick));
                    var key = ((int)noteOn.Channel, (int)noteOn.NoteNumber);
                    if (!sounding.TryGetValue(key, out var starts))
                    {
                        sounding[key] = starts = new Queue<long>();
                    }

                    starts.Enqueue(tick);
                    break;

                // A Note Off for a note that isn't sounding has nothing to end.
                case NoteOffEvent noteOff when sounding.TryGetValue((noteOff.Channel, noteOff.NoteNumber), out var unreleased) && unreleased.TryDequeue(out var start):
                    spans.Add(new NoteSpan(noteOff.NoteNumber, noteOff.Channel, start, tick));
                    break;
            }
        }

        // Notes that are never released sound until the end of the track.
        foreach (var ((channel, note), unreleased) in sounding)
        {
            spans.AddRange(unreleased.Select(start => new NoteSpan(note, channel, start, tick)));
        }

        return new MidiTrack(notes, spans.OrderBy(span => span.StartTick).ToList(), tick);
    }
}
