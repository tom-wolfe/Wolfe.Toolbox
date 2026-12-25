namespace Wolfe.Toolbox.Results;

/// <summary>
/// One reason an operation failed.
/// </summary>
/// <remarks>
/// You can subclass <see cref="Error"/> to extend the data it takes..
/// </remarks>
/// <param name="Kind">What sort of thing went wrong.</param>
/// <param name="Message">A message describing what was wrong.</param>
public record Error(ErrorKind Kind, string Message)
{
    /// <summary>
    /// Creates an error of kind <see cref="ErrorKind.Failure"/>.
    /// </summary>
    /// <param name="message">A message describing what was wrong.</param>
    public static Error Failure(string message) => new(ErrorKind.Failure, message);

    /// <summary>
    /// Creates an error of kind <see cref="ErrorKind.Invalid"/>.
    /// </summary>
    /// <param name="message">A message describing what was wrong.</param>
    public static Error Invalid(string message) => new(ErrorKind.Invalid, message);

    /// <summary>
    /// Creates an error of kind <see cref="ErrorKind.Unauthenticated"/>.
    /// </summary>
    /// <param name="message">A message describing what was wrong.</param>
    public static Error Unauthenticated(string message) => new(ErrorKind.Unauthenticated, message);

    /// <summary>
    /// Creates an error of kind <see cref="ErrorKind.Forbidden"/>.
    /// </summary>
    /// <param name="message">A message describing what was wrong.</param>
    public static Error Forbidden(string message) => new(ErrorKind.Forbidden, message);

    /// <summary>
    /// Creates an error of kind <see cref="ErrorKind.NotFound"/>.
    /// </summary>
    /// <param name="message">A message describing what was wrong.</param>
    public static Error NotFound(string message) => new(ErrorKind.NotFound, message);

    /// <summary>
    /// Creates an error of kind <see cref="ErrorKind.Conflict"/>.
    /// </summary>
    /// <param name="message">A message describing what was wrong.</param>
    public static Error Conflict(string message) => new(ErrorKind.Conflict, message);

    /// <summary>
    /// Creates an error of kind <see cref="ErrorKind.Unavailable"/>.
    /// </summary>
    /// <param name="message">A message describing what was wrong.</param>
    public static Error Unavailable(string message) => new(ErrorKind.Unavailable, message);
}
