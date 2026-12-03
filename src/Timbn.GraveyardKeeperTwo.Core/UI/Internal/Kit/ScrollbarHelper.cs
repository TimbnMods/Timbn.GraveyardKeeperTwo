using UnityEngine.UI;

namespace Timbn.GraveyardKeeperTwo.Core.Framework;

internal static class ScrollbarHelper
{
    private const float _width = 2f;
    private const float _gap = 3f;
    private static readonly Color _track = new(0.1f, 0.1f, 0.13f, 0.65f);
    private static readonly Color _handle = new Color32(103, 102, 105, 255);

    internal static void Add(ScrollRect scroll)
    {
        var bar = TimbnUi.Box(scroll.transform, "Scrollbar");
        TimbnUi.Element(bar).ignoreLayout = true;
        bar.anchorMin = new Vector2(1f, 0f);
        bar.anchorMax = Vector2.one;
        bar.offsetMin = new Vector2(-_width, 0f);
        bar.offsetMax = Vector2.zero;
        bar.gameObject.AddComponent<Image>().color = _track;
        scroll.content.GetComponent<VerticalLayoutGroup>().padding.right += (int)(_gap + _width);

        var area = TimbnUi.Stretch(TimbnUi.Box(bar, "Sliding Area"));
        var handle = TimbnUi.Stretch(TimbnUi.Box(area, "Handle"));
        var thumb = handle.gameObject.AddComponent<Image>();
        thumb.color = _handle;

        var scrollbar = bar.gameObject.AddComponent<Scrollbar>();
        scrollbar.handleRect = handle;
        scrollbar.targetGraphic = thumb;
        scrollbar.direction = Scrollbar.Direction.BottomToTop;
        scrollbar.transition = Selectable.Transition.None;
        scrollbar.navigation = TimbnUi.NoNavigation;
        scroll.verticalScrollbar = scrollbar;
        scroll.verticalScrollbarVisibility = ScrollRect.ScrollbarVisibility.AutoHide;
    }
}
