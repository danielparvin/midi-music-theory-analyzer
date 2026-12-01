using MidiMusicTheoryAnalyzer.Api.Midi;
using static MidiMusicTheoryAnalyzer.Tests.MidiFileBuilder;

namespace MidiMusicTheoryAnalyzer.Tests;

public class MidiParserTests
{
    private readonly MidiParser parser = new();

    [Fact]
    public void Reads_notes_with_absolute_ticks()
    {
        var sequence = parser.Parse(File(Track((60, 0), (62, 10), (64, 30))));

        Assert.Equal(
            [new NotePlayedEvent(60, 0), new NotePlayedEvent(62, 10), new NotePlayedEvent(64, 30)],
            sequence.Tracks.Single().Notes);
    }

    [Fact]
    public void Follows_running_status_and_ignores_note_on_with_zero_velocity()
    {
        byte[] content = [0x00, 0x90, 60, 0x40, 0x0A, 60, 0x00, 0x00, 62, 0x40, .. EndOfTrack];

        var track = parser.Parse(File(Chunk("MTrk", content))).Tracks.Single();

        Assert.Equal([new NotePlayedEvent(60, 0), new NotePlayedEvent(62, 10)], track.Notes);
    }

    [Fact]
    public void Skips_other_channel_messages_sysex_and_meta_events()
    {
        byte[] content =
        [
            0x00, 0xFF, 0x03, 0x02, 0x41, 0x42,
            0x00, 0xF0, 0x02, 0x01, 0xF7,
            0x00, 0xC0, 0x05,
            0x00, 0xB0, 0x07, 0x64,
            0x00, 0xE0, 0x00, 0x40,
            0x00, 0x90, 60, 0x40,
            .. EndOfTrack,
        ];

        var track = parser.Parse(File(Chunk("MTrk", content))).Tracks.Single();

        Assert.Equal([new NotePlayedEvent(60, 0)], track.Notes);
    }

    [Fact]
    public void Track_length_includes_the_end_of_track_delta_and_multi_byte_delta_times()
    {
        byte[] content = [0x00, 0x90, 60, 0x40, 0x81, 0x00, 0xFF, 0x2F, 0x00];

        var track = parser.Parse(File(Chunk("MTrk", content))).Tracks.Single();

        Assert.Equal(128, track.Ticks);
    }

    [Fact]
    public void Skips_unknown_chunks()
    {
        var file = Concat(Header(1), Chunk("XFIH", 1, 2, 3), Track((60, 0)));

        Assert.Single(parser.Parse(file).Tracks);
    }

    [Fact]
    public void Rejects_files_that_are_not_midi() =>
        Assert.Throws<InvalidMidiDataException>(() => parser.Parse("this is not a midi file"u8));

    [Fact]
    public void Rejects_truncated_tracks()
    {
        var file = File(Track((60, 0), (62, 10)));

        Assert.Throws<InvalidMidiDataException>(() => parser.Parse(file.AsSpan(0, file.Length - 2)));
    }

    [Fact]
    public void Rejects_truncated_events()
    {
        var file = File(Chunk("MTrk", 0x00, 0x90, 60));

        Assert.Throws<InvalidMidiDataException>(() => parser.Parse(file));
    }

    [Fact]
    public void Rejects_data_bytes_before_any_status() =>
        Assert.Throws<InvalidMidiDataException>(() => parser.Parse(File(Chunk("MTrk", 0x00, 60, 0x40))));

    [Fact]
    public void Rejects_more_tracks_than_can_be_compared() =>
        Assert.Throws<InvalidMidiDataException>(() => parser.Parse(Header(MidiParser.MaxTracks + 1)));

    [Fact]
    public void Accepts_exactly_as_many_tracks_as_can_be_compared()
    {
        var tracks = Enumerable.Repeat(Track((60, 0)), MidiParser.MaxTracks).ToArray();

        Assert.Equal(MidiParser.MaxTracks, parser.Parse(File(tracks)).Tracks.Count);
    }

    [Fact]
    public void Checks_the_track_limit_before_reading_any_track()
    {
        // The track is malformed, so reading it first would report that instead of the limit.
        var file = Concat(Header(MidiParser.MaxTracks + 1), Chunk("MTrk", 0x00, 60, 0x40));

        var exception = Assert.Throws<InvalidMidiDataException>(() => parser.Parse(file));

        Assert.Contains($"more than {MidiParser.MaxTracks} tracks", exception.Message);
    }

