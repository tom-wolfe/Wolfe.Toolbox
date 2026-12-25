namespace Wolfe.Toolbox.Results;

/// <summary>
/// What sort of thing went wrong.
/// </summary>
public enum ErrorKind
{
    /// <summary>
    /// The operation failed for another reason.
    /// </summary>
    Failure = 0,

    /// <summary>
    /// The request is malformed or failed validation.
    /// </summary>
    Invalid,

    /// <summary>
    /// The caller has not proved who they are, or their proof is no longer accepted.
    /// </summary>
    Unauthenticated,

    /// <summary>
    /// The caller is authenticated, but does not have permission to perform this action.
    /// </summary>
    Forbidden,

    /// <summary>
    /// Some needed thing does not exist.
    /// </summary>
    NotFound,

    /// <summary>
    /// The current state of things does not allow the operation, though a later state might.
    /// </summary>
    Conflict,

    /// <summary>
    /// Something the operation depends on cannot be reached, or did not answer in time.
    /// </summary>
    Unavailable
}
