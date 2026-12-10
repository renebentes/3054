
namespace Dima.Core.Primitives;

/// <summary>
/// Represents a domain error object.
/// </summary>
/// <param name="Code">The machine-readable error code.</param>
/// <param name="Message">The human-readable error message.</param>
public readonly record struct Error
{
    public string Code { get; }

    public string Message { get; }

    public ErrorType Type { get; }

    public IReadOnlyDictionary<string, object> Metadata { get; }

    private Error(
        string code,
        string message,
        ErrorType type,
        Dictionary<string, object>? metadata = null)
    {
        Code = code;
        Message = message;
        Type = type;
        Metadata = metadata is { Count: > 0 } ? metadata : [];
    }

    public static Error Failure(
        string code = "General.Failure",
        string message = "A failure has occurred.")
        => new(code, message, ErrorType.Failure);

    public static Error Validation(
        string code = "General.Validation",
        string message = "A validation error has occurred.")
        => new(code, message, ErrorType.Validation);

    public static Error NotFound(
        string code = "General.NotFound",
        string message = "The requested resource was not found.")
        => new(code, message, ErrorType.NotFound);

    public static Error Conflict(
        string code = "General.Conflict",
        string message = "A conflict has occurred.")
        => new(code, message, ErrorType.Conflict);

    public Error WithMetadata(string key, object value)
    {
        var metadata = new Dictionary<string, object>(Metadata) { [key] = value };
        return new(Code, Message, Type, metadata);
    }

    /// <inheritdoc/>
    public override string ToString()
        => Message;
}
