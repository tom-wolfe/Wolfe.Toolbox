using Spectre.Console.Testing;

namespace Wolfe.Toolbox.Spectre.Tests;

public sealed class AnsiConsoleExtensionsTests
{
    private readonly TestConsole _sut = new();

    [Theory]
    [InlineData("yes", Approval.Approved)]
    [InlineData(" YES ", Approval.Approved)]
    [InlineData("y", Approval.Declined)]
    [InlineData("no", Approval.Declined)]
    [InlineData("", Approval.Declined)]
    public async Task RequestApproval_TakesOnlyAWholeYes(string answer, Approval expected)
    {
        _sut.Interactive().Input.PushTextWithEnter(answer);

        (await _sut.RequestApproval("Delete it?", TestContext.Current.CancellationToken)).ShouldBe(expected);
    }

    [Fact]
    public async Task RequestApproval_AsksNothingWhenNobodyIsThere()
    {
        (await _sut.RequestApproval("Delete it?", TestContext.Current.CancellationToken)).ShouldBe(Approval.Unavailable);

        _sut.Output.ShouldBeEmpty();
    }

    [Fact]
    public async Task RequestApproval_ShowsTheQuestionAsPlainText()
    {
        _sut.Interactive().Input.PushTextWithEnter("no");

        await _sut.RequestApproval("Delete [prod]?", TestContext.Current.CancellationToken);

        _sut.Output.ShouldContain("Delete [prod]?");
    }
}
