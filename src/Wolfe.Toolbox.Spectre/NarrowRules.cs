using Spectre.Console;
using Spectre.Console.Rendering;

namespace Wolfe.Toolbox.Spectre;

/// <summary>
/// Keeps each rule to a readable width on a console that is much wider.
/// </summary>
internal sealed class NarrowRules : IRenderHook
{
    /// <inheritdoc />
    public IEnumerable<IRenderable> Process(RenderOptions options, IEnumerable<IRenderable> renderables) =>
        renderables.Select(renderable => renderable is Rule ? new NarrowRenderable(renderable) : renderable);
}
