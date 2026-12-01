namespace MidiMusicTheoryAnalyzer.Api.Midi;

public sealed class InvalidMidiDataException(string message) : Exception(message);
