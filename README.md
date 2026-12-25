# Wolfe.Toolbox

Small building blocks shared between projects.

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

## Building

```sh
dotnet tool restore
dotnet ritten build
```
