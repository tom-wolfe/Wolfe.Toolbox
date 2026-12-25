namespace Wolfe.Toolbox.Tests.Results;

internal sealed record NumberedError(int Number, string Message) : Error(ErrorKind.Failure, Message);
