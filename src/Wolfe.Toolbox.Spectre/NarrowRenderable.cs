using Spectre.Console.Rendering;

namespace Wolfe.Toolbox.Spectre;

/// <summary>
/// Renders something as it would be on a console of 80 columns.
/// </summary>
/// <param name="inner">What to render.</param>
internal sealed class NarrowRenderable(IRenderable inner) : IRenderable
{
    private const int Width = 80;

    /// <inheritdoc />
    public Measurement Measure(RenderOptions options, int maxWidth) => inner.Measure(options, Math.Min(maxWidth, Width));

    /// <inheritdoc />
    public IEnumerable<Segment> Render(RenderOptions options, int maxWidth) => inner.Render(options, Math.Min(maxWidth, Width));
}
