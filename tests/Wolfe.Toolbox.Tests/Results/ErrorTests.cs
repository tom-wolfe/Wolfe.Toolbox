namespace Wolfe.Toolbox.Tests.Results;

public sealed class ErrorTests
{
    [Fact]
    public void ErrorsOfOneKindAndMessageAreEqual()
    {
        (Error.NotFound("It does not exist.") == SampleErrors.Missing).ShouldBeTrue();
        (SampleErrors.Busy == SampleErrors.Missing).ShouldBeFalse();
    }

    [Fact]
    public void ErrorsOfAnotherKindDiffer() =>
        (Error.Invalid("It does not exist.") == SampleErrors.Missing).ShouldBeFalse();

    [Fact]
    public void ADerivedErrorIsComparedWithWhatItAdds()
    {
        Error numbered = new NumberedError(1, "Refused.");

        (numbered == new NumberedError(1, "Refused.")).ShouldBeTrue();
        (numbered == new NumberedError(2, "Refused.")).ShouldBeFalse();
        (numbered == Error.Failure("Refused.")).ShouldBeFalse();
    }

    [Fact]
    public void EachKindHasAFactory()
    {
        Error[] errors =
        [
            Error.Failure(""), Error.Invalid(""), Error.Unauthenticated(""), Error.Forbidden(""),
            Error.NotFound(""), Error.Conflict(""), Error.Unavailable("")
        ];

        errors.Select(error => error.Kind).ShouldBe(Enum.GetValues<ErrorKind>());
    }
}
