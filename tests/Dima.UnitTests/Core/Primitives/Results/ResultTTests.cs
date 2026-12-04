namespace Dima.UnitTests.Core.Primitives.Results;

public sealed class ResultTTests
{
    [Fact]
    public void Created_WithValue_ShouldReturnCreatedStatusWithValue()
    {
        // Arrange
        const string value = "Test Value";

        // Act
        var result = Result.Created(value);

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
            .HasValue
            .ShouldBeTrue();
        result
            .Value
            .ShouldBe(value);
        result
            .Errors
            .ShouldBeEmpty();
    }

    [Fact]
    public void DefaultInstance_WhenUninitialized_ShouldBeFailureWithEmptyErrorsAndWithoutValue()
    {
        Result<long> result = default;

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
            .HasValue
            .ShouldBeFalse();
        result
            .Errors
            .ShouldBeEmpty();
    }

    [Fact]
    public void DefaultInstance_WhenUninitialized_ShouldThrowInvalidOperationExceptionWhenAccessingValue()
    {
        Result<long> result = default;

        Should.Throw<InvalidOperationException>(() => _ = result.Value);
    }

    [Fact]
    public void EqualsAndGetHashCode_WithEquivalentFailures_ShouldNotAccessValue()
    {
        // Arrange
        var error = new Error("error", "error message");
        var first = Result.Invalid<string>(error);
        var second = Result.Invalid<string>(new Error(error.Code, error.Message));

        // Assert
        first
            .Equals(second)
            .ShouldBeTrue();
        first
            .GetHashCode()
            .ShouldBe(second.GetHashCode());
    }

    [Fact]
    public void Equals_WithSuccessfulResults_ShouldCompareValues()
    {
        Result<string> first = Result.Success("first");
        Result<string> second = Result.Success("second");

        first
            .Equals(second)
            .ShouldBeFalse();
    }

    [Fact]
    public void Failure_WithMultipleErrors_ShouldReturnFailureStatus()
    {
        Error[] errors =
        [
            new("Error Code 1", "Error Message 1"),
            new("Error Code 2", "Error Message 2")
        ];

        var result = Result.Failure<string>(errors);

        result
            .Status
            .ShouldBe(ResultStatus.Failure);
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

        Should.Throw<ArgumentNullException>(() => Result.Failure(nullErrors));
    }

    [Fact]
    public void Failure_WithSingleError_ShouldReturnFailureStatus()
    {
        var error = new Error("error", "error message");

        var result = Result.Failure<string>(error);

        result
            .Status
            .ShouldBe(ResultStatus.Failure);
        result
            .IsFailure
            .ShouldBeTrue();
        result
            .Errors
            .ShouldHaveSingleItem()
            .ShouldBe(error);
    }

    [Fact]
    public void ImplicitConversionFromResult_ShouldReturnResultWithSameStatusAndErrors()
    {
        // Arrange
        var errors = new List<Error>
        {
            new("Error Code 1", "Error Message 1"),
            new("Error Code 2", "Error Message 2")
        };

        var result = Result.Failure(errors);

        // Act
        Result<string> resultWithErrors = result;

        // Assert
        resultWithErrors
            .IsSuccess
            .ShouldBeFalse();
        resultWithErrors
            .Status
            .ShouldBe(result.Status);
        resultWithErrors
            .Errors
            .ShouldBe(errors);
    }


    [Fact]
    public void Invalid_ShouldHaveStatusInvalid()
    {
        // Arrange
        var error = new Error("Error Code", "Error Message");

        // Act
        var result = Result.Invalid<string>(error);

        // Assert
        result
            .IsSuccess
            .ShouldBeFalse();
        result
            .Status
            .ShouldBe(ResultStatus.Invalid);
        result
            .Errors
            .ShouldContain(e => e == error);
    }

    [Fact]
    public void Invalid_WithEmptyErrorCollection_ShouldThrowArgumentException()
    {
        IEnumerable<Error> emptyErrors = [];

        Should
            .Throw<ArgumentException>(() => Result.Invalid<string>(emptyErrors));
    }

    [Fact]
    public void Invalid_WithMultipleErrors_ShouldHaveStatusInvalid()
    {
        // Arrange
        var errors = new List<Error>
        {
            new("Error Code 1", "Error Message 1"),
            new("Error Code 2", "Error Message 2")
        };

        // Act
        var result = Result.Invalid<string>(errors);

        // Assert
        result
            .IsSuccess
            .ShouldBeFalse();
        result
            .Status
            .ShouldBe(ResultStatus.Invalid);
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
    public void Invalid_WithSinglePassErrorCollection_ShouldEnumerateOnce()
    {
        var error = new Error("error", "error message");
        var enumerationCount = 0;

        IEnumerable<Error> GetErrors()
        {
            yield return ++enumerationCount > 1
                ? throw new InvalidOperationException("The collection can only be enumerated once.")
                : error;
        }

        var result = Result.Invalid<string>(GetErrors());

        result
            .Errors
            .ShouldHaveSingleItem()
            .ShouldBe(error);
    }

    [Fact]
    public void NotFound_ShouldReturnNotFoundStatusWithSingleError()
    {
        Error error = new("notfound", "not found message");
        var result = Result.NotFound<string>(error);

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
    public void Success_WithValue_ShouldReturnStatusOkWithValue()
    {
        // Arrange
        const string value = "Test Value";

        // Act
        var result = Result.Success(value);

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
            .HasValue
            .ShouldBeTrue();
        result
            .Value
            .ShouldBe(value);
        result
            .Errors
            .ShouldBeEmpty();
    }

    [Fact]
    public void Value_ShouldThrowException_WhenResultIsFailure()
    {
        // Arrange
        var error = new Error("Error Code", "Error Message");
        var result = Result.Invalid<string>(error);

        // Act
        Action action = () => _ = result.Value;

        // Assert
        action.ShouldThrow<InvalidOperationException>();
    }
}
