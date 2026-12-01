using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Options;

namespace MidiMusicTheoryAnalyzer.Api.Infrastructure;

/// <summary>Rejects oversized uploads before model binding reads the request form.</summary>
public sealed class UploadSizeLimitFilter(IOptions<UploadOptions> options) : IResourceFilter
{
    public void OnResourceExecuting(ResourceExecutingContext context)
    {
        var maxUploadBytes = options.Value.MaxUploadBytes;
        if (context.HttpContext.Request.ContentLength > maxUploadBytes)
        {
            throw new UploadTooLargeException(maxUploadBytes);
        }

        // Requests without a Content-Length are cut off by the server while the form is read.
        var bodySizeFeature = context.HttpContext.Features.Get<IHttpMaxRequestBodySizeFeature>();
        if (bodySizeFeature is { IsReadOnly: false })
        {
            bodySizeFeature.MaxRequestBodySize = maxUploadBytes;
        }
    }

    public void OnResourceExecuted(ResourceExecutedContext context)
    {
    }
}
