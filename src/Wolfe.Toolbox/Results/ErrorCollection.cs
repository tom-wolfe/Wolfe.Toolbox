using System.Collections;
using System.Collections.Immutable;
using System.Runtime.CompilerServices;

namespace Wolfe.Toolbox.Results;

/// <summary>
/// The errors of a result, in the order they were found. Two collections are equal when their errors are.
/// </summary>
/// <remarks>
/// It never changes, so results can share one. To gather errors as they are found, use <see cref="ErrorCollector"/>.
/// </remarks>
[CollectionBuilder(typeof(ErrorCollection), nameof(Create))]
public sealed class ErrorCollection : IReadOnlyList<Error>, IEquatable<ErrorCollection>
{
    private readonly ImmutableArray<Error> _errors;

    private ErrorCollection(ImmutableArray<Error> errors) => _errors = errors;

    /// <summary>
    /// The collection with no errors in it.
    /// </summary>
    public static ErrorCollection Empty { get; } = new([]);

    /// <inheritdoc />
    public int Count => _errors.Length;

    /// <summary>
    /// Whether there are no errors.
    /// </summary>
    public bool IsEmpty => _errors.IsEmpty;

    /// <summary>
    /// The first error found. Throws when empty.
    /// </summary>
    /// <exception cref="InvalidOperationException">There are no errors.</exception>
    public Error FirstError => IsEmpty ? throw new InvalidOperationException("There are no errors.") : _errors[0];

    /// <inheritdoc />
    public Error this[int index] => _errors[index];

    /// <summary>
    /// Creates a collection of the given errors, which is what a collection expression calls.
    /// </summary>
    /// <param name="errors">The errors to hold.</param>
    public static ErrorCollection Create(ReadOnlySpan<Error> errors) => errors.IsEmpty ? Empty : new([.. errors]);

    /// <inheritdoc />
    public bool Equals(ErrorCollection? other) => other is not null && _errors.SequenceEqual(other._errors);

    /// <inheritdoc />
    public override bool Equals(object? obj) => Equals(obj as ErrorCollection);

    /// <inheritdoc />
    public override int GetHashCode()
    {
        var hash = new HashCode();
        foreach (var error in _errors)
        {
            hash.Add(error);
        }

        return hash.ToHashCode();
    }

    /// <inheritdoc />
    public IEnumerator<Error> GetEnumerator() => ((IEnumerable<Error>)_errors).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
