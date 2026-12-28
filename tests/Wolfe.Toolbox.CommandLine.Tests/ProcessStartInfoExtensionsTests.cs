using System.Diagnostics;

namespace Wolfe.Toolbox.CommandLine.Tests;

public sealed class ProcessStartInfoExtensionsTests : IDisposable
{
    private readonly DirectoryInfo _directory = Directory.CreateTempSubdirectory();

    public void Dispose() => _directory.Delete(recursive: true);

    [Fact]
    public async Task RunAttached_ReturnsTheExitCode()
    {
        Assert.SkipWhen(OperatingSystem.IsWindows(), "Uses a POSIX shell.");

        (await Shell("exit 42").RunAttached(TestContext.Current.CancellationToken)).ShouldBe(42);
    }

    [Fact]
    public async Task RunAttached_WaitsForTheProcessWhenCancelled()
    {
        Assert.SkipWhen(OperatingSystem.IsWindows(), "Uses a POSIX shell.");

        // Arrange
        var started = Path.Combine(_directory.FullName, "started");
        var finished = Path.Combine(_directory.FullName, "finished");
        using var cancellation = CancellationTokenSource.CreateLinkedTokenSource(TestContext.Current.CancellationToken);

        // Act
        var run = Shell($"touch '{started}'; sleep 0.5; touch '{finished}'").RunAttached(cancellation.Token);
        while (!File.Exists(started))
        {
            await Task.Delay(10, TestContext.Current.CancellationToken);
        }

        await cancellation.CancelAsync();

        // Assert
        await Should.ThrowAsync<OperationCanceledException>(run);
        File.Exists(finished).ShouldBeTrue();
    }

    private static ProcessStartInfo Shell(string script) => new("/bin/sh", ["-c", script]);
}
