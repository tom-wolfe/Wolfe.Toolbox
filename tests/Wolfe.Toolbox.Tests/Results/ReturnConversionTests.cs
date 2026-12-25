namespace Wolfe.Toolbox.Tests.Results;

/// <summary>
/// What a method can return with no cast. Each of these is mostly a test that it compiles.
/// </summary>
public sealed class ReturnConversionTests
{
    [Fact]
    public void AValue()
    {
        static Result<string> Method() => "value";

        Method().Value.ShouldBe("value");
    }

    [Fact]
    public void AStructsDefaultValue()
    {
        static Result<int> Method() => 0;

        Method().IsSuccess.ShouldBeTrue();
    }

    [Fact]
    public void AnInterface()
    {
        IReadOnlyList<int> list = [1, 2];

        Result<IReadOnlyList<int>> Method() => list;
        PartialResult<IReadOnlyList<int>> Partial() => list;

        Method().Value.ShouldBeSameAs(list);
        Partial().Value.ShouldBeSameAs(list);
    }

    [Fact]
    public void AnError()
    {
        static Result<string> Method() => SampleErrors.Missing;
        static Result<IReadOnlyList<int>> Interface() => SampleErrors.Missing;
        static PartialResult<string> Partial() => SampleErrors.Missing;

        Method().Errors.ShouldBe([SampleErrors.Missing]);
        Interface().Errors.ShouldBe([SampleErrors.Missing]);
        Partial().Errors.ShouldBe([SampleErrors.Missing]);
    }

    [Fact]
    public void ADerivedError()
    {
        static Result<string> Method() => new NumberedError(42, "Refused.");
        static PartialResult<string> Partial() => new NumberedError(42, "Refused.");

        Method().Errors.OfType<NumberedError>().ShouldHaveSingleItem().Number.ShouldBe(42);
        Partial().Errors.OfType<NumberedError>().ShouldHaveSingleItem().Number.ShouldBe(42);
    }

    [Fact]
    public void SeveralErrors()
    {
        static Result<string> List() => new List<Error> { SampleErrors.Missing, SampleErrors.Busy };
        static Result<string> Array() => new[] { SampleErrors.Missing, SampleErrors.Busy };
        static Result<string> Collector() => new ErrorCollector { SampleErrors.Missing, SampleErrors.Busy };
        static PartialResult<string> PartialList() => new List<Error> { SampleErrors.Missing, SampleErrors.Busy };
        static PartialResult<string> PartialArray() => new[] { SampleErrors.Missing, SampleErrors.Busy };
        static PartialResult<string> PartialCollector() => new ErrorCollector { SampleErrors.Missing, SampleErrors.Busy };

        ErrorCollection both = [SampleErrors.Missing, SampleErrors.Busy];
        new[] { List().Errors, Array().Errors, Collector().Errors, PartialList().Errors, PartialArray().Errors, PartialCollector().Errors }
            .ShouldAllBe(errors => errors.Equals(both));
    }

    [Fact]
    public void AQueryOfErrors()
    {
        string[] problems = ["one", "two"];

        Result<string> Method() => problems.Select(Error.Failure).ToErrors();
        PartialResult<string> Partial() => problems.Select(Error.Failure).ToErrors();

        Method().Errors.ShouldBe([Error.Failure("one"), Error.Failure("two")]);
        Partial().Errors.ShouldBe([Error.Failure("one"), Error.Failure("two")]);
    }

    [Fact]
    public void AnotherResultsErrors()
    {
        static Result<int> Read() => SampleErrors.Missing;

        static Result<string> Method()
        {
            if (!Read().TryGetValue(out var value, out var errors))
            {
                return errors;
            }

            return value.ToString();
        }

        static PartialResult<string> Partial() => Read().Errors;

        Method().Errors.ShouldBe([SampleErrors.Missing]);
        Partial().Errors.ShouldBe([SampleErrors.Missing]);
    }

    [Fact]
    public async Task FromAnAsyncMethod()
    {
        static async Task<Result<string>> Method(bool fail)
        {
            await Task.Yield();
            if (fail)
            {
                return SampleErrors.Missing;
            }

            return "value";
        }

        (await Method(fail: true)).Errors.ShouldBe([SampleErrors.Missing]);
        (await Method(fail: false)).Value.ShouldBe("value");
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    public void FromAnExpressionOfSeveralTypes(int given)
    {
        ErrorCollection errors = [SampleErrors.Busy];

        Result<string> Ternary() => given == 0 ? "value" : errors;
        PartialResult<string> Partial() => given == 0 ? "value" : errors;

        Result<string> Switch() => given switch
        {
            0 => "value",
            1 => SampleErrors.Busy,
            _ => errors
        };

        Ternary().IsSuccess.ShouldBe(given == 0);
        Partial().IsSuccess.ShouldBe(given == 0);
        Switch().IsSuccess.ShouldBe(given == 0);
    }

    [Fact]
    public void AValueForAnOperationWithNone()
    {
        static Result<Success> Done() => Result.Success;
        static Result<Accepted> Accepted() => Result.Accepted;
        static Result<Created> Created() => Result.Created;
        static Result<Updated> Updated() => Result.Updated;
        static Result<Deleted> Deleted() => Result.Deleted;

        new[] { Done().IsSuccess, Accepted().IsSuccess, Created().IsSuccess, Updated().IsSuccess, Deleted().IsSuccess }.ShouldAllBe(success => success);
    }

    [Fact]
    public void AResultAsAPartialOne()
    {
        static Result<string> Read(bool fail) => fail ? SampleErrors.Missing : "value";
        static PartialResult<string> Method(bool fail) => Read(fail);

        Method(fail: false).Value.ShouldBe("value");
        Method(fail: true).HasValue.ShouldBeFalse();
    }

    [Fact]
    public void AValueWithErrors()
    {
        static PartialResult<string> Method() => new Partial<string>("half", [SampleErrors.Missing]);

        Method().Value.ShouldBe("half");
        Method().Errors.ShouldBe([SampleErrors.Missing]);
    }
}
