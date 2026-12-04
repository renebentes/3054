namespace Dima.Core.Primitives.Results;

/// <summary>
/// Represents a <see cref="Result"/> status
/// </summary>
public enum ResultStatus
{
    Failure = 0,
    Ok = 1,
    Invalid = 2,
    Created = 3,
    NotFound = 4,
    NoContent = 5
}
