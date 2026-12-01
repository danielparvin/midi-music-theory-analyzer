using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace MidiMusicTheoryAnalyzer.Api.Infrastructure;

/// <summary>Translates rejected uploads into problem responses the client can display.</summary>
public sealed class UploadExceptionHandler(IProblemDetailsService problemDetailsService) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        if (exception is not UploadRejectedException)
        {
            return false;
        }

        var status = exception is UploadTooLargeException
            ? StatusCodes.Status413PayloadTooLarge
            : StatusCodes.Status400BadRequest;
        httpContext.Response.StatusCode = status;
        return await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            ProblemDetails = new ProblemDetails
            {
                Status = status,
                Title = "The upload could not be analyzed.",
                Detail = exception.Message,
            },
        });
    }
}
