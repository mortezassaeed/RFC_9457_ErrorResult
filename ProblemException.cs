using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;

namespace ProblemResultRFC_9457;

[Serializable]
public class ProblemException : Exception
{
    public ProblemException(string error, string message, HttpStatusCode statusCode = HttpStatusCode.BadRequest) : base(message)
    {
        Error = error;
        Message = message;
        StatusCode = statusCode;
    }

    public string Error { get; }
    public string Message { get; }
    public HttpStatusCode StatusCode { get; }
}


public class ProblemExceptionHandler : IExceptionHandler
{
    private readonly IProblemDetailsService _problemDetailsService;

    public ProblemExceptionHandler(IProblemDetailsService problemDetailsService)
    {
        _problemDetailsService = problemDetailsService;
    }

    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        ProblemDetails problemDetail;

        if (exception is ProblemException problemException)
        {
            problemDetail = new ProblemDetails
            {
                Status = (int)problemException.StatusCode,
                Title = problemException.Error,
                Detail = problemException.Message,
                Type = problemException.StatusCode.ToString(),
            };
        }
        else
        {
            problemDetail = new ProblemDetails
            {
                Status = 500,
                Title = "Unkown server error",
                Type = HttpStatusCode.InternalServerError.ToString(),
            };
        }

        httpContext.Response.StatusCode = (int)problemDetail.Status;
        return await _problemDetailsService.TryWriteAsync(
            new ProblemDetailsContext
            {
                HttpContext = httpContext,
                ProblemDetails = problemDetail
            }
        );
    }

}