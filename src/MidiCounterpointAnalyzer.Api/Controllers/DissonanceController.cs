using Microsoft.AspNetCore.Mvc;
using MidiMusicTheoryAnalyzer.Api.Infrastructure;
using MidiMusicTheoryAnalyzer.Api.Models;
using MidiMusicTheoryAnalyzer.Api.Services;

namespace MidiMusicTheoryAnalyzer.Api.Controllers
{
    [ApiController]
    [Route("api/dissonance")]
    public sealed class DissonanceController(DissonanceService DissonanceService) : ControllerBase
    {
        [HttpPost("upload")]
        [ServiceFilter(typeof(UploadSizeLimitFilter))]
        public async Task<ActionResult<DissonanceSummary>> Upload(IFormFile File, CancellationToken CancellationToken)
        {
            await using var content = File.OpenReadStream();
            return await DissonanceService.AnalyzeUploadAsync(File.FileName, content, CancellationToken);
        }

        [HttpPost("demo")]
        public async Task<ActionResult<DissonanceSummary>> Demo(CancellationToken CancellationToken) => await DissonanceService.AnalyzeDemoAsync(CancellationToken);
    }
}
