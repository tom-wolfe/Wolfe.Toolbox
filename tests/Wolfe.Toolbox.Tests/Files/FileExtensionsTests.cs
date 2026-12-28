using System.Runtime.Versioning;
using Wolfe.Toolbox.Files;

namespace Wolfe.Toolbox.Tests.Files;

public sealed class FileExtensionsTests : IDisposable
{
    private const UnixFileMode OwnerOnly = UnixFileMode.UserRead | UnixFileMode.UserWrite;
    private const UnixFileMode Shared = OwnerOnly | UnixFileMode.GroupRead | UnixFileMode.GroupWrite | UnixFileMode.OtherRead;

    private readonly DirectoryInfo _directory = Directory.CreateTempSubdirectory();

    private string Target => Path.Combine(_directory.FullName, "state.json");

    public void Dispose() => _directory.Delete(recursive: true);

    [Theory]
    [InlineData(true, true)]
    [InlineData(true, false)]
    [InlineData(false, true)]
    [InlineData(false, false)]
    public async Task WriteAtomic_ReplacesTheContents(bool text, bool async)
    {
        // Arrange
        await File.WriteAllTextAsync(Target, "something much longer than what replaces it", TestContext.Current.CancellationToken);

        // Act
        await Write(Target, text, async);

        // Assert
        (await File.ReadAllBytesAsync(Target, TestContext.Current.CancellationToken)).ShouldBe("né"u8.ToArray());
        Files().ShouldBe([Target]);
    }

    [Theory]
    [InlineData(true, true)]
    [InlineData(true, false)]
    [InlineData(false, true)]
    [InlineData(false, false)]
    public async Task WriteAtomic_CreatesTheFile(bool text, bool async)
    {
        await Write(Target, text, async);

        (await File.ReadAllTextAsync(Target, TestContext.Current.CancellationToken)).ShouldBe("né");
        Files().ShouldBe([Target]);
    }

    [Theory]
    [InlineData(true, true)]
    [InlineData(true, false)]
    [InlineData(false, true)]
    [InlineData(false, false)]
    [UnsupportedOSPlatform("windows")]
    public async Task WriteAtomic_OwnerOnly_RestrictsTheFile(bool text, bool async)
    {
        Assert.SkipWhen(OperatingSystem.IsWindows(), "Windows has no Unix file modes.");

        // Arrange
        await File.WriteAllTextAsync(Target, "old", TestContext.Current.CancellationToken);
        File.SetUnixFileMode(Target, Shared);

        // Act
        await Write(Target, text, async, ownerOnly: true);

        // Assert
        File.GetUnixFileMode(Target).ShouldBe(OwnerOnly);
    }

    [Theory]
    [InlineData(OwnerOnly, false)]
    [InlineData(OwnerOnly, true)]
    [InlineData(Shared, false)]
    [InlineData(Shared, true)]
    [UnsupportedOSPlatform("windows")]
    public async Task WriteAtomic_KeepsThePermissionsOfTheFileItReplaces(UnixFileMode mode, bool async)
    {
        Assert.SkipWhen(OperatingSystem.IsWindows(), "Windows has no Unix file modes.");

        // Arrange
        await File.WriteAllTextAsync(Target, "old", TestContext.Current.CancellationToken);
        File.SetUnixFileMode(Target, mode);

        // Act
        await Write(Target, text: true, async);

        // Assert
        File.GetUnixFileMode(Target).ShouldBe(mode);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task WriteAtomic_LeavesNothingBehindWhenItFails(bool async)
    {
        // Arrange: a file cannot take the place of a directory.
        Directory.CreateDirectory(Target);

        // Act
        var exception = await Record.ExceptionAsync(() => Write(Target, text: true, async));

        // Assert
        (exception is IOException or UnauthorizedAccessException).ShouldBeTrue();
        Files().ShouldBeEmpty();
    }

    [Fact]
    public async Task WriteAtomicAsync_LeavesTheOldFileWhenCancelled()
    {
        // Arrange
        await File.WriteAllTextAsync(Target, "old", TestContext.Current.CancellationToken);

        // Act
        await Should.ThrowAsync<OperationCanceledException>(File.WriteAtomicAsync(Target, "new", ct: new CancellationToken(canceled: true)));

        // Assert
        (await File.ReadAllTextAsync(Target, TestContext.Current.CancellationToken)).ShouldBe("old");
        Files().ShouldBe([Target]);
    }

    [Fact]
    public async Task WriteAtomic_NeverShowsAReaderPartOfAFile()
    {
        Assert.SkipWhen(OperatingSystem.IsWindows(), "Windows does not replace a file that is open.");

        // Arrange
        var ct = TestContext.Current.CancellationToken;
        const int length = 200_000;
        await File.WriteAllTextAsync(Target, new string('a', length), ct);

        // Act: several writers at once, each with a letter of its own.
        var writing = Task.WhenAll("bcde".Select(letter => Task.Run(() =>
        {
            for (var i = 0; i < 10; i++)
            {
                File.WriteAtomic(Target, new string(letter, length));
            }
        }, ct)));

        var seen = new List<string>();
        do
        {
            seen.Add(await File.ReadAllTextAsync(Target, ct));
        }
        while (!writing.IsCompleted);
        await writing;

        // Assert
        seen.ShouldAllBe(contents => contents.Length == length && contents.Distinct().Count() == 1);
        Files().ShouldBe([Target]);
    }

    private string[] Files() => Directory.GetFiles(_directory.FullName);

    private static async Task Write(string path, bool text, bool async, bool ownerOnly = false)
    {
        var ct = TestContext.Current.CancellationToken;
        switch (text, async)
        {
            case (true, true):
                await File.WriteAtomicAsync(path, "né", ownerOnly, ct);
                break;
            case (true, false):
                File.WriteAtomic(path, "né", ownerOnly);
                break;
            case (false, true):
                await File.WriteAtomicAsync(path, "né"u8.ToArray(), ownerOnly, ct);
                break;
            case (false, false):
                File.WriteAtomic(path, "né"u8, ownerOnly);
                break;
        }
    }
}
