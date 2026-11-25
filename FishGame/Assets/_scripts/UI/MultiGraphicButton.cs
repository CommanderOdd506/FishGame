using UnityEngine;
using UnityEngine.UI;

public class MultiGraphicButton : Button
{
    Graphic[] _extraGraphics;

    protected override void Awake()
    {
        base.Awake();
        CacheGraphics();
    }

    void CacheGraphics()
    {
        // Every Graphic under the button except the main target
        var all = GetComponentsInChildren<Graphic>(true);
        _extraGraphics = System.Array.FindAll(all, g => g != targetGraphic);
    }

    protected override void DoStateTransition(SelectionState state, bool instant)
    {
        base.DoStateTransition(state, instant);
        if (transition != Transition.ColorTint) return;
        if (_extraGraphics == null) CacheGraphics();

        Color c = state switch
        {
            SelectionState.Highlighted => colors.highlightedColor,
            SelectionState.Pressed => colors.pressedColor,
            SelectionState.Selected => colors.selectedColor,
            SelectionState.Disabled => colors.disabledColor,
            _ => colors.normalColor
        };

        float t = instant ? 0f : colors.fadeDuration;
        foreach (var g in _extraGraphics)
            if (g) g.CrossFadeColor(c * colors.colorMultiplier, t, true, true);
    }
}