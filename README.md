# Wolfe.Toolbox

Small building blocks shared between projects.

| Package | What it has |
|---|---|
| `Wolfe.Toolbox` | [Results and errors](#result-pattern) and [atomic file writes](#atomic-file-writes), with no dependencies |
| `Wolfe.Toolbox.CommandLine` | [Command-line helpers](#command-line-helpers) and [shell tab completion](#shell-tab-completion), for System.CommandLine |
| `Wolfe.Toolbox.OpenApi` | [Value objects in OpenAPI documents](#value-objects-in-openapi-documents), for ASP.NET Core |
| `Wolfe.Toolbox.Spectre` | [Consoles and approval prompts](#spectre-consoles), for Spectre.Console |

## Result Pattern

`Result<T>` represents a value `T`, or a collection of errors, while `PartialResult<T>` can also be both at the same time.

Declare each error once, and compare with `==`:

```csharp
public static class RunErrors
{
    public static Error NoSuchRun { get; } = Error.NotFound("The run does not exist.");
    public static Error StillOpen { get; } = Error.Conflict("The run is still open.");
}
```

Return a value, an error, or several errors; they convert by themselves:

```csharp
public Result<Run> FindClosed(RunId id)
{
    if (!store.Read(id).TryGetValue(out var run, out var errors))
    {
        return errors;
    }

    return run.IsOpen ? RunErrors.StillOpen : run;
}
```

Both are unions, so the compiler checks that a `switch` covers every case:

```csharp
return result switch
{
    Run run => run.Name,
    ErrorCollection errors => errors.FirstError.Message
};

return partial switch
{
    Catalog catalog => Use(catalog),
    Partial<Catalog>(var catalog, var errors) => UseWhatCouldBeRead(catalog, errors),
    ErrorCollection errors => GiveUp(errors)
};
```

Gather errors with an `ErrorCollector`. An operation with no value of its own returns `Result.Success`, `Accepted`, `Created`, `Updated` or `Deleted`:

```csharp
public async Task<Result<Accepted>> EnqueueAll()
{
    var errors = new ErrorCollector();
    foreach (var backup in backups)
    {
        errors.Add(await jobs.Enqueue(backup));
    }

    return errors.ToResult(Result.Accepted);
}
```

A query of errors becomes a result with `ToErrors()`, as in `return problems.Select(Describe).ToErrors();`.

### Kinds of error

`ErrorKind` is a fixed set, so code that knows nothing else about an error can still act on it. The library maps kinds to nothing itself; these are the meanings to map from:

| Kind | HTTP status | Worth trying again |
|---|---|---|
| `Failure` | 500 | yes |
| `Invalid` | 400 | no |
| `Unauthenticated` | 401 | yes, with a new token |
| `Forbidden` | 403 | no |
| `NotFound` | 404 | no |
| `Conflict` | 409 | yes |
| `Unavailable` | 503 | yes |

To carry more, such as a number or a source, derive from `Error` and read it back with `errors.OfType<NumberedError>()`. Any error at all makes a result unsuccessful, so a derived type cannot stand for a warning.

## Atomic File Writes

Replace a file's contents so that a reader sees the old or the new, never half of them:

```csharp
using Wolfe.Toolbox.Files;

File.WriteAtomic(path, json);
await File.WriteAtomicAsync(path, bytes, ct: ct);
```

If the write fails, the old file is left as it was. The new one keeps its permissions. For a secret, pass `ownerOnly: true`, and on macOS and Linux nobody else can read it, even while it is being written.

The directory must exist already. A symbolic link is replaced, not followed.

## Command-Line Helpers

A command can return a [result](#result-pattern). Its errors go to standard error, one to a line, and it exits with 1:

```csharp
command.SetResultAction(async (parseResult, ct) => await runs.Delete(parseResult.GetRequiredValue(id), ct));
```

Return a `Result<Success>` to exit with 0, or a `Result<int>` to choose the exit code. Don't return a result from `SetAction`: it compiles, but ignores the errors. Exceptions are left to the app.

Run another tool on the app's own terminal, as if it had been typed there:

```csharp
var exitCode = await new ProcessStartInfo("git", ["rebase", "-i", "main"]).RunAttached(ct);
```

Ctrl+C waits for the tool to stop, for up to System.CommandLine's `ProcessTerminationTimeout`. That is two seconds unless you raise it.

Open a web address in the user's browser, or ask them to open it themselves if that fails:

```csharp
await SystemBrowser.Open(address, Console.Error, ct);
```

Offer an enum's values in lower case in help and completions:

```csharp
var format = new Option<OutputFormat>("--format").UseLowerCaseValues();
```

## Shell Tab Completion

[System.CommandLine](https://github.com/dotnet/command-line-api) can suggest completions, but the shell has to be told to ask for them. `Wolfe.Toolbox.CommandLine` does that for bash, zsh, fish and PowerShell:

```csharp
using System.CommandLine;
using Wolfe.Toolbox.CommandLine;
using Wolfe.Toolbox.CommandLine.Completions;

var root = new RootCommand().AddCompletions("my-app");
await CompletionAutoInstall.Run("my-app", args);
return await root.Parse(args).InvokeAsync();
```

`AddCompletions` adds the directive the scripts call back into, and a `completion` command:

| Command | What it does |
|---|---|
| `my-app completion <shell>` | Writes the script to standard output |
| `my-app completion install <shell>` | Installs it |
| `my-app completion uninstall <shell>` | Removes it from everywhere it may have been installed |

The script goes in a directory the shell already loads completions from, if there is one:

- **fish**: `~/.config/fish/completions/`, always.
- **bash**: the user's bash-completion directory, when the bash-completion package is present.
- **zsh**: a writable `$fpath` directory, preferring Homebrew's `site-functions`.

Otherwise, and always for PowerShell, it goes in a marked block in the shell's startup file.

`CompletionAutoInstall.Run` is optional. It installs completion for the user's current shell the first time the app runs, and asks first if that means editing a startup file. It asks once per shell, never on CI or without a terminal, and never throws.

The scripts ask the installed app for its candidates each time, so they never go stale.

## Value Objects in OpenAPI Documents

ASP.NET Core cannot tell what a [Vogen](https://github.com/SteveDunn/Vogen) value object is written as. In a body its schema is empty, in a list or a dictionary it is missing, and in a route or a query it is always a string. `Wolfe.Toolbox.OpenApi` describes each as the type it wraps:

```csharp
builder.Services.AddOpenApi(options => options.AddValueObjectSchemas());
```

An `OrderId` that wraps a `Guid` is then a `string` with the format `uuid` everywhere. It covers every value object in the API, whichever assembly declares it, so there is nothing to register.

## Spectre Consoles

[Spectre.Console](https://github.com/spectreconsole/spectre.console) wraps output at 80 columns when it goes to a pipe, a file or a CI log. `Wolfe.Toolbox.Spectre` creates consoles that don't:

```csharp
AnsiConsole.Console = ConsoleFactory.Create(Console.Out);
var errors = ConsoleFactory.Create(Console.Error);
```

- A `Rule` keeps to 80 columns when redirected. Anything else told to expand fills a very wide line, so give it a width.
- `COLUMNS` sets the width.
- `NO_COLOR` turns off all styling, bold included. Pass `color: false` to do the same for a `--no-color` option.

Ask before doing something that can't be undone. Only a whole `yes` approves:

```csharp
switch (await console.RequestApproval("Delete the database?", ct))
{
    case Approval.Approved: break;
    case Approval.Declined: return Declined();
    case Approval.Unavailable: return NobodyToAsk("--yes");
}
```

`Unavailable` means nobody is at a terminal, so nothing was asked.

## Building

```sh
dotnet tool restore
dotnet ritten build
```
