using Dima.Api.Common;
using Dima.Core.Categories.UpdateCategory;
using Microsoft.AspNetCore.Http.HttpResults;

namespace Dima.Api.Categories.UpdateCategory;

/// <summary>
/// Provides the endpoint mapping for updating an existing category.
/// </summary>
/// <remarks>
/// Maps an HTTP PUT operation at <c>/{id:long}</c>. The category identifier comes from
/// the route and the updated title and description come from the request body.
/// </remarks>
internal static class UpdateCategoryEndpoint
{
    /// <summary>
    /// Maps the endpoint for updating an existing category.
    /// </summary>
    /// <remarks>
    /// Handles an HTTP PUT request to update a category identified by the route identifier.
    /// The endpoint can return:
    /// <list type="bullet">
    /// <item><description><see cref="NoContent"/> with status 204 when the update succeeds.</description></item>
    /// <item><description><see cref="NotFound{Error}"/> with status 404 when the category does not exist.</description></item>
    /// <item><description><see cref="ValidationProblem"/> with status 400 when the request is invalid.</description></item>
    /// <item><description><see cref="ProblemHttpResult"/> with status 500 when an unexpected error occurs.</description></item>
    /// </list>
    /// </remarks>
    /// <param name="endpoint">The <see cref="IEndpointRouteBuilder"/> to which the endpoint is added.</param>
    /// <returns>The route builder with the update category endpoint mapped.</returns>
    internal static IEndpointRouteBuilder MapUpdateCategoryEndpoint(this IEndpointRouteBuilder endpoint)
    {
        endpoint
            .MapPut("/{id:long}", HandleAsync)
            .WithName("Categories: Update")
            .WithSummary("Update an existing category.")
            .WithDescription("Updates a category by its route identifier using the supplied title and optional description.");

        return endpoint;
    }

    /// <summary>
    /// Processes an update request for a category and returns the result.
    /// </summary>
    /// <param name="handler">The handler responsible for processing the update request.</param>
    /// <param name="id">The unique identifier of the category to be updated.</param>
    /// <param name="request">The request containing the new category title and optional description.
    /// Its identifier is replaced with the route <paramref name="id"/>.</param>
    /// <param name="cancellationToken">The cancellation token used to stop the operation.</param>
    /// <returns>
    /// A task containing the HTTP result for the update operation: no content on success,
    /// a validation problem for invalid input, not found when the category is missing,
    /// or an internal server error for unexpected failures.
    /// </returns>
    private static async Task<Results<NoContent, NotFound<Error>, ValidationProblem, ProblemHttpResult>> HandleAsync(
        IUpdateCategoryHandler handler,
        long id,
        UpdateCategoryRequest request,
        CancellationToken cancellationToken = default)
    {
        request = request with { Id = id };

        var result = await handler.HandleAsync(request, cancellationToken);
        return result.ToNoContentResult();
    }
}
