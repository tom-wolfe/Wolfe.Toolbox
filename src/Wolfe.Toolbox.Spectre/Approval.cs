namespace Wolfe.Toolbox.Spectre;

/// <summary>
/// How the user answered a request for approval.
/// </summary>
public enum Approval
{
    /// <summary>
    /// There is nobody at a terminal to ask. It comes first, so that an answer nobody gave never approves.
    /// </summary>
    Unavailable,

    /// <summary>
    /// The user answered with anything but yes.
    /// </summary>
    Declined,

    /// <summary>
    /// The user answered yes.
    /// </summary>
    Approved
}
