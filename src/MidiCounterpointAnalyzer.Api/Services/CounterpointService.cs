using MidiMusicTheoryAnalyzer.Api.Models;

namespace MidiMusicTheoryAnalyzer.Api.Services
{
    public sealed class CounterpointService(MidiUploadReader UploadReader, CounterpointAnalyzer Analyzer, CounterpointSummaryBuilder SummaryBuilder)
    {
        public async Task<CounterpointSummary> AnalyzeUploadAsync(string Filename, Stream Content, CancellationToken CancellationToken) => Analyze(await UploadReader.ReadUploadAsync(Filename, Content, CancellationToken));

        public async Task<CounterpointSummary> AnalyzeDemoAsync(CancellationToken CancellationToken) => Analyze(await UploadReader.ReadDemoAsync(CancellationToken));

        private CounterpointSummary Analyze(ParsedUpload Upload) => SummaryBuilder.Build(
            Upload.FileNames,
            Upload.Warnings,
            Upload.Files.SelectMany(file => Analyzer.AnalyzeAllTracks(file.Name, file.Sequence)).ToList());
    }
}
