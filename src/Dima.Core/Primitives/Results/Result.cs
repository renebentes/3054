namespace Dima.Core.Primitives.Results;

/// <summary>
/// Represents a result of operations with status information and possibly errors.
/// </summary>
public readonly record struct Result
    : IResult
{
    [Obsolete("Use factory methods such as Result.Success() or Result.Failure() instead.", error: true)]
    public Result()
    {
        Status = ResultStatus.Failure;
        Errors = null;
    }

    private Result(ResultStatus status)
    {
        Status = status;
        Errors = null;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="Result"/> class with a specified status and a collection of errors.
    /// </summary>
    /// <param name="status">The <see cref="ResultStatus"/>.</param>
    /// <param name="errors">The <see cref="Error"/> collection.</param>
    private Result(ResultStatus status, IEnumerable<Error> errors)
        : this(status)
    {
        ArgumentNullException.ThrowIfNull(errors);

        Error[] errorArray = [.. errors];

        if (errorArray.Length == 0)
        {
            throw new ArgumentException("The error collection cannot be empty.", nameof(errors));
        }

        Errors = errorArray;
    }

    ///<inheritdoc/>
    public IReadOnlyList<Error> Errors => field ?? [];

    ///<inheritdoc/>
    public bool IsFailure => !IsSuccess;

    ///<inheritdoc/>
    public bool IsSuccess => Status is ResultStatus.Ok or ResultStatus.Created or ResultStatus.NoContent;

    ///<inheritdoc/>
    public ResultStatus Status { get; }

    /// <summary>
    /// Represents a successful result that occurred during the creation of a resource.
    /// </summary>
    /// <returns>A <see cref="Result"/> with status Created.</returns>
    public static Result Created()
        => new(ResultStatus.Created);

    /// <summary>
    /// Represents a failure result that occurred during the operation with the specified error.
    /// </summary>
    /// <param name="error">The <see cref="Error"/>.</param>
    /// <returns>A new instance of <see cref="Result"/> with the specified error.</returns>
    public static Result Failure(Error error)
        => new(ResultStatus.Failure, [error]);

    /// <summary>
    /// Represents a failure result that occurred during the operation with a list of errors.
    /// </summary>
    /// <param name="errors">The list of <see cref="Error"/>s.</param>
    /// <returns>A new instance of <see cref="Result"/> with the list of errors.</returns>
    public static Result Failure(IEnumerable<Error> errors)
        => new(ResultStatus.Failure, errors);

    /// <summary>
    /// Represents an invalid result that occurred during the operation with a validation error.
    /// </summary>
    /// <param name="error">The validation <see cref="Error"/>.</param>
    /// <returns>A new instance of <see cref="Result"/> with the specified error.</returns>
    public static Result Invalid(Error error)
        => new(ResultStatus.Invalid, [error]);

    /// <summary>
    /// Represents an invalid result that occurred during the operation with a list of validation errors.
    /// </summary>
    /// <param name="errors">The list of validation <see cref="Error"/>s.</param>
    /// <returns>A new instance of <see cref="Result"/> with the specified error.</returns>
    public static Result Invalid(IEnumerable<Error> errors)
        => new(ResultStatus.Invalid, errors);

    /// <summary>
    /// Represents a result indicating that there is no content.
    /// </summary>
    /// <returns>A <see cref="Result"/> with status NoContent.</returns>
    public static Result NoContent()
        => new(ResultStatus.NoContent);

    /// <summary>
    /// Represents a result indicating that the requested resource was not found.
    /// </summary>
    /// <param name="error">The <see cref="Error"/>.</param>
    /// <returns>A <see cref="Result"/> with status NotFound.</returns>
    public static Result NotFound(Error error)
        => new(ResultStatus.NotFound, [error]);

    /// <summary>
    /// Represents a successful operation without return type.
    /// </summary>
    /// <returns>A <see cref="Result"/>.</returns>
    public static Result Success()
        => new(ResultStatus.Ok);

    /// <summary>
    /// Represents a successful result.
    /// </summary>
    /// <param name="value">The result value.</param>
    /// <returns>A <see cref="Result{TValue}"/> with status Ok.</returns>
    public static Result<TValue> Success<TValue>(TValue value)
        => new(value, ResultStatus.Ok);

    /// <summary>
    /// Represents a successful result that occurred during the creation of a resource.
    /// </summary>
    /// <param name="value">The value of the resource created.</param>
    /// <returns>A <see cref="Result{TValue}"/> with status Created.</returns>
    public static Result<TValue> Created<TValue>(TValue value)
        => new(value, ResultStatus.Created);

    /// <summary>
    /// Represents an invalid result that occurred during the operation with a validation error.
    /// </summary>
    /// <param name="error">The validation <see cref="Error"/>.</param>
    /// <returns>A new instance of <see cref="Result{TValue}"/> with the specified error.</returns>
    public static Result<TValue> Invalid<TValue>(Error error)
        => new(ResultStatus.Invalid, [error]);

    /// <summary>
    /// Represents an invalid result that occurred during the operation with a list of validation errors.
    /// </summary>
    /// <param name="errors">The list of validation <see cref="Error"/>s.</param>
    /// <returns>A new instance of <see cref="Result{TValue}"/> with the specified errors.</returns>
    public static Result<TValue> Invalid<TValue>(IEnumerable<Error> errors)
        => new(ResultStatus.Invalid, errors);

    /// <summary>
    /// Represents a failure result that occurred during the operation with an error.
    /// </summary>
    /// <param name="error">The <see cref="Error"/>.</param>
    /// <returns>A new instance of <see cref="Result{TValue}"/> with status Failure.</returns>
    public static Result<TValue> Failure<TValue>(Error error)
        => new(ResultStatus.Failure, [error]);

    /// <summary>
    /// Represents a failure result that occurred during the operation with a collection of errors.
    /// </summary>
    /// <param name="errors">The collection of <see cref="Error"/> instances.</param>
    /// <returns>A new instance of <see cref="Result{TValue}"/> with status Failure.</returns>
    public static Result<TValue> Failure<TValue>(IEnumerable<Error> errors)
        => new(ResultStatus.Failure, errors);

    /// <summary>
    /// Represents a result indicating that the requested resource was not found.
    /// </summary>
    /// <param name="error">The <see cref="Error"/>.</param>
    /// <returns>A <see cref="Result"/> with status NotFound.</returns>
    public static Result<TValue> NotFound<TValue>(Error error)

        => new(ResultStatus.NotFound, [error]);

    public bool Equals(Result other)
        => Status == other.Status
            && Errors.SequenceEqual(other.Errors);

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(Status);

        foreach (var error in Errors)
        {
            hash.Add(error);
        }

        return hash.ToHashCode();
    }
}
