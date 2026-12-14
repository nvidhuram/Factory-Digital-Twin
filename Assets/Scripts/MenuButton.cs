using UnityEngine;
using UnityEngine.UI;
using TMPro;

// The look of one list button / nav tab: hover, pressed and "active" (selected) states.
//
// Hover and pressed come from Unity's Button (Transition = Color Tint): we only fill in its colours.
// "Active" is ours: the button whose view (and target) is the one on screen right now,
// e.g. the camera we are looking through. ViewManager.Changed tells us when to re-check.
public class MenuButton : MonoBehaviour
{
    public UITheme theme;
    public Button button;
    public Image outline;          // 1px border, only shown when active
    public TMP_Text label;
    public Image dot;              // small colour dot (zone colour / camera live)
    public Image progress;         // optional: zone occupancy bar (Image Type = Filled)
    public TMP_Text countText;     // optional: "12 / 60"

    [Header("When is this button active?")]
    public ViewManager.View view;
    public Object target;          // a Zone or CctvPoint; empty = the view alone is enough
    public bool navStyle;          // nav tabs glow amber, list items glow cyan

    ViewManager viewManager;
    Zone zone;                     // set for zone buttons, to show live occupancy

    void OnEnable()
    {
        viewManager = FindAnyObjectByType<ViewManager>();
        if (viewManager) viewManager.Changed += Refresh;   // listen while visible
        Refresh();
        if (zone) InvokeRepeating(nameof(UpdateZoneBar), 0f, 1f);
    }

    void OnDisable()
    {
        if (viewManager) viewManager.Changed -= Refresh;
        CancelInvoke();
    }

    // Called by ButtonList right after it creates the button.
    public void Setup(string text, ViewManager.View forView, Object forTarget, Color dotColor)
    {
        label.text = text;
        view = forView;
        target = forTarget;
        dot.color = dotColor;
        zone = forTarget as Zone;
        if (progress) progress.gameObject.SetActive(zone);
        if (countText) countText.gameObject.SetActive(zone);
        if (zone) InvokeRepeating(nameof(UpdateZoneBar), 0f, 1f);
        Refresh();
    }

    void UpdateZoneBar()
    {
        progress.fillAmount = zone.Capacity == 0 ? 0 : (float)zone.Occupancy / zone.Capacity;
        countText.text = $"{zone.Occupancy}/{zone.Capacity}";
    }

    // Pick the colours for "active" or "normal".
    void Refresh()
    {
        bool active = viewManager && viewManager.CurrentView == view &&
                      (target == null || target == viewManager.CurrentTarget);
        Color accent = navStyle ? theme.amber : theme.cyan;

        ColorBlock c = button.colors;
        c.normalColor = active ? UITheme.Soft(accent, 0.16f) : (navStyle ? Color.clear : theme.raised);
        c.highlightedColor = active ? UITheme.Soft(accent, 0.24f) : theme.hover;
        c.pressedColor = active ? UITheme.Soft(accent, 0.32f) : theme.pressed;
        c.selectedColor = c.normalColor;   // Unity's "selected" = keyboard focus; we use our own active state
        c.fadeDuration = 0.08f;
        button.colors = c;                 // Unity re-applies the current state straight away

        outline.enabled = active;
        outline.color = UITheme.Soft(accent, 0.8f);
        label.color = active && navStyle ? theme.amber : (active || !navStyle ? theme.textPrimary : theme.textSecondary);
    }
}
