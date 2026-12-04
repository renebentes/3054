namespace Dima.Core.Primitives.Results;

/// <summary>
/// Represents the result of some operation, with status information and possibly a value and an error.
/// </summary>
/// <typeparam name="TValue">The result value type.</typeparam>
public readonly record struct Result<TValue>
    : IResult
{
    [Obsolete("Use factory methods such as Result.Success(value) or Result.Failure<TValue>(error) instead.", error: true)]
    public Result()
    {
        Value = default!;
        Status = ResultStatus.Failure;
        Errors = null;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="Result{TValue}"/> class.
    /// </summary>
    /// <param name="value">The result value.</param>
    /// <param name="status">The result status.</param>
    internal Result(
        TValue value,
        ResultStatus status)
    {
        Value = value;
        Status = status;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="Result{TValue}"/> class.
    /// </summary>
    /// <param name="status">The result status.</param>
    /// <param name="errors">The collection of errors.</param>
    internal Result(
        ResultStatus status,
        IEnumerable<Error> errors)
        : this(default!, status)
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
    /// Gets the result value if the result is successful, otherwise throws an exception.
    /// </summary>
    /// <returns>The result value if the result is successful.</returns>
    /// <exception cref="InvalidOperationException">Throws when <see cref="Result.IsSuccess"/> is false.</exception>
    public TValue Value
        => HasValue
            ? field
            : throw new InvalidOperationException("Cannot access value for a failure result.");

    /// <summary>
    /// Gets a value indicating whether the result carries a valid payload value.
    /// </summary>
    public bool HasValue => Status is ResultStatus.Ok or ResultStatus.Created;

    /// <summary>
    /// Implicitly converts a failed <see cref="Result"/> to a <see cref="Result{TValue}"/>.
    /// </summary>
    /// <param name="result">The result to convert.</param>
    /// <exception cref="InvalidOperationException">Thrown when attempting to convert a successful <see cref="Result"/> without a value.</exception>
    public static implicit operator Result<TValue>(Result result)
        => result.IsSuccess
            ? throw new InvalidOperationException(
                    $"Cannot implicitly convert a successful {nameof(Result)} to {nameof(Result<>)} without a value.")
            : new(result.Status, result.Errors);

    public bool Equals(Result<TValue> other)
        => Status == other.Status
            && (!HasValue || EqualityComparer<TValue>.Default.Equals(Value, other.Value))
            && Errors.SequenceEqual(other.Errors);

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(Status);

        if (HasValue)
        {
            hash.Add(Value);
        }

        foreach (var error in Errors)
        {
            hash.Add(error);
        }

        return hash.ToHashCode();
    }
}
