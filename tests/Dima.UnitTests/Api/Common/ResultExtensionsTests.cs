using Dima.Api.Common;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace Dima.UnitTests.Api.Common;

public sealed class ResultExtensionsTests
{
    [Fact]
    public void ToValidationDictionary_MultipleErrorsWithSameCode_GroupsMessagesByCode()
    {
        // Arrange
        var errors = new List<Error>
        {
            new("Title", "Title is required."),
            new("Title", "Title must be at least 3 characters."),
            new("Description", "Description is too long."),
        };

        // Act
        var dictionary = errors.ToValidationDictionary();

        // Assert
        dictionary
            .Count
            .ShouldBe(2);
        dictionary
            .ShouldContainKey("Title");
        dictionary["Title"]
            .ShouldBe(["Title is required.", "Title must be at least 3 characters."]);
        dictionary
            .ShouldContainKey("Description");
        dictionary["Description"]
            .ShouldBe(["Description is too long."]);
    }

    [Fact]
    public void ToValidationDictionary_EmptyErrors_ReturnsEmptyDictionary()
    {
        // Arrange
        IReadOnlyList<Error> errors = [];

        // Act
        var dictionary = errors.ToValidationDictionary();

        // Assert
        dictionary
            .ShouldBeEmpty();
    }

    [Fact]
    public void ToCreatedResult_CreatedStatus_ReturnsCreatedWithResourceLocation()
    {
        // Arrange
        var result = Result.Created<long>(42);

        // Act
        var httpResult = result.ToCreatedResult(id => $"/categories/{id}");

        // Assert
        var created = httpResult.Result.ShouldBeOfType<Created<long>>();
        created
            .Location
            .ShouldBe("/categories/42");
        created
            .Value
            .ShouldBe(42);
    }

    [Fact]
    public void ToCreatedResult_InvalidStatus_ReturnsValidationProblem()
    {
        // Arrange
        var result = Result.Invalid<long>([
            new("Title", "Title is required."),
            new("Title", "Title must be unique."),
        ]);

        // Act
        var httpResult = result.ToCreatedResult(id => $"/categories/{id}");

        // Assert
        var problem = httpResult.Result.ShouldBeOfType<ValidationProblem>();
        problem
            .StatusCode
            .ShouldBe(StatusCodes.Status400BadRequest);
        problem
            .ProblemDetails.Errors["Title"]
            .ShouldBe(["Title is required.", "Title must be unique."]);
    }

    [Fact]
    public void ToCreatedResult_FailureStatus_ReturnsInternalServerErrorProblem()
    {
        // Arrange
        var error = new Error("Category.Failure", "Creation failed.");
        var result = Result.Failure<long>(error);

        // Act
        var httpResult = result.ToCreatedResult(id => $"/categories/{id}");

        // Assert
        var problem = httpResult.Result.ShouldBeOfType<ProblemHttpResult>();
        problem.StatusCode.ShouldBe(StatusCodes.Status500InternalServerError);
        problem.ProblemDetails!.Detail.ShouldBe(error.Message);
        problem.ProblemDetails.Extensions["errors"].ShouldBe(new[] { error });
    }

    [Fact]
    public void ToOkResult_OkStatus_ReturnsOk()
    {
        // Arrange
        var result = Result.Success<long>(42);

        // Act
        var httpResult = result.ToOkResult();

        // Assert
        var ok = httpResult.Result.ShouldBeOfType<Ok<long>>();
        ok
            .Value
            .ShouldBe(42);
    }

    [Fact]
    public void ToOkResult_NotFoundStatus_ReturnsNotFoundProblem()
    {
        // Arrange
        var error = new Error("Resource.NotFound", "Resource was not found.");
        var result = Result.NotFound<long>(error);

        // Act
        var httpResult = result.ToOkResult();

        // Assert
        var notFound = httpResult.Result.ShouldBeOfType<NotFound<ProblemDetails>>();
        notFound
            .StatusCode
            .ShouldBe(StatusCodes.Status404NotFound);
        notFound.Value!.Detail.ShouldBe(error.Message);
        notFound.Value.Extensions["errors"].ShouldBe(new[] { error });
    }

    [Fact]
    public void ToOkResult_InvalidStatus_ReturnsValidationProblem()
    {
        // Arrange
        var result = Result.Invalid<long>([
            new("Id", "Id must be positive."),
            new("Id", "Id must be numeric."),
        ]);

        // Act
        var httpResult = result.ToOkResult();

        // Assert
        var problem = httpResult.Result.ShouldBeOfType<ValidationProblem>();
        problem
            .StatusCode
            .ShouldBe(StatusCodes.Status400BadRequest);
        problem
            .ProblemDetails.Errors["Id"]
            .ShouldBe(["Id must be positive.", "Id must be numeric."]);
    }

