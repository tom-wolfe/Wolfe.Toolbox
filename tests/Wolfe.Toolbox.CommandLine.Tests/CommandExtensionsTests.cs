using System.CommandLine;
using Wolfe.Toolbox.Results;

namespace Wolfe.Toolbox.CommandLine.Tests;

public sealed class CommandExtensionsTests
{
    private static readonly Error First = Error.Failure("The first thing went wrong.");
    private static readonly Error Second = Error.Failure("The second thing went wrong.");

    private readonly StringWriter _error = new();
    private readonly StringWriter _output = new();
    private readonly RootCommand _sut = new("Test host.");

    [Fact]
    public async Task SetResultAction_ExitsWithTheCodeReturned()
    {
        _sut.SetResultAction(async (_, _) =>
        {
            await Task.Yield();
            return 3;
        });

        (await Invoke()).ShouldBe(3);
        _error.ToString().ShouldBeEmpty();
    }

    [Fact]
    public async Task SetResultAction_ExitsWithZeroOnSuccess()
    {
        _sut.SetResultAction((_, _) => Task.FromResult<Result<Success>>(Result.Success));

        (await Invoke()).ShouldBe(0);
    }

    [Fact]
    public async Task SetResultAction_WritesEachErrorToStandardErrorAndExitsWithOne()
    {
        _sut.SetResultAction((_, _) => Task.FromResult<Result<Success>>(new[] { First, Second }));

        (await Invoke()).ShouldBe(1);
        _error.ToString().ShouldBe($"{First.Message}{Environment.NewLine}{Second.Message}{Environment.NewLine}");
        _output.ToString().ShouldBeEmpty();
    }

    [Fact]
    public async Task SetResultAction_TakesASynchronousExitCode()
    {
        _sut.SetResultAction(_ => 3);

        (await Invoke()).ShouldBe(3);
    }

    [Fact]
    public async Task SetResultAction_TakesASynchronousSuccess()
    {
        _sut.SetResultAction(_ => Result.Success);

        (await Invoke()).ShouldBe(0);
    }

    private Task<int> Invoke() => _sut.Parse([]).InvokeAsync(
        new InvocationConfiguration { Error = _error, Output = _output },
        TestContext.Current.CancellationToken);
}
