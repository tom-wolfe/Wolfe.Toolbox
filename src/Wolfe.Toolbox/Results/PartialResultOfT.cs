using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace Wolfe.Toolbox.Results;

/// <summary>
/// The value an operation produced, the errors that stopped it, or both.
/// </summary>
/// <remarks>
/// A <see cref="Result{T}"/> converts to one implicitly. The other way loses the difference between a partial value and
/// none, so it is asked for with <see cref="ToResult"/>. A <c>switch</c> over <typeparamref name="T"/>,
/// <see cref="ErrorCollection"/> and <see cref="Partial{T}"/> is exhaustive.
/// </remarks>
/// <typeparam name="T">The type of the value.</typeparam>
[Union]
public sealed class PartialResult<T> : PartialResult<T>.IUnionMembers where T : notnull
{
    internal PartialResult(T value, ErrorCollection errors)
    {
        if (value is null)
        {
            throw new ArgumentNullException(nameof(value));
        }

        ArgumentNullException.ThrowIfNull(errors);
        Value = value;
        HasValue = true;
        Errors = errors;
    }

    internal PartialResult(ErrorCollection errors)
    {
        ArgumentNullException.ThrowIfNull(errors);
        if (errors.IsEmpty)
        {
            throw new ArgumentException("A result with no value has at least one error.", nameof(errors));
        }

        Errors = errors;
    }

    /// <summary>
    /// The value, when there is one: it may be incomplete when there are <see cref="Errors"/> too.
    /// </summary>
    public T? Value { get; }

    /// <summary>
    /// Everything that went wrong: empty when the operation succeeded completely.
    /// </summary>
    public ErrorCollection Errors { get; }

    /// <summary>
    /// Whether there is a <see cref="Value"/>, complete or not.
    /// </summary>
    [MemberNotNullWhen(true, nameof(Value))]
    public bool HasValue { get; }

    /// <summary>
    /// Whether the operation succeeded completely: there is a <see cref="Value"/>, and nothing went wrong.
    /// </summary>
    [MemberNotNullWhen(true, nameof(Value))]
    public bool IsSuccess => HasValue && Errors.IsEmpty;

    /// <summary>
    /// Opens the result, whose value may come with errors.
    /// </summary>
    /// <param name="value">The value, when there is one.</param>
    /// <param name="errors">Everything that went wrong, whether or not there is a value.</param>
    /// <returns>Whether there is a value, complete or not.</returns>
    public bool TryGetValue([NotNullWhen(true)] out T? value, out ErrorCollection errors)
    {
        value = Value;
        errors = Errors;
        return HasValue;
    }

    /// <summary>
    /// The value if nothing went wrong, or else the errors alone.
    /// </summary>
    public Result<T> ToResult() => IsSuccess ? new Result<T>(Value) : new Result<T>(Errors);

    /// <summary>
    /// Fails with one error, and no value.
    /// </summary>
    /// <param name="error">What was wrong.</param>
    public static implicit operator PartialResult<T>(Error error) => new([error]);

    /// <summary>
    /// Fails with several errors, and no value.
    /// </summary>
    /// <param name="errors">Everything that was wrong: at least one error.</param>
    public static implicit operator PartialResult<T>(List<Error> errors) => new([.. errors]);

    /// <summary>
    /// Fails with several errors, and no value.
    /// </summary>
    /// <param name="errors">Everything that was wrong: at least one error.</param>
    public static implicit operator PartialResult<T>(Error[] errors) => new([.. errors]);

    /// <summary>
    /// Fails with the errors gathered, and no value.
    /// </summary>
    /// <param name="errors">Everything that was wrong: at least one error.</param>
    public static implicit operator PartialResult<T>(ErrorCollector errors) => new(errors.ToErrors());

    /// <summary>
    /// Takes a result that is never partial as one that could have been.
    /// </summary>
    /// <param name="result">The result.</param>
    public static implicit operator PartialResult<T>(Result<T> result) =>
        result.TryGetValue(out var value, out var errors) ? new(value, errors) : new(errors);

    object? IUnionMembers.Value => !HasValue ? Errors : Errors.IsEmpty ? Value : new Partial<T>(Value, Errors);

    /// <summary>
    /// The cases of the union, for the compiler: it converts through <c>Create</c>, and matches on <c>Value</c>.
    /// </summary>
    /// <remarks>
    /// The compiler wants a <c>Value</c> of type <see cref="object"/>, so it is declared here to leave the result's own typed.
    /// </remarks>
    public interface IUnionMembers
    {
        /// <summary>
        /// The value, the <see cref="ErrorCollection"/> or the <see cref="Partial{T}"/>, whichever the result is.
        /// </summary>
        object? Value { get; }

        /// <summary>
        /// Succeeds completely.
        /// </summary>
        /// <param name="value">What the operation produced.</param>
        static PartialResult<T> Create(T value) => new(value, ErrorCollection.Empty);

        /// <summary>
        /// Fails with several errors, and no value.
        /// </summary>
        /// <param name="errors">Everything that was wrong: at least one error.</param>
        static PartialResult<T> Create(ErrorCollection errors) => new(errors);

        /// <summary>
        /// Succeeds in part.
        /// </summary>
        /// <param name="partial">What the operation produced, and what went wrong.</param>
        static PartialResult<T> Create(Partial<T> partial) => new(partial.Value, partial.Errors);
    }
}
