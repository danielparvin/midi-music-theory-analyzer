using MidiMusicTheoryAnalyzer.Api.Midi;
using System.Security.Cryptography.Xml;

namespace MidiMusicTheoryAnalyzer.Api.Services
{
    public sealed record ParsedMidiFile(string Name, MidiSequence Sequence);

    /// <summary>
    /// 
    /// </summary>
    /// <param name="FileNames">Every MIDI file in the upload, sorted by name, including the ones that couldn't be read.</param>
    /// <param name="Warnings">One warning for each file that couldn't be read.</param>
    /// <param name="Files">The files that could be read.</param>
    public sealed record ParsedUpload(IReadOnlyList<string> FileNames, IReadOnlyList<string> Warnings, IReadOnlyList<ParsedMidiFile> Files);

    /// <summary>
    /// Turns an upload into parsed MIDI files. This is the part that every kind of analysis shares.
    /// </summary>
    /// <param name="UploadExtractor"></param>
    /// <param name="DemoFileProvider"></param>
    /// <param name="MidiParser"></param>
    public sealed class MidiUploadReader(UploadExtractor UploadExtractor, IDemoFileProvider DemoFileProvider, MidiParser MidiParser)
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="Filename"></param>
        /// <param name="Content"></param>
        /// <param name="CancellationToken"></param>
        /// <returns></returns>
        /// <exception cref="Infrastructure.UploadRejectedException">The upload contains no usable MIDI files.</exception>"
        public async Task<ParsedUpload> ReadUploadAsync(string Filename, Stream Content, CancellationToken CancellationToken) => Parse(await UploadExtractor.ExtractAsync(Filename, Content, CancellationToken));

        public async Task<ParsedUpload> ReadDemoAsync(CancellationToken CancellationToken) => Parse([await DemoFileProvider.GetDemoFileAsync(CancellationToken)]);

        private ParsedUpload Parse(IReadOnlyList<UploadedMidiFile> Files)
        {
            var parsed = new List<ParsedMidiFile>();
            var warnings = new List<string>();
            foreach (var file in Files)
            {
                try
                {
                    parsed.Add(new ParsedMidiFile(file.Name, MidiParser.Parse(file.Content)));
                } catch (InvalidMidiDataException)
                {
                    warnings.Add($"{file.Name} could not be read as a MIDI file and was skipped.");
                }
            }

            return new ParsedUpload(Files.Select(file => file.Name).ToList(), warnings, parsed);
        }
    }

}
