namespace Wolfe.Toolbox.Tests.Results;

public sealed class ErrorCollectorTests
{
    private readonly ErrorCollector _errors = [];

    [Fact]
    public void WithNoErrorsTheValueIsTheResult()
    {
        _errors.Add((Result<int>)1);

        _errors.IsEmpty.ShouldBeTrue();
        _errors.ToResult("value").Value.ShouldBe("value");
        _errors.ToPartialResult("value").IsSuccess.ShouldBeTrue();
    }

    [Fact]
    public void WithErrorsAStrictResultHasNoValueAndAPartialOneDoes()
    {
        _errors.Add(SampleErrors.Missing);

        _errors.ToResult("value").IsError.ShouldBeTrue();
        _errors.ToPartialResult("value").Value.ShouldBe("value");
        _errors.ToPartialResult("value").Errors.ShouldBe([SampleErrors.Missing]);
    }

    [Fact]
    public void ItGathersFromEverythingThatHasErrors()
    {
        Result<int> result = SampleErrors.Missing;
        PartialResult<int> partial = SampleErrors.Busy;

        _errors.Add(result);
        _errors.Add(partial);
        _errors.Add([SampleErrors.Missing, SampleErrors.Busy]);

        _errors.ShouldBe([SampleErrors.Missing, SampleErrors.Busy, SampleErrors.Missing, SampleErrors.Busy]);
    }

    [Fact]
    public void TakingAValueKeepsTheErrors()
    {
        PartialResult<string> partial = new Partial<string>("half", [SampleErrors.Missing]);
        Result<string> failed = SampleErrors.Busy;

        _errors.TryTake(partial, out var value).ShouldBeTrue();
        value.ShouldBe("half");
        _errors.TryTake(failed, out _).ShouldBeFalse();
        _errors.ShouldBe([SampleErrors.Missing, SampleErrors.Busy]);
    }

    [Fact]
    public void WhatWasTakenFromItDoesNotChange()
    {
        _errors.Add(SampleErrors.Missing);
        var before = _errors.ToErrors();

        _errors.Add(SampleErrors.Busy);

        before.ShouldBe([SampleErrors.Missing]);
    }
}
