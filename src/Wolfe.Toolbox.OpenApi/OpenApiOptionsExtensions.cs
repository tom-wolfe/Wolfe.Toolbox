using Microsoft.AspNetCore.OpenApi;

namespace Wolfe.Toolbox.OpenApi;

/// <summary>
/// Extends what an OpenAPI document describes.
/// </summary>
public static class OpenApiOptionsExtensions
{
    extension(OpenApiOptions options)
    {
        /// <summary>
        /// Describes every Vogen value object as the type it wraps, wherever a request or response has one.
        /// </summary>
        public OpenApiOptions AddValueObjectSchemas() => options.AddSchemaTransformer(new ValueObjectSchemaTransformer());
    }
}
