using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace Wolfe.Toolbox.OpenApi;

/// <summary>
/// Describes a Vogen value object as the type it wraps. ASP.NET Core cannot see through the converter that writes one:
/// it leaves its schema empty in a body, leaves it out of a list or dictionary, and calls it a string in a route or query.
/// </summary>
internal sealed class ValueObjectSchemaTransformer : IOpenApiSchemaTransformer
{
    /// <inheritdoc />
    public async Task TransformAsync(OpenApiSchema schema, OpenApiSchemaTransformerContext context, CancellationToken cancellationToken)
    {
        if (ValueObjects.Wrapped(DescribedType(context)) is { } wrapped)
        {
            Describe(schema, await context.GetOrCreateSchemaAsync(wrapped, cancellationToken: cancellationToken));
        }
        else if (context.JsonTypeInfo.ElementType is { } element && ValueObjects.Wrapped(element) is not null)
        {
            var elements = await context.GetOrCreateSchemaAsync(element, cancellationToken: cancellationToken);
            if (context.JsonTypeInfo.KeyType is null)
            {
                schema.Items = elements;
            }
            else
            {
                schema.AdditionalProperties = elements;
            }
        }
    }

    // A route or query parameter's type is reported as string, and its own is on its descriptor.
    private static Type DescribedType(OpenApiSchemaTransformerContext context) =>
        context.JsonPropertyInfo is null && context.ParameterDescription?.ParameterDescriptor?.ParameterType is { } parameter
            ? parameter
            : context.JsonTypeInfo.Type;

    private static void Describe(OpenApiSchema schema, OpenApiSchema wrapped)
    {
        schema.Type = wrapped.Type;
        schema.Format = wrapped.Format;
        schema.Pattern = wrapped.Pattern;
    }
}
