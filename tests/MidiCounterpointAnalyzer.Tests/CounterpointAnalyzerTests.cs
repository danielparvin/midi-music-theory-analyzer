using MidiMusicTheoryAnalyzer.Api.Midi;
using MidiMusicTheoryAnalyzer.Api.Models;
using MidiMusicTheoryAnalyzer.Api.Services;

namespace MidiMusicTheoryAnalyzer.Tests;

public class CounterpointAnalyzerTests
{
    [Theory]
    [InlineData(0, 0, ContrapuntalMotion.Oblique)]
    [InlineData(0, 5, ContrapuntalMotion.Oblique)]
    [InlineData(-3, 0, ContrapuntalMotion.Oblique)]
    [InlineData(4, 4, ContrapuntalMotion.Parallel)]
    [InlineData(-4, -4, ContrapuntalMotion.Parallel)]
    [InlineData(4, 5, ContrapuntalMotion.Parallel)] // Within a half step.
    [InlineData(-5, -4, ContrapuntalMotion.Parallel)]
    [InlineData(2, -1, ContrapuntalMotion.Contrary)]
    [InlineData(-1, 1, ContrapuntalMotion.Contrary)] // A half step apart, but opposite directions.
    [InlineData(2, 7, ContrapuntalMotion.Similar)]
    [InlineData(-7, -2, ContrapuntalMotion.Similar)]
    public void Classifies_motion_between_intervals(int interval, int comparison, ContrapuntalMotion expected) =>
        Assert.Equal(expected, CounterpointAnalyzer.GetContrapuntalMotion(interval, comparison));

    [Fact]
    public void Intervals_run_from_each_note_to_the_next() =>
        Assert.Equal(
            [new IntervalEvent(2, 10), new IntervalEvent(-5, 20)],
            CounterpointAnalyzer.GetIntervalEvents([new(60, 0), new(62, 10), new(57, 20)]));

    [Fact]
    public void A_higher_later_chord_note_replaces_the_interval_of_its_tick() =>
        // Carried over from the original: the replacement is measured within the chord (64 - 60), not from 50.
        Assert.Equal(
            [new IntervalEvent(4, 10)],
            CounterpointAnalyzer.GetIntervalEvents([new(50, 0), new(60, 10), new(64, 10)]));

    [Fact]
    public void A_lower_later_chord_note_adds_nothing_but_is_the_next_intervals_starting_point() =>
        Assert.Equal(
            [new IntervalEvent(14, 10), new IntervalEvent(7, 20)],
            CounterpointAnalyzer.GetIntervalEvents([new(50, 0), new(64, 10), new(60, 10), new(67, 20)]));

    [Fact]
    public void An_ascending_chord_on_the_first_tick_has_no_interval()
    {
        // The original threw IndexOutOfBoundsException here, which failed the whole request.
        Assert.Equal(
            [new IntervalEvent(3, 10)],
            CounterpointAnalyzer.GetIntervalEvents([new(60, 0), new(64, 0), new(67, 10)]));
    }

    [Fact]
    public void Fewer_than_two_tracks_have_nothing_to_compare()
    {
        var sequence = new MidiSequence([new MidiTrack([new(60, 0), new(62, 10)], [], 10)]);

        Assert.Empty(new CounterpointAnalyzer().AnalyzeAllTracks("solo.mid", sequence));
    }

    [Fact]
    public void Compares_every_pair_of_tracks_only_at_shared_ticks()
    {
        MidiTrack Track(params NotePlayedEvent[] notes) => new(notes, [], notes[^1].Tick);
        var sequence = new MidiSequence(
        [
            Track(new(60, 0), new(62, 10), new(64, 20), new(65, 30)),
            Track(new(50, 0), new(48, 10), new(47, 25), new(50, 30)),
            Track(new(70, 0), new(70, 40)),
        ]);

        var analyses = new CounterpointAnalyzer().AnalyzeAllTracks("trio.mid", sequence);

        Assert.Equal(
            [(0, 1), (0, 2), (1, 2)],
            analyses.Select(analysis => (analysis.TrackNumber, analysis.ComparisonTrackNumber)));
        Assert.Equal(
            [new MotionEvent(ContrapuntalMotion.Contrary, 10), new MotionEvent(ContrapuntalMotion.Similar, 30)],
            analyses[0].MotionEvents);
        Assert.Empty(analyses[1].MotionEvents);
        Assert.Equal(30, analyses[0].Ticks);
        Assert.Equal(40, analyses[1].Ticks);
    }
}
