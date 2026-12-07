namespace Timbn.GraveyardKeeperTwo.Core.Framework;

/// <summary>
/// A scroll area that fills the box it is in. What is added grows a column that scrolls once it is taller than the area,
/// so a popup that holds one needs a height of its own.
/// <see cref="TimbnPageShorthands.Scroll"/> puts one on a page in a single call.
/// </summary>
/// <param name="build">Fills the column that scrolls.</param>
public sealed class TimbnScroll(Action<TimbnPageBuilder> build) : TimbnComponent
{
    /// <summary>Does nothing, and goes away in Core 3.</summary>
    public float Bleed { get; set; }

    /// <summary>Shows a thin scrollbar beside the area while what it holds overflows.</summary>
    public bool Scrollbar { get; set; }

    /// <summary>The room <see cref="Scrollbar"/> takes at the right of the area while it shows.</summary>
    public const float ScrollbarWidth = ScrollbarHelper.Width + ScrollbarHelper.Spacing;

    protected internal override RectTransform Build(Transform parent)
    {
        var content = TimbnUi.Scroll(parent, out var scroll);
        TimbnUi.FillHeight(scroll);
        if (Scrollbar)
        {
            ScrollbarHelper.Add(scroll);
        }

        build(BuilderFor(content));
        return (RectTransform)scroll.transform;
    }
}
