namespace Wolfe.Toolbox.Tests.Results;

internal static class SampleErrors
{
    public static Error Missing { get; } = Error.NotFound("It does not exist.");

    public static Error Busy { get; } = Error.Conflict("Something else is using it.");
}
