using System.Runtime.CompilerServices;

namespace Wolfe.Toolbox.Results;

/// <summary>
/// What a result can hold as its value.
/// </summary>
internal static class ResultValue
{
    /// <summary>
    /// Refuses a value that is missing, or that is errors. The compiler converts errors to a value when a result's type
    /// is <see cref="object"/>, as in <c>return found ? value : error;</c>, and the failure would be taken for a success.
    /// </summary>
    /// <param name="value">The value to hold.</param>
    /// <param name="name">What the caller calls it.</param>
    public static T Require<T>(T value, [CallerArgumentExpression(nameof(value))] string? name = null) where T : notnull => value switch
    {
        null => throw new ArgumentNullException(name),
        Error or IEnumerable<Error> => throw new ArgumentException("Errors are not a result's value. Return them where the compiler can see that they are errors.", name),
        _ => value
    };
}
