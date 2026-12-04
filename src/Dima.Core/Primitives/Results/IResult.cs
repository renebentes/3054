namespace Dima.Core.Primitives.Results;

/// <summary>
/// Defines the contract for an operation result.
/// </summary>
public interface IResult
{
    /// <summary>
    /// Gets the collection of errors.
    /// </summary>
    IReadOnlyList<Error> Errors { get; }

    /// <summary>
    /// Gets a value indicating whether the result is a failure.
    /// </summary>
    bool IsFailure { get; }

    /// <summary>
    /// Gets a value indicating whether the result is successful.
    /// </summary>
    bool IsSuccess { get; }

    /// <summary>
    /// Gets the status of the result.
    /// </summary>
    ResultStatus Status { get; }
}
