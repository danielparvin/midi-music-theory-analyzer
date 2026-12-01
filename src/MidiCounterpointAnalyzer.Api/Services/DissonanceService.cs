using MidiMusicTheoryAnalyzer.Api.Models;

namespace MidiMusicTheoryAnalyzer.Api.Services
{
    public sealed class DissonanceService(MidiUploadReader UploadReader, DissonanceAnalyzer Analyzer, DissonanceSummaryBuilder SummaryBuilder)
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="Filename"></param>
        /// <param name="Content"></param>
        /// <param name="CancellationToken"></param>
        /// <returns></returns>
        /// <exception cref="Infrastructure.UploadRejectedException">The upload contains no usable MIDI files.</exception>
        public async Task<DissonanceSummary> AnalyzeUploadAsync(string Filename, Stream Content, CancellationToken CancellationToken) => Analyze(await UploadReader.ReadUploadAsync(Filename, Content, CancellationToken));

        public async Task<DissonanceSummary> AnalyzeDemoAsync(CancellationToken CancellationToken) => Analyze(await UploadReader.ReadDemoAsync(CancellationToken));

        private DissonanceSummary Analyze(ParsedUpload Upload) => SummaryBuilder.Build(
            Upload.FileNames,
            Upload.Warnings,
            Upload.Files.Select(file => Analyzer.Analyze(file.Name, file.Sequence)).ToList());
    }
}
