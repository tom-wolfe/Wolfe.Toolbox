namespace Wolfe.Toolbox.Results;

/// <summary>
/// A value produced despite errors: the case of a <see cref="PartialResult{T}"/> that has both.
/// </summary>
/// <typeparam name="T">The type of the value.</typeparam>
/// <param name="Value">What could be produced.</param>
/// <param name="Errors">What went wrong.</param>
public sealed record Partial<T>(T Value, ErrorCollection Errors) where T : notnull;
