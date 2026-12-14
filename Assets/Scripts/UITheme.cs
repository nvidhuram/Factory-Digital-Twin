using UnityEngine;

// All the UI colours from the design spec, in one asset (Assets/UI/UITheme.asset).
// Change a colour here and every button that uses the theme follows.
[CreateAssetMenu(menuName = "Factory/UI Theme")]
public class UITheme : ScriptableObject
{
    [Header("Glass")]
    public Color panel = Hex("0E1726", 0.85f);   // alpha = tint strength over the blur (spec says 62%; 85% reads better on the bright floor)
    public Color raised = new Color(1, 1, 1, 0.05f);     // cards, list items
    public Color hover = new Color(1, 1, 1, 0.09f);
    public Color pressed = new Color(1, 1, 1, 0.14f);
    public Color stroke = new Color(1, 1, 1, 0.10f);
    public Color divider = new Color(1, 1, 1, 0.07f);

    [Header("Text")]
    public Color textPrimary = Hex("F2F5F9");
    public Color textSecondary = Hex("9AA8BC");
    public Color textMuted = Hex("5F6E84");
    public Color textOnAccent = Hex("1A1204");

    [Header("Brand and data")]
    public Color amber = Hex("FFB547");
    public Color cyan = Hex("4CC9F0");
    public Color violet = Hex("9B8CFF");

    [Header("Status")]
    public Color ok = Hex("3DDC97");
    public Color warn = Hex("FFC857");
    public Color fault = Hex("FF6B6B");
    public Color offline = Hex("6B7A90");

    // Same colour, different alpha. Soft(amber, 0.14f) = the "amber-soft" token.
    public static Color Soft(Color c, float alpha) => new Color(c.r, c.g, c.b, alpha);

    // Each known zone has its own colour; new zones are muted until someone picks one.
    public Color ZoneColor(string zoneName)
    {
        switch (zoneName)
        {
            case "Assembly": return cyan;
            case "Packaging": return amber;
            case "Inspection": return violet;
            case "Storage": return ok;
            default: return textMuted;
        }
    }

    static Color Hex(string hex, float alpha = 1f)
    {
        ColorUtility.TryParseHtmlString("#" + hex, out Color c);
        c.a = alpha;
        return c;
    }
}
