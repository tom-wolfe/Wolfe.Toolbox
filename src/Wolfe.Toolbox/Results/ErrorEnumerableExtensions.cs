namespace Wolfe.Toolbox.Results;

/// <summary>
/// Makes a result's errors of any sequence of them.
/// </summary>
public static class ErrorEnumerableExtensions
{
    /// <param name="errors">The errors to hold.</param>
    extension(IEnumerable<Error> errors)
    {
        /// <summary>
        /// The errors as a collection that a method can return as a failed result, which it cannot a query.
        /// </summary>
        public ErrorCollection ToErrors() => errors as ErrorCollection ?? [.. errors];
    }
}
