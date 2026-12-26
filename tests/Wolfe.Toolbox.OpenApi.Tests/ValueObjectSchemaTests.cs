using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Wolfe.Toolbox.OpenApi.Tests.Samples;

namespace Wolfe.Toolbox.OpenApi.Tests;

/// <summary>
/// Value objects in the document ASP.NET Core generates for an API that has them.
/// </summary>
public sealed class ValueObjectSchemaTests
{
    private const string Text = """{"type":"string"}""";
    private const string Number = """{"type":"integer","format":"int32"}""";
    private const string Uuid = """{"type":"string","format":"uuid"}""";

    private static string ListOf(string items) => $$"""{"type":"array","items":{{items}}}""";

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private sealed record Order(OrderName Name, Quantity Quantity, OrderId Id, Reference Reference, string Note, List<string> Tags);

    private sealed record NullableFirst(Quantity? Before, Quantity After);

    private sealed record NullableLast(Quantity Before, Quantity? After);

    private sealed record Collections(List<Quantity> List, OrderName[] Array, Dictionary<string, OrderId> Dictionary, List<List<Quantity>> Nested);

    private sealed record Query(Quantity Quantity, OrderId? Id);

    // The document of an API with the routes.
    private static async Task<JsonNode> Document(Action<IEndpointRouteBuilder> map)
    {
        var builder = WebApplication.CreateSlimBuilder();
        builder.WebHost.UseTestServer();
        builder.Logging.ClearProviders();
        builder.Services.ConfigureHttpJsonOptions(json => json.SerializerOptions.NumberHandling = JsonNumberHandling.Strict);
        builder.Services.AddOpenApi(options => options.AddValueObjectSchemas());
        await using var app = builder.Build();
        app.MapOpenApi();
        map(app);
        await app.StartAsync(Ct);
        return JsonNode.Parse(await app.GetTestClient().GetStringAsync("/openapi/v1.json", Ct)).ShouldNotBeNull();
    }

    // A schema as it reads with each reference replaced by what it refers to.
    private static string Resolved(JsonNode document, JsonNode? schema) => Resolve(document, schema)?.ToJsonString() ?? "none";

    private static JsonNode? Resolve(JsonNode document, JsonNode? node) => node switch
    {
        JsonObject reference when reference["$ref"] is { } to => Resolve(document, document["components"]!["schemas"]![to.GetValue<string>().Split('/')[^1]]),
        JsonObject json => new JsonObject(json.Select(property => KeyValuePair.Create(property.Key, Resolve(document, property.Value)))),
        JsonArray json => new JsonArray([.. json.Select(item => Resolve(document, item))]),
        _ => node?.DeepClone()
    };

    // The properties of the body a handler takes, each by its name.
    private static async Task<Func<string, string>> Body(Delegate handler)
    {
        var document = await Document(routes => routes.MapPost("/", handler));
        var body = Resolve(document, document["paths"]!["/"]!["post"]!["requestBody"]!["content"]!["application/json"]!["schema"])!;
        return property => body["properties"]![property]?.ToJsonString() ?? "none";
    }

    private static async Task<string[]> Parameters(Delegate handler, string route = "/")
    {
        var document = await Document(routes => routes.MapGet(route, handler));
        return [.. document["paths"]![route]!["get"]!["parameters"]!.AsArray().Select(parameter => Resolved(document, parameter!["schema"]))];
    }

    [Fact]
    public async Task InABodyEachIsTheTypeItWraps()
    {
        var order = await Body((Order body) => Results.Ok());

        order("name").ShouldBe(Text);
        order("quantity").ShouldBe(Number);
        order("id").ShouldBe(Uuid);
        order("reference").ShouldBe(Text);
    }

    [Fact]
    public async Task ANullableOneIsNullOrTheTypeItWrapsAndMakesNoOtherNullable()
    {
        const string nullable = $$"""{"oneOf":[{"type":"null"},{{Number}}]}""";
        var first = await Body((NullableFirst body) => Results.Ok());
        var last = await Body((NullableLast body) => Results.Ok());

        first("before").ShouldBe(nullable);
        first("after").ShouldBe(Number);
        last("before").ShouldBe(Number);
        last("after").ShouldBe(nullable);
    }

    [Fact]
    public async Task InAListOrADictionaryEachIsTheTypeItWraps()
    {
        var collections = await Body((Collections body) => Results.Ok());

        collections("list").ShouldBe(ListOf(Number));
        collections("array").ShouldBe(ListOf(Text));
        collections("dictionary").ShouldBe("{\"type\":\"object\",\"additionalProperties\":" + Uuid + "}");
        collections("nested").ShouldBe(ListOf(ListOf(Number)));
    }

    [Fact]
    public async Task InARouteOrAQueryEachIsTheTypeItWraps()
    {
        (await Parameters((OrderName name, Quantity quantity, OrderId id) => Results.Ok(), "/{name}/{quantity}/{id}")).ShouldBe([Text, Number, Uuid]);
        (await Parameters((OrderName? name, Quantity? quantity) => Results.Ok())).ShouldBe([Text, Number]);
        (await Parameters(([AsParameters] Query query) => Results.Ok())).ShouldBe([Number, Uuid]);
        (await Parameters((Quantity[] quantities) => Results.Ok())).ShouldBe([ListOf(Number)]);
    }

    [Fact]
    public async Task WhatIsNotOneIsLeftAsItWas()
    {
        var order = await Body((Order body) => Results.Ok());

        order("note").ShouldBe(Text);
        order("tags").ShouldBe(ListOf(Text));
        (await Parameters((string text, OrderName name, int number) => Results.Ok())).ShouldBe([Text, Text, Number]);
    }

    [Fact]
    public async Task EachKeepsItsNameInTheDocument()
    {
        var document = await Document(routes => routes.MapPost("/", (Collections body) => Results.Ok()));

        document["components"]!["schemas"]!.AsObject().Select(schema => schema.Key).ShouldBe([nameof(Collections), nameof(OrderId), nameof(OrderName), nameof(Quantity)], ignoreOrder: true);
    }
}
