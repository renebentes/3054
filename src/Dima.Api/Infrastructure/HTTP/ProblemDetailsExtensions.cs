using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Mvc;

namespace Dima.Api.Infrastructure.HTTP;

/// <summary>
/// Provides extension members for enriching ASP.NET Core problem details with HTTP request context.
/// </summary>
internal static class ProblemDetailsExtensions
{
    extension(ProblemDetails problemDetails)
    {
        /// <summary>
        /// Adds the request method and path, trace identifier, and distributed-tracing activity identifier
        /// to problem details.
        /// </summary>
        /// <remarks>
        /// The instance is set only when it has not already been assigned. Existing values are preserved
        /// for the <c>requestId</c> and <c>traceId</c> extensions.
        /// </remarks>
        /// <param name="httpContext">The HTTP context associated with the current request.</param>
        internal void EnrichWithContext(HttpContext httpContext)
        {
            problemDetails.Instance ??= $"{httpContext.Request.Method} {httpContext.Request.Path}";
            problemDetails.Extensions.TryAdd("requestId", httpContext.TraceIdentifier);

            var activity = httpContext.Features.Get<IHttpActivityFeature>()?.Activity;
            problemDetails.Extensions.TryAdd("traceId", activity?.Id);
        }
    }
}
