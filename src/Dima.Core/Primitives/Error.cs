namespace Dima.Core.Primitives;

/// <summary>
/// Represents a domain error object.
/// </summary>
/// <param name="Code">The machine-readable error code.</param>
/// <param name="Message">The human-readable error message.</param>
public readonly record struct Error(string Code, string Message)
{
    /// <inheritdoc/>
    public override string ToString()
        => Message;
}
