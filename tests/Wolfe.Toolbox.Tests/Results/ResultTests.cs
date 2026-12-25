namespace Wolfe.Toolbox.Tests.Results;

public sealed class ResultTests
{
    [Fact]
    public void ASuccessHasAValueAndNoErrors()
    {
        Result<string> result = "value";

        result.IsSuccess.ShouldBeTrue();
        result.IsError.ShouldBeFalse();
        result.Errors.ShouldBeEmpty();
        result.TryGetValue(out var value, out var errors).ShouldBeTrue();
        value.ShouldBe("value");
        errors.ShouldBeEmpty();
    }

    [Fact]
    public void AFailureHasErrorsAndNoValue()
    {
        Result<string> result = SampleErrors.Missing;

        result.IsSuccess.ShouldBeFalse();
        result.IsError.ShouldBeTrue();
        result.Value.ShouldBeNull();
        result.TryGetValue(out _, out var errors).ShouldBeFalse();
        errors.ShouldBe([SampleErrors.Missing]);
    }

    [Fact]
    public void AFailureOfAStructIsNotItsDefaultValue()
    {
        Result<int> result = SampleErrors.Missing;

        result.IsSuccess.ShouldBeFalse();
        result.TryGetValue(out _, out _).ShouldBeFalse();
    }

    [Fact]
    public void AFailureNeedsAnError()
    {
        Should.Throw<ArgumentException>(() => { Result<string> _ = ErrorCollection.Empty; });
        Should.Throw<ArgumentException>(() => { Result<string> _ = new List<Error>(); });
    }

    [Fact]
    public void ASwitchCoversBothCases()
    {
        static string Describe(Result<int> result) => result switch
        {
            int value => $"value {value}",
            ErrorCollection errors => $"{errors.Count} errors"
        };

        Describe(0).ShouldBe("value 0");
        Describe(SampleErrors.Missing).ShouldBe("1 errors");
    }

    [Fact]
    public void ItsPropertiesCanBeMatched()
    {
        Result<string> result = SampleErrors.Busy;

        var kind = result is { Errors: [var first, ..] } ? first.Kind : ErrorKind.Failure;

        kind.ShouldBe(ErrorKind.Conflict);
    }

    [Fact]
    public void ErrorsAreNeverTheValue()
    {
        // Each is an object to the compiler, so it converts to the result as its value.
        object value = "value";
        Result<object> One(bool found) => found ? value : SampleErrors.Missing;
        Result<object> Several(bool found) => found ? value : new List<Error> { SampleErrors.Missing };

        One(true).Value.ShouldBe("value");
        Several(true).Value.ShouldBe("value");
        Should.Throw<ArgumentException>(() => One(false));
        Should.Throw<ArgumentException>(() => Several(false));
    }
}
