namespace MidiMusicTheoryAnalyzer.Api.Midi;

/// <summary>The moment in time (the "tick") at which a note is played. Excludes Note On events with a velocity of zero.</summary>
public readonly record struct NotePlayedEvent(int Note, long Tick);

/// <summary>
/// A note from the tick it starts sounding to the tick it stops.
/// </summary>
/// <param name="Note"></param>
/// <param name="Channel">The MIDI channel (0-15) the note was played on.</param>
/// <param name="StartTick"></param>
/// <param name="EndTick">The tick of the matching Note Off, or the end of the track if the note is never released.</param>
public readonly record struct NoteSpan(int Note, int Channel, long StartTick, long EndTick);

/// <summary>A MIDI track, reduced to what the analyses need.</summary>
/// <param name="Notes">Played notes, in file order. Counterpoint analysis reads these.</param>
/// <param name="Spans">The same notes with their lengths, ordered by start. Dissonance analysis reads these.</param>
/// <param name="Ticks">The tick of the track's last event, including End of Track.</param>
public sealed record MidiTrack(IReadOnlyList<NotePlayedEvent> Notes, IReadOnlyList<NoteSpan> Spans, long Ticks);

/// <summary>
/// 
/// </summary>
/// <param name="Tracks"></param>
/// <param name="TracksAreSequential">Whether the tracks are separate pieces played one after another (a "format 2" file) rather than parts played together.</param>
public sealed record MidiSequence(IReadOnlyList<MidiTrack> Tracks, bool TracksAreSequential = false);
