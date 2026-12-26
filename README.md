# Wolfe.Toolbox

Small building blocks shared between projects.

| Package | What it has |
|---|---|
| `Wolfe.Toolbox` | [Results and errors](#result-pattern), with no dependencies |
| `Wolfe.Toolbox.OpenApi` | [Value objects in OpenAPI documents](#value-objects-in-openapi-documents), for ASP.NET Core |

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

## Value Objects in OpenAPI Documents

ASP.NET Core cannot tell what a [Vogen](https://github.com/SteveDunn/Vogen) value object is written as. In a body its schema is empty, in a list or a dictionary it is missing, and in a route or a query it is always a string. `Wolfe.Toolbox.OpenApi` describes each as the type it wraps:

```csharp
builder.Services.AddOpenApi(options => options.AddValueObjectSchemas());
```

An `OrderId` that wraps a `Guid` is then a `string` with the format `uuid` everywhere. It covers every value object in the API, whichever assembly declares it, so there is nothing to register.

## Building

```sh
dotnet tool restore
dotnet ritten build
```
