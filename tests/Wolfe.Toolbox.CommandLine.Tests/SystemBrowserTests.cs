namespace Wolfe.Toolbox.CommandLine.Tests;

public sealed class SystemBrowserTests : IDisposable
{
    private static readonly Uri Address = new("https://example.com/sign-in?a=1&b=$(whoami)");
    private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(30);

    private readonly DirectoryInfo _directory = Directory.CreateTempSubdirectory();
    private readonly StringWriter _messages = new();

    public void Dispose() => _directory.Delete(recursive: true);

    [Fact]
    public async Task Open_GivesTheOpenerTheAddressAsItIs()
    {
        var opened = Path.Combine(_directory.FullName, "opened");

        await Open(Opener($"printf '%s' \"$1\" > '{opened}'"), Timeout);

        (await File.ReadAllTextAsync(opened, TestContext.Current.CancellationToken)).ShouldBe(Address.AbsoluteUri);
        _messages.ToString().ShouldBeEmpty();
    }

    [Fact]
    public async Task Open_AsksTheUserWhenTheOpenerFails()
    {
        await Open(Opener("exit 3"), Timeout);

        _messages.ToString().ShouldContain(Address.AbsoluteUri);
    }

    [Fact]
    public async Task Open_AsksTheUserWhenThereIsNoOpener()
    {
        await Open(Path.Combine(_directory.FullName, "missing"), Timeout);

        _messages.ToString().ShouldContain(Address.AbsoluteUri);
    }

    [Fact]
    public async Task Open_DoesNotWaitForAnOpenerThatKeepsRunning()
    {
        await Open(Opener("exec sleep 2"), TimeSpan.FromMilliseconds(100));

        _messages.ToString().ShouldBeEmpty();
    }

    [Theory]
    [InlineData("file:///etc/hosts")]
    [InlineData("mailto:someone@example.com")]
    [InlineData("/relative")]
    public async Task Open_RefusesAnythingButAWebAddress(string address) =>
        await Should.ThrowAsync<ArgumentException>(() =>
            SystemBrowser.Open(new Uri(address, address.StartsWith('/') ? UriKind.Relative : UriKind.Absolute), _messages, "false", Timeout, TestContext.Current.CancellationToken));

    private Task Open(string opener, TimeSpan timeout) =>
        SystemBrowser.Open(Address, _messages, opener, timeout, TestContext.Current.CancellationToken);

    private string Opener(string script)
    {
        if (OperatingSystem.IsWindows())
        {
            Assert.Skip("Uses a POSIX shell script.");
            return "";
        }

        var path = Path.Combine(_directory.FullName, "opener");
        File.WriteAllText(path, $"#!/bin/sh\n{script}\n");
        File.SetUnixFileMode(path, UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute);
        return path;
    }
}