    [Fact]
    public void Rejects_unsupported_formats() =>
        Assert.Throws<InvalidMidiDataException>(() => parser.Parse(Concat(Header(1, format: 3), Track((60, 0)))));

    [Theory]
    [InlineData(5)] // Shorter than the fields every header must have.
    [InlineData(0x7F)] // Longer than the file.
    public void Rejects_invalid_header_lengths(byte headerLength)
    {
        var file = File(Track((60, 0)));
        file[7] = headerLength;

        Assert.Throws<InvalidMidiDataException>(() => parser.Parse(file));
    }

    [Fact]
    public void Rejects_unknown_smpte_frame_rates()
    {
        const short minus23FramesPerSecond = unchecked((short)0xE928);

        Assert.Throws<InvalidMidiDataException>(
            () => parser.Parse(Concat(Header(1, division: minus23FramesPerSecond), Track((60, 0)))));
    }

    [Fact]
    public void Accepts_known_smpte_frame_rates()
    {
        const short minus24FramesPerSecond = unchecked((short)0xE828);

        var sequence = parser.Parse(Concat(Header(1, division: minus24FramesPerSecond), Track((60, 0))));

        Assert.Single(sequence.Tracks);
    }

    [Fact]
    public void Accepts_a_track_without_an_end_of_track_event()
    {
        byte[] content = [0x00, 0x90, 60, 0x40, 0x05, 0x80, 60, 0x00];

        var track = parser.Parse(File(Chunk("MTrk", content))).Tracks.Single();

        Assert.Equal([new NotePlayedEvent(60, 0)], track.Notes);
        Assert.Equal(5, track.Ticks);
    }

    [Fact]
    public void Accepts_fewer_tracks_than_the_header_declares()
    {
        var file = Concat(Header(3), Track((60, 0)));

        Assert.Single(parser.Parse(file).Tracks);
    }

    [Fact]
    public void Accepts_a_header_longer_than_the_required_fields()
    {
        byte[] header = [.. "MThd"u8, 0, 0, 0, 8, 0, 1, 0, 1, 1, 0xE0, 9, 9];

        Assert.Single(parser.Parse(Concat(header, Track((60, 0)))).Tracks);
    }

    [Fact]
    public void Accepts_padding_after_a_tracks_end_of_track_event()
    {
        byte[] content = [0x00, 0x90, 60, 0x40, .. EndOfTrack, 1, 2, 3];

        var track = parser.Parse(File(Chunk("MTrk", content))).Tracks.Single();

        Assert.Equal([new NotePlayedEvent(60, 0)], track.Notes);
    }

    [Fact]
    public void Accepts_padding_after_the_declared_tracks() =>
        Assert.Single(parser.Parse(Concat(File(Track((60, 0))), [1, 2, 3])).Tracks);

    [Fact]
    public void Stops_reading_a_track_at_its_declared_length()
    {
        var file = File(Track((60, 0), (62, 10)));
        file[21] = 4; // The track chunk's length: now only the first note fits.

        var track = parser.Parse(file).Tracks.Single();

        Assert.Equal([new NotePlayedEvent(60, 0)], track.Notes);
        Assert.Equal(0, track.Ticks);
    }

    [Fact]
    public void Tolerates_meta_events_with_invalid_values()
    {
        byte[] badKeySignature = [0x00, 0xFF, 0x59, 0x02, 99, 9];
        byte[] content = [.. badKeySignature, 0x00, 0x90, 60, 0x40, .. EndOfTrack];

        var track = parser.Parse(File(Chunk("MTrk", content))).Tracks.Single();

        Assert.Equal([new NotePlayedEvent(60, 0)], track.Notes);
    }

    [Theory]
    [InlineData(200, 0x40)]
    [InlineData(60, 200)]
    public void Rejects_channel_event_data_outside_the_midi_range(byte note, byte velocity)
    {
        byte[] content = [0x00, 0x90, note, velocity, .. EndOfTrack];

        Assert.Throws<InvalidMidiDataException>(() => parser.Parse(File(Chunk("MTrk", content))));
    }

    [Fact]
    public void Ignores_tracks_beyond_what_the_header_declares()
    {
        var file = Concat(Header(1), Track((60, 0)), Track((62, 0)));

        var track = parser.Parse(file).Tracks.Single();

        Assert.Equal([new NotePlayedEvent(60, 0)], track.Notes);
    }
}
