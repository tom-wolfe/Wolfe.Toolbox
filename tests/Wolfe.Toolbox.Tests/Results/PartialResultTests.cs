namespace Wolfe.Toolbox.Tests.Results;

public sealed class PartialResultTests
{
    private static readonly PartialResult<int> Whole = 0;
    private static readonly PartialResult<int> Partial = new Partial<int>(0, [SampleErrors.Missing]);
    private static readonly PartialResult<int> Failed = SampleErrors.Missing;

    [Fact]
    public void OnlyAWholeValueIsASuccess()
    {
        Whole.IsSuccess.ShouldBeTrue();
        Partial.IsSuccess.ShouldBeFalse();
        Failed.IsSuccess.ShouldBeFalse();
    }

    [Fact]
    public void APartialValueIsStillAValue()
    {
        Whole.TryGetValue(out _, out var none).ShouldBeTrue();
        none.ShouldBeEmpty();
        Partial.TryGetValue(out _, out var some).ShouldBeTrue();
        some.ShouldBe([SampleErrors.Missing]);
        Failed.TryGetValue(out _, out _).ShouldBeFalse();
    }

    [Fact]
    public void ASwitchCoversTheThreeCases()
    {
        static string Describe(PartialResult<int> result) => result switch
        {
            int => "whole",
            Partial<int>(_, var errors) => $"partial, {errors.Count} errors",
            ErrorCollection => "failed"
        };

        Describe(Whole).ShouldBe("whole");
        Describe(Partial).ShouldBe("partial, 1 errors");
        Describe(Failed).ShouldBe("failed");
    }

    [Fact]
    public void AStrictResultFailsForAnyError()
    {
        Whole.ToResult().IsSuccess.ShouldBeTrue();
        Partial.ToResult().Errors.ShouldBe([SampleErrors.Missing]);
        Failed.ToResult().Errors.ShouldBe([SampleErrors.Missing]);
    }

    [Fact]
    public void AFailureNeedsAnError() =>
        Should.Throw<ArgumentException>(() => { PartialResult<string> _ = ErrorCollection.Empty; });
}
