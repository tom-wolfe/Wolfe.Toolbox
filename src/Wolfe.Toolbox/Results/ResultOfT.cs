using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace Wolfe.Toolbox.Results;

/// <summary>
/// Either the value an operation produced, or the errors that stopped it.
/// </summary>
/// <remarks>
/// <para>
/// A method returns one by returning a <typeparamref name="T"/>, an <see cref="Error"/>, or several errors: each
/// converts implicitly. The compiler treats it as a union, so a <c>switch</c> over <typeparamref name="T"/> and
/// <see cref="ErrorCollection"/> is exhaustive.
/// </para>
/// <para>For an operation that can produce a value despite errors, use <see cref="PartialResult{T}"/>.</para>
/// </remarks>
/// <typeparam name="T">The type of the value.</typeparam>
[Union]
public sealed class Result<T> : Result<T>.IUnionMembers where T : notnull
{
    internal Result(T value)
    {
        if (value is null)
        {
            throw new ArgumentNullException(nameof(value));
        }

        Value = value;
        Errors = ErrorCollection.Empty;
    }

    internal Result(ErrorCollection errors)
    {
        ArgumentNullException.ThrowIfNull(errors);
        if (errors.IsEmpty)
        {
            throw new ArgumentException("A failed result has at least one error.", nameof(errors));
        }

        Errors = errors;
    }

    /// <summary>
    /// The value, when the operation succeeded.
    /// </summary>
    public T? Value { get; }

    /// <summary>
    /// Everything that went wrong: empty when the operation succeeded.
    /// </summary>
    public ErrorCollection Errors { get; }

    /// <summary>
    /// Whether the operation succeeded, and there is a <see cref="Value"/>.
    /// </summary>
    [MemberNotNullWhen(true, nameof(Value))]
    public bool IsSuccess => Errors.IsEmpty;

    /// <summary>
    /// Whether the operation failed, and there are <see cref="Errors"/>.
    /// </summary>
    [MemberNotNullWhen(false, nameof(Value))]
    public bool IsError => !IsSuccess;

    /// <summary>
    /// Opens the result as the two outcomes it can be.
    /// </summary>
    /// <param name="value">The value, when the operation succeeded.</param>
    /// <param name="errors">Everything that went wrong: empty when the operation succeeded.</param>
    /// <returns>Whether the operation succeeded.</returns>
    public bool TryGetValue([NotNullWhen(true)] out T? value, out ErrorCollection errors)
    {
        value = Value;
        errors = Errors;
        return IsSuccess;
    }

    /// <summary>
    /// Fails with one error.
    /// </summary>
    /// <param name="error">What was wrong.</param>
    public static implicit operator Result<T>(Error error) => new([error]);

    /// <summary>
    /// Fails with several errors.
    /// </summary>
    /// <param name="errors">Everything that was wrong: at least one error.</param>
    public static implicit operator Result<T>(List<Error> errors) => new([.. errors]);

    /// <summary>
    /// Fails with several errors.
    /// </summary>
    /// <param name="errors">Everything that was wrong: at least one error.</param>
    public static implicit operator Result<T>(Error[] errors) => new([.. errors]);

    /// <summary>
    /// Fails with the errors gathered.
    /// </summary>
    /// <param name="errors">Everything that was wrong: at least one error.</param>
    public static implicit operator Result<T>(ErrorCollector errors) => new(errors.ToErrors());

    object? IUnionMembers.Value => IsSuccess ? Value : Errors;

    /// <summary>
    /// The cases of the union, for the compiler: it converts through <c>Create</c>, and matches on <c>Value</c>.
    /// </summary>
    /// <remarks>
    /// The compiler wants a <c>Value</c> of type <see cref="object"/>, so it is declared here to leave the result's own typed.
    /// </remarks>
    public interface IUnionMembers
    {
        /// <summary>
        /// The value or the <see cref="ErrorCollection"/>, whichever the result is.
        /// </summary>
        object? Value { get; }

        /// <summary>
        /// Succeeds with a value.
        /// </summary>
        /// <param name="value">What the operation produced.</param>
        static Result<T> Create(T value) => new(value);

        /// <summary>
        /// Fails with several errors.
        /// </summary>
        /// <param name="errors">Everything that was wrong: at least one error.</param>
        static Result<T> Create(ErrorCollection errors) => new(errors);
    }
}