    [Fact]
    public void ToOkResult_FailureStatus_ReturnsInternalServerErrorProblem()
    {
        // Arrange
        var error = new Error("Category.Failure", "Query failed.");
        var result = Result.Failure<long>(error);

        // Act
        var httpResult = result.ToOkResult();

        // Assert
        var problem = httpResult.Result.ShouldBeOfType<ProblemHttpResult>();
        problem.StatusCode.ShouldBe(StatusCodes.Status500InternalServerError);
        problem.ProblemDetails!.Detail.ShouldBe(error.Message);
        problem.ProblemDetails.Extensions["errors"].ShouldBe(new[] { error });
    }

    [Fact]
    public void ToNoContentResult_NoContentStatus_ReturnsNoContent()
    {
        // Arrange
        var result = Result.NoContent();

        // Act
        var httpResult = result.ToNoContentResult();

        // Assert
        var noContentResult = httpResult.Result.ShouldBeOfType<NoContent>();
        noContentResult
            .StatusCode
            .ShouldBe(StatusCodes.Status204NoContent);
    }

    [Fact]
    public void ToNoContentResult_NotFoundStatus_ReturnsNotFoundProblem()
    {
        // Arrange
        var error = new Error("Resource.NotFound", "Resource was not found.");
        var result = Result.NotFound(error);

        // Act
        var httpResult = result.ToNoContentResult();

        // Assert
        var notFound = httpResult.Result.ShouldBeOfType<NotFound<ProblemDetails>>();

        notFound
            .StatusCode
            .ShouldBe(StatusCodes.Status404NotFound);
        notFound
            .Value!
            .Detail
            .ShouldBe(error.Message);
        notFound
            .Value
            .Extensions["errors"]
            .ShouldBe(new[] { error });
    }

    [Fact]
    public void ToNoContentResult_InvalidStatus_ReturnsValidationProblem()
    {
        // Arrange
        var result = Result.Invalid([
            new("Title", "Title is required."),
            new("Description", "Description is too long."),
        ]);

        // Act
        var httpResult = result.ToNoContentResult();

        // Assert
        var problem = httpResult.Result.ShouldBeOfType<ValidationProblem>();
        problem
            .StatusCode
            .ShouldBe(StatusCodes.Status400BadRequest);
        problem
            .ProblemDetails
            .Errors["Title"]
            .ShouldBe(["Title is required."]);
        problem
            .ProblemDetails
            .Errors["Description"]
            .ShouldBe(["Description is too long."]);
    }

    [Fact]
    public void ToNoContentResult_UnexpectedStatus_ReturnsInternalServerError()
    {
        // Arrange
        Error error = new("Error", "Failure");
        var result = Result.Failure(error);

        // Act
        var httpResult = result.ToNoContentResult();

        // Assert
        var problem = httpResult.Result.ShouldBeOfType<ProblemHttpResult>();
        problem
            .StatusCode
            .ShouldBe(StatusCodes.Status500InternalServerError);
        problem
            .ProblemDetails
            .Detail!
            .ShouldContain("One or more errors");
    }

    [Fact]
    public void ToNotFoundResult_SingleError_Returns404WithErrorDetails()
    {
        // Arrange
        var error = new Error("Resource.NotFound", "Resource was not found.");
        var result = Result.NotFound(error);

        // Act
        var httpResult = result.ToNotFoundResult();

        // Assert
        httpResult
            .StatusCode
            .ShouldBe(StatusCodes.Status404NotFound);
        httpResult
            .Value!
            .Detail
            .ShouldBe(error.Message);
        httpResult
            .Value
            .Extensions["errors"].ShouldBe(new[] { error });
    }

    [Fact]
    public void ToUnprocessableEntityResult_MultipleErrors_Returns422WithGenericDetailAndErrors()
    {
        // Arrange
        Error[] errors =
        [
            new("Category.Invalid", "The category is invalid."),
            new("Category.Duplicate", "The category already exists.")
        ];
        var result = Result.Failure(errors);

        // Act
        var httpResult = result.ToUnprocessableEntityResult();

        // Assert
        httpResult
            .StatusCode
            .ShouldBe(StatusCodes.Status422UnprocessableEntity);
        httpResult
            .Value!
            .Detail
            .ShouldBe("One or more errors occurred while processing the request.");
        httpResult
            .Value
            .Extensions["errors"]
            .ShouldBe(errors);
    }

    [Fact]
    public void ToInternalServerErrorResult_NoErrors_Returns500WithGenericDetail()
    {
        // Arrange
        Result result = default;

        // Act
        var httpResult = result.ToInternalServerErrorResult();

        // Assert
        httpResult
            .StatusCode
            .ShouldBe(StatusCodes.Status500InternalServerError);
        httpResult
            .ProblemDetails!
            .Detail
            .ShouldBe("One or more errors occurred while processing the request.");
        httpResult
            .ProblemDetails
            .Extensions
            .ShouldNotContainKey("errors");
    }
}
