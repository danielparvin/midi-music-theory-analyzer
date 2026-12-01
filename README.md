# MIDI Music Theory Analyzer

The MIDI Music Theory Analyzer reads MIDI files, which represent the timing of the notes played by different instruments or "tracks" throughout a piece of music. The Analyzer calculates counterpoint and dissonance statistics to supplement manual analysis of a composition.

"Counterpoint" is the branch of music theory focused on the interplay of voices within a piece. If two voices move in the same direction, they have *similar* motion. If one voice stays put while the other moves, the motion is *oblique*. If they move in opposite directions, it is *contrary*.

By uploading a ZIP file containing multiple MIDI files, you can analyze many pieces at once and evaluate trends: for example, whether Bach used more contrary motion in major-key fugues than in minor-key fugues.

This is an ASP.NET Core and Angular port of the [original Spring Boot app](https://github.com/danielparvin/midi-counterpoint-analyzer) with new dissonance analysis functionality.

## Technologies

- ASP.NET Core 10 (MVC controllers)
- Angular 22
- Chart.js
- DryWetMIDI

## Running it

You need the .NET 10 SDK and Node.js 24. In one terminal, start the API on port 5080:

```bash
dotnet run --project src/MidiMusicTheoryAnalyzer.Api
```

In another, start the Angular dev server on port 4200, which forwards `/api` to the API:

```bash
cd client && npm install && npm start
```

Then open http://localhost:4200.

To run everything from one origin, publish the API. This also builds the client and places it in `wwwroot`:

```bash
dotnet publish src/MidiMusicTheoryAnalyzer.Api -c Release -o publish
```

## Tests

```bash
dotnet test MidiMusicTheoryAnalyzer.slnx
```

```bash
cd client && npm test -- --watch=false
```

## Layout

| Path | Contents |
| --- | --- |
| `src/MidiMusicTheoryAnalyzer.Api/Controllers` | HTTP only: binds requests, calls the analysis services, shapes responses |
| `src/MidiMusicTheoryAnalyzer.Api/Services` | Business logic: upload extraction, counterpoint and dissonance analysis, summaries |
| `src/MidiMusicTheoryAnalyzer.Api/Midi` | Reads Standard MIDI Files with DryWetMIDI, reduced to what the analyses need |
| `src/MidiMusicTheoryAnalyzer.Api/Infrastructure` | Upload limits and error responses |
| `client` | Angular app |
| `tests/MidiMusicTheoryAnalyzer.Tests` | Unit and API tests |

## API

| Route | Purpose |
| --- | --- |
| `POST /api/counterpoint/upload` | Counterpoint analysis of a `.mid`, `.midi`, or `.zip` file (form field `file`, 128KB limit) |
| `POST /api/counterpoint/demo` | Counterpoint analysis of "Row, Row, Row Your Boat" |
| `POST /api/dissonance/upload` | Dissonance analysis of a `.mid`, `.midi`, or `.zip` file (form field `file`, 128KB limit) |
| `POST /api/dissonance/demo` | Dissonance analysis of "Row, Row, Row Your Boat" |

The server keeps nothing between requests. The client saves results in the browser.

## Ideas for Future Improvements

- Report on average, median, minimum, and maximum histogram values.
- Provide fine-grained controls for adding and removing files to and from analyses.
- Provide a login system and a way for users to store analyses on their account.
- Provide a way for users to share a stable link to analyses with others.
- Implement a way to fine-tune the counterpoint analysis method to account for ornamentation and slight rhythmic offsets.
- Include an option to analyze contrapuntal motion based on the main beats of each measure rather than on every note.
- Consider distinguishing parallel motion from similar motion.
