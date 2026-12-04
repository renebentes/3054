using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace Dima.Api.Common;

/// <summary>
/// Provides extension members for converting <see cref="Result"/> and
/// <see cref="Result{TValue}"/> instances into ASP.NET Core HTTP results, and for formatting
/// <see cref="Error"/> collections as validation or problem details.
/// </summary>
/// <remarks>
/// Invalid results are represented as 400 validation responses, not-found results as 404
/// problem responses, failure results as 422 problem responses, and unsupported statuses as
/// 500 problem responses.
/// </remarks>
public static class ResultExtensions
{
    extension(IReadOnlyList<Error> errors)
    {
        /// <summary>
        /// Converts a collection of <see cref="Error"/> instances into a dictionary compatible
        /// with <see cref="TypedResults.ValidationProblem"/>.
        /// </summary>
        /// <returns>An <see cref="IDictionary{TKey, TValue}"/> mapping error codes to their
        /// corresponding messages.</returns>
        public IDictionary<string, string[]> ToValidationDictionary()
        {
            return errors
                .GroupBy(e => e.Code)
                .ToDictionary(
                    group => group.Key,
                    group => group
                    .Select(e => e.Message)
                    .ToArray());
        }

        /// <summary>
        /// Creates problem details for the specified HTTP status code from this collection of errors.
        /// </summary>
        /// <param name="statusCode">The HTTP status code to include in the problem details.</param>
        /// <returns>
        /// A <see cref="ProblemDetails"/> instance whose detail is the sole error message when
        /// there is exactly one error, or a generic message when there are multiple errors.
        /// The original errors are included in the <c>errors</c> extension.
        /// </returns>
        private ProblemDetails ToProblemDetails(int statusCode)
        {
            string detail = errors.Count == 1
                ? errors[0].Message
                : "One or more errors occurred while processing the request.";

            ProblemDetails problem = new()
            {
                Detail = detail,
                Status = statusCode
            };

            if (errors.Count > 0)
            {
                problem.Extensions.TryAdd("errors", errors);
            }

            return problem;
        }
    }

    extension<TValue>(Result<TValue> result)
    {
        /// <summary>
        /// Converts a <see cref="Result{TValue}"/> from a creation operation into an
        /// HTTP <see cref="Results{TResult1, TResult2, TResult3}"/>.
        /// </summary>
        /// <typeparam name="TValue">The type of the created resource.</typeparam>
        /// <param name="createdUriFactory">A factory function that generates the URI
        /// for the newly created resource using its value.</param>
        /// <returns>
        /// A <see cref="Created{TValue}"/> (201) if successful,
        /// a <see cref="ValidationProblem"/> (400) if validation failed,
        /// or a <see cref="ProblemHttpResult"/> (500) for any other result status.
        /// </returns>
        public Results<Created<TValue>, ValidationProblem, ProblemHttpResult> ToCreatedResult(
            Func<TValue, string> createdUriFactory)
            => result.Status switch
            {
                ResultStatus.Created => TypedResults.Created(createdUriFactory(result.Value), result.Value),
                ResultStatus.Invalid => TypedResults.ValidationProblem(result.Errors.ToValidationDictionary()),
                _ => result.ToInternalServerErrorResult()
            };

        /// <summary>
        /// Converts a <see cref="Result{TValue}"/> from a query operation into an HTTP <see cref="Results{TResult1, TResult2, TResult3, TResult4}"/>.
        /// </summary>
        /// <typeparam name="TValue">The type of the queried resource.</typeparam>
        /// <returns>
        /// An <see cref="Ok{TValue}"/> (200) if successful,
        /// a <see cref="NotFound{ProblemDetails}"/> (404) if the resource was not found,
        /// a <see cref="ValidationProblem"/> (400) if request parameters were invalid,
        /// or a <see cref="ProblemHttpResult"/> (500) for any other result status.
        /// </returns>
        public Results<Ok<TValue>, NotFound<Error>, ValidationProblem, ProblemHttpResult> ToOkResult()
            => result.Status switch
            {
                ResultStatus.Ok => TypedResults.Ok(result.Value),
                ResultStatus.NotFound => TypedResults.NotFound(result.Errors[0]),
                ResultStatus.Invalid => TypedResults.ValidationProblem(result.Errors.ToValidationDictionary()),
                _ => result.ToInternalServerErrorResult()
            };
    }

    extension(Result result)
    {
        /// <summary>
        /// Converts a non-generic <see cref="Result"/> from an update or delete operation into an HTTP
        /// <see cref="Results{TResult1, TResult2, TResult3, TResult4}"/>.
        /// </summary>
        /// <returns>
        /// A <see cref="NoContent"/> (204) if successful,
        /// a <see cref="NotFound{Error}"/> (404) if the target was not found,
        /// a <see cref="ValidationProblem"/> (400) if validation failed,
        /// or a <see cref="ProblemHttpResult"/> (500) for any other result status.
        /// </returns>
        public Results<NoContent, NotFound<Error>, ValidationProblem, ProblemHttpResult> ToNoContentResult()
            => result.Status switch
            {
                ResultStatus.NoContent => TypedResults.NoContent(),
                ResultStatus.NotFound => TypedResults.NotFound(result.Errors[0]),
                ResultStatus.Invalid => TypedResults.ValidationProblem(result.Errors.ToValidationDictionary()),
                _ => result.ToInternalServerErrorResult()
            };
    }

    extension(Core.Primitives.Results.IResult result)
    {
        /// <summary>
        /// Converts this result into an HTTP 404 not-found response.
        /// </summary>
        /// <returns>
        /// A <see cref="NotFound{ProblemDetails}"/> containing the result errors as problem details.
        /// </returns>
        public NotFound<ProblemDetails> ToNotFoundResult()
            => TypedResults.NotFound(
                result.Errors.ToProblemDetails(StatusCodes.Status404NotFound));

        /// <summary>
        /// Converts this result into an HTTP 422 unprocessable-entity response.
        /// </summary>
        /// <returns>
        /// An <see cref="UnprocessableEntity{ProblemDetails}"/> containing the result errors as problem details.
        /// </returns>
        public UnprocessableEntity<ProblemDetails> ToUnprocessableEntityResult()
            => TypedResults.UnprocessableEntity(
                result.Errors.ToProblemDetails(StatusCodes.Status422UnprocessableEntity));

        /// <summary>
        /// Converts this result into an HTTP 500 internal-server-error response.
        /// </summary>
        /// <returns>
        /// A <see cref="ProblemHttpResult"/> containing the result errors as problem details.
        /// </returns>
        public ProblemHttpResult ToInternalServerErrorResult()
            => TypedResults.Problem(
                result.Errors.ToProblemDetails(StatusCodes.Status500InternalServerError));
    }
}
