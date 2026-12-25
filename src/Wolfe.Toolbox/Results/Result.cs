namespace Wolfe.Toolbox.Results;

/// <summary>
/// The unit values, for operations without a return value to return as a <see cref="Result{T}"/>.
/// </summary>
public static class Result
{
    /// <summary>
    /// The operation was successful.
    /// </summary>
    public static Success Success => default;

    /// <summary>
    /// The request was acknowledged, but not actioned yet.
    /// </summary>
    public static Accepted Accepted => default;

    /// <summary>
    /// Something was created.
    /// </summary>
    public static Created Created => default;

    /// <summary>
    /// Something was updated.
    /// </summary>
    public static Updated Updated => default;

    /// <summary>
    /// Something was deleted.
    /// </summary>
    public static Deleted Deleted => default;
}
