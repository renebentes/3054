namespace Dima.Core.Primitives.Results;

/// <summary>
/// Represents an <see cref="Error"/> type
/// </summary>
public enum ErrorType
{
    Failure,
    Unexpected,
    Validation,
    Conflict,
    NotFound,
    Unauthorized,
    Forbidden,
}
