namespace Dima.UnitTests.Core.Primitives.Results;

public sealed class ResultTests
{
    private static readonly Error AnotherError = new("Sample.AnotherError", "Another error occurred.");
    private static readonly Error SampleError = new("Sample.Error", "A sample error occurred.");

    [Fact]
    public void Created_ShouldReturnCreatedStatusWithNoErrors()
    {
        // Act
        var result = Result.Created();

        // Assert
        result
            .Status
            .ShouldBe(ResultStatus.Created);
        result
            .IsSuccess
            .ShouldBeTrue();
        result
            .IsFailure
            .ShouldBeFalse();
        result
            .Errors
            .ShouldBeEmpty();
    }

    [Fact]
    public void DefaultInstance_WhenUninitialized_ShouldBeFailureWithEmptyErrors()
    {
        Result result = default;

        result
            .Status
            .ShouldBe(ResultStatus.Failure);
        result
            .IsSuccess
            .ShouldBeFalse();
        result
            .IsFailure
            .ShouldBeTrue();
        result
            .Errors
            .ShouldBeEmpty();
    }

    [Fact]
    public void Equality_WithDifferentErrors_ShouldNotBeEqual()
    {
        var first = Result.Failure(SampleError);
        var second = Result.Failure(AnotherError);

        first.ShouldNotBe(second);
        (first != second).ShouldBeTrue();
    }

    [Fact]
    public void Equality_WithDifferentStatusesAndSameErrors_ShouldNotBeEqual()
    {
        var first = Result.Failure(SampleError);
        var second = Result.Invalid(SampleError);

        first.ShouldNotBe(second);
        (first != second).ShouldBeTrue();
    }

    [Fact]
    public void Equality_WithEquivalentErrors_ShouldBeEqual()
    {
        // Arrange
        var first = Result.Failure(SampleError);
        var second = Result.Failure(new Error(
                                        SampleError.Code,
                                        SampleError.Message));

        // Assert
        first
            .Equals(second)
            .ShouldBeTrue();
        (first == second)
            .ShouldBeTrue();
        first
            .GetHashCode()
            .ShouldBe(
                second
                .GetHashCode());
    }

    [Fact]
    public void Equality_WithSameStatusAndSameErrorsInDifferentCollections_ShouldBeEqual()
    {
        List<Error> errors = [SampleError];
        var first = Result.Failure([SampleError]);
        var second = Result.Failure(errors);

        first
            .ShouldBe(second);
        (first == second)
            .ShouldBeTrue();
        first
            .GetHashCode()
            .ShouldBe(
                second
                .GetHashCode());
    }

    [Fact]
    public void Failure_WithEmptyErrorCollection_ShouldThrowArgumentException()
    {
        IEnumerable<Error> emptyErrors = [];

        Should
            .Throw<ArgumentException>(() => Result.Failure(emptyErrors));
    }

    [Fact]
    public void Failure_WithMultipleErrors_ShouldReturnFailureStatusWithAllErrors()
    {
        // Arrange
        Error[] errors = [
            new("error1", "error message"),
            new("error2", "error message")
        ];

        // Act
        var result = Result.Failure(errors);

        // Assert
        result
            .Status
            .ShouldBe(ResultStatus.Failure);
        result
            .IsSuccess
            .ShouldBeFalse();
        result
            .IsFailure
            .ShouldBeTrue();
        result
            .Errors
            .ShouldBe(errors);
    }

    [Fact]
    public void Failure_WithNullErrorCollection_ShouldThrowArgumentNullException()
    {
        IEnumerable<Error> nullErrors = null!;

        Should
            .Throw<ArgumentNullException>(() => Result.Failure(nullErrors));
    }

    [Fact]
    public void Failure_WithSingleError_ShouldReturnFailureStatusWithError()
    {
        // Arrange
        var error = new Error("error", "error message");

        // Act
        var result = Result.Failure(error);

        // Assert
        result
            .Status
            .ShouldBe(ResultStatus.Failure);
        result
            .IsSuccess
            .ShouldBeFalse();
        result
            .IsFailure
            .ShouldBeTrue();
        result
            .Errors
            .ShouldHaveSingleItem()
            .ShouldBe(error);
    }

    [Fact]
    public void Failure_WithSinglePassErrorCollection_ShouldEnumerateOnce()
    {
        var error = new Error("error", "error message");
        var enumerationCount = 0;

        IEnumerable<Error> GetErrors()
        {
            yield return ++enumerationCount > 1
                ? throw new InvalidOperationException("The collection can only be enumerated once.")
                : error;
        }

        var result = Result.Failure(GetErrors());

        result
            .Errors
            .ShouldHaveSingleItem()
            .ShouldBe(error);
    }

    [Fact]
    public void Invalid_WithMultipleErrors_ShouldReturnInvalidStatusWithAllErrors()
    {
        // Arrange
        IReadOnlyList<Error> errors = [
            new("invalid1", "invalid message"),
            new("invalid2", "invalid message")
        ];

        // Act
        var result = Result.Invalid(errors);

        // Assert
        result
            .Status
            .ShouldBe(ResultStatus.Invalid);
        result
            .IsSuccess
            .ShouldBeFalse();
        result
            .IsFailure
            .ShouldBeTrue();
        result
            .Errors
            .ShouldBe(errors);
    }

    [Fact]
    public void Invalid_WithNullErrorCollection_ShouldThrowArgumentNullException()
    {
        IEnumerable<Error> nullErrors = null!;

        Should.Throw<ArgumentNullException>(() => Result.Invalid(nullErrors));
    }

    [Fact]
    public void Invalid_WithSingleError_ShouldReturnInvalidStatusWithError()
    {
        // Arrange
        var error = new Error("invalid", "invalid message");

        // Act
        var result = Result.Invalid(error);

        // Assert
        result
            .Status
            .ShouldBe(ResultStatus.Invalid);
        result
            .IsSuccess
            .ShouldBeFalse();
        result
            .IsFailure
            .ShouldBeTrue();
        result
            .Errors
            .ShouldHaveSingleItem()
            .ShouldBe(error);
    }

    [Fact]
    public void NoContent_ShouldReturnNoContentStatusWithNoErrors()
    {
        // Act
        var result = Result.NoContent();

        // Assert
        result
            .Status
            .ShouldBe(ResultStatus.NoContent);
        result
            .IsSuccess
            .ShouldBeTrue();
        result
            .IsFailure
            .ShouldBeFalse();
        result
            .Errors
            .ShouldBeEmpty();
    }

    [Fact]
    public void NotFound_ShouldReturnNotFoundStatusWithSingleError()
    {
        Error error = new("notfound", "not found message");
        var result = Result.NotFound(error);

        result
            .Status
            .ShouldBe(ResultStatus.NotFound);
        result
            .IsSuccess
            .ShouldBeFalse();
        result
            .IsFailure
            .ShouldBeTrue();
        result
            .Errors
            .ShouldHaveSingleItem()
            .ShouldBe(error);
    }

    [Fact]
    public void Success_ShouldReturnOkStatusWithNoErrors()
    {
        // Act
        var result = Result.Success();

        // Assert
        result
            .Status
            .ShouldBe(ResultStatus.Ok);
        result
            .IsSuccess
            .ShouldBeTrue();
        result
            .IsFailure
            .ShouldBeFalse();
        result
            .Errors
            .ShouldBeEmpty();
    }
}
