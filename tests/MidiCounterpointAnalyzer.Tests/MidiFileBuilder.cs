using Melanchall.DryWetMidi.Core;
using System.Buffers.Binary;

namespace MidiMusicTheoryAnalyzer.Tests;

/// <summary>Builds Standard MIDI Files in memory.</summary>
internal static class MidiFileBuilder
{
    public static readonly byte[] EndOfTrack = [0x00, 0xFF, 0x2F, 0x00];

    private const byte NoteOff = 0x80;
    private const byte NoteOn = 0x90;
    private const byte Velocity = 0x40;

    public static byte[] Header(int trackCount, int format = 1, short division = 480)
    {
        var header = new byte[14];
        "MThd"u8.CopyTo(header);
        BinaryPrimitives.WriteInt32BigEndian(header.AsSpan(4), 6);
        BinaryPrimitives.WriteUInt16BigEndian(header.AsSpan(8), (ushort)format);
        BinaryPrimitives.WriteUInt16BigEndian(header.AsSpan(10), (ushort)trackCount);
        BinaryPrimitives.WriteInt16BigEndian(header.AsSpan(12), division);
        return header;
    }

    public static byte[] Chunk(string type, params byte[] content)
    {
        var chunk = new byte[8 + content.Length];
        System.Text.Encoding.ASCII.GetBytes(type).CopyTo(chunk, 0);
        BinaryPrimitives.WriteInt32BigEndian(chunk.AsSpan(4), content.Length);
        content.CopyTo(chunk, 8);
        return chunk;
    }

    /// <summary>A track that plays each (note, tick) in order and never releases it. Ticks must fit in one delta-time byte.</summary>
    public static byte[] Track(params (int Note, int Tick)[] notes) => TrackOf(notes.Select(note => (note.Tick, NoteOn, note.Note)));

    /// <summary>
    /// A track that holds each note from its start tick to its end tick. Gaps must fit in one delta-time byte.
    /// </summary>
    /// <param name="notes"></param>
    /// <returns></returns>
    public static byte[] HeldNotes(params (int Note, int Start, int End)[] notes) => TrackOf(notes
        .SelectMany(note => new[] { (Tick: note.Start, Status: NoteOn, note.Note), (Tick: note.End, Status: NoteOff, note.Note) })
        .OrderBy(midiEvent => midiEvent.Tick)
        .ThenBy(midiEvent => midiEvent.Status));

    public static byte[] File(params byte[][] tracks) =>
        Concat([Header(tracks.Length), .. tracks]);

    public static byte[] Concat(params byte[][] parts) => parts.SelectMany(part => part).ToArray();

    private static byte[] TrackOf(IEnumerable<(int Tick, byte Status, int Note)> events)
    {
        var content = new List<byte>();
        var previousTick = 0;
        foreach (var (tick, status, note) in events)
        {
            content.AddRange([(byte)(tick - previousTick), status, (byte)note, Velocity]);
            previousTick = tick;
        }

        content.AddRange(EndOfTrack);
        return Chunk("MTrk", content.ToArray());
    }
}
