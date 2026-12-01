using Microsoft.AspNetCore.Mvc;
using MidiMusicTheoryAnalyzer.Api.Infrastructure;
using MidiMusicTheoryAnalyzer.Api.Models;
using MidiMusicTheoryAnalyzer.Api.Services;

namespace MidiMusicTheoryAnalyzer.Api.Controllers
{
    [ApiController]
    [Route("api/counterpoint")]
    public sealed class CounterpointController(CounterpointService CounterpointService) : ControllerBase
    {
        [HttpPost("upload")]
        [ServiceFilter(typeof(UploadSizeLimitFilter))]
        public async Task<ActionResult<CounterpointSummary>> Upload(IFormFile File, CancellationToken CancellationToken)
        {
            await using var content = File.OpenReadStream();
            return await CounterpointService.AnalyzeUploadAsync(File.FileName, content, CancellationToken);
        }

        [HttpPost("demo")]
        public async Task<ActionResult<CounterpointSummary>> Demo(CancellationToken CancellationToken) => await CounterpointService.AnalyzeDemoAsync(CancellationToken);
    }
}
