using Microsoft.AspNetCore.Diagnostics;
using System.Net;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace GlobalExHandlerWebAPI.Infrastructure
{
    public class GlobalExceptionHandler : IExceptionHandler
    {
        private readonly ILogger<GlobalExceptionHandler> _logger;
        public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
        {
            _logger = logger;
        }
        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            _logger.LogError(exception, "An unhandled exception occurred. {Message}, " +
                "machine: {MachineName}, TraceID: {TraceId}", exception.Message, 
                Environment.MachineName, httpContext.TraceIdentifier   );

            var (statusCode, title, detail) = exception switch
            {
                CertOutOfSlotException => (
                    (int)HttpStatusCode.Conflict,
                    "Certification Out of Slots",
                    exception.Message),
                KeyNotFoundException => (
                    (int)HttpStatusCode.NotFound,
                    "Resource Not Found",
                    exception.Message),
                    UnauthorizedAccessException => (
                    (int)HttpStatusCode.Forbidden,
                    "Access Denied",
                    exception.Message), 
            _ => (
                    (int)HttpStatusCode.InternalServerError,
                    "Internal Server Error",
                    "An unexpected error occurred on the server.")
            };

            //var customErrorResponse = new
            //{
            //    StatusCode = statusCode,
            //    Title = title,
            //    Details = detail,
            //    TraceId = httpContext.TraceIdentifier
            //};

            var problemdetails = new ProblemDetails
            {
                Status = statusCode,
                Title = title,
                Detail = detail,
                Type = $"https://httpstatuses.com/{statusCode}",
                Instance = httpContext.Request.Path,
            };

            problemdetails.Extensions.Add("TraceId", httpContext.TraceIdentifier);

            // 4. Configure response context for standard JSON
            httpContext.Response.StatusCode = statusCode;
            httpContext.Response.ContentType = "application/problem+json";

            // 5. Serialize the custom object back to the client
            await httpContext.Response.WriteAsJsonAsync(problemdetails, cancellationToken);

            return true;
        }
    }
}
