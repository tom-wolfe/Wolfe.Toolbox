using System.Collections;
using System.Diagnostics.CodeAnalysis;

namespace Wolfe.Toolbox.Results;

/// <summary>
/// Gathers the errors of an operation with several parts, so that it can report all of them and not only the first.
/// </summary>
public sealed class ErrorCollector : IReadOnlyCollection<Error>
{
    private readonly List<Error> _errors = [];

    /// <inheritdoc />
    public int Count => _errors.Count;

    /// <summary>
    /// Whether nothing has gone wrong so far.
    /// </summary>
    public bool IsEmpty => _errors.Count == 0;

    /// <summary>
    /// Adds an error.
    /// </summary>
    /// <param name="error">What was wrong.</param>
    public void Add(Error error) => _errors.Add(error);

    /// <summary>
    /// Adds several errors.
    /// </summary>
    /// <param name="errors">Everything that was wrong.</param>
    public void Add(IEnumerable<Error> errors) => _errors.AddRange(errors);

    /// <summary>
    /// Adds the errors of a result, if it has any.
    /// </summary>
    /// <typeparam name="T">The type of the result's value, which is ignored.</typeparam>
    /// <param name="result">The result to take the errors of.</param>
    public void Add<T>(Result<T> result) where T : notnull => _errors.AddRange(result.Errors);

    /// <summary>
    /// Adds the errors of a partial result, if it has any.
    /// </summary>
    /// <typeparam name="T">The type of the result's value, which is ignored.</typeparam>
    /// <param name="result">The result to take the errors of.</param>
    public void Add<T>(PartialResult<T> result) where T : notnull => _errors.AddRange(result.Errors);

    /// <summary>
    /// Adds the errors of a result, and takes its value.
    /// </summary>
    /// <typeparam name="T">The type of the result's value.</typeparam>
    /// <param name="result">The result to open.</param>
    /// <param name="value">The value, when there is one.</param>
    /// <returns>Whether there is a value.</returns>
    public bool TryTake<T>(Result<T> result, [NotNullWhen(true)] out T? value) where T : notnull
    {
        Add(result);
        return result.TryGetValue(out value, out _);
    }

    /// <summary>
    /// Adds the errors of a partial result, and takes its value, which it may have despite them.
    /// </summary>
    /// <typeparam name="T">The type of the result's value.</typeparam>
    /// <param name="result">The result to open.</param>
    /// <param name="value">The value, when there is one.</param>
    /// <returns>Whether there is a value.</returns>
    public bool TryTake<T>(PartialResult<T> result, [NotNullWhen(true)] out T? value) where T : notnull
    {
        Add(result);
        return result.TryGetValue(out value, out _);
    }

    /// <summary>
    /// The errors gathered so far.
    /// </summary>
    public ErrorCollection ToErrors() => [.. _errors];

    /// <summary>
    /// The given value if nothing went wrong, or else the errors.
    /// </summary>
    /// <typeparam name="T">The type of the value.</typeparam>
    /// <param name="value">What the operation produced.</param>
    public Result<T> ToResult<T>(T value) where T : notnull => IsEmpty ? new Result<T>(value) : new Result<T>(ToErrors());

    /// <summary>
    /// The given value, along with whatever went wrong.
    /// </summary>
    /// <typeparam name="T">The type of the value.</typeparam>
    /// <param name="value">What the operation produced.</param>
    public PartialResult<T> ToPartialResult<T>(T value) where T : notnull => new(value, ToErrors());

    /// <inheritdoc />
    public IEnumerator<Error> GetEnumerator() => _errors.GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
