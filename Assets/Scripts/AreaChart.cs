using UnityEngine;
using UnityEngine.UI;

// A tiny line + area chart for uGUI (uGUI has no chart component).
// It is a Graphic, like Image: Unity asks it for a mesh in OnPopulateMesh and we build
// triangles from the values. Call SetValues() and it redraws once (no Update).
[RequireComponent(typeof(CanvasRenderer))]
public class AreaChart : MaskableGraphic
{
    public float lineWidth = 2.5f;
    [Range(0, 1)] public float areaAlpha = 0.35f;   // fill strength at the line; fades to 0 at the bottom

    float[] values = { 0.2f, 0.5f, 0.4f, 0.8f, 0.6f };   // placeholder so it shows in the editor

    public void SetValues(float[] newValues)
    {
        values = newValues;
        SetVerticesDirty();   // "please rebuild my mesh" - Unity calls OnPopulateMesh before drawing
    }

    protected override void OnPopulateMesh(VertexHelper vh)
    {
        vh.Clear();
        if (values == null || values.Length < 2) return;

        float max = 0.0001f;
        foreach (float v in values) max = Mathf.Max(max, v);

        Rect r = GetPixelAdjustedRect();
        Color top = new Color(color.r, color.g, color.b, color.a * areaAlpha);
        Color bottom = new Color(color.r, color.g, color.b, 0);

        for (int i = 0; i < values.Length; i++)
        {
            float x = r.xMin + r.width * i / (values.Length - 1);
            float y = r.yMin + r.height * values[i] / max;

            // Area: one vertex on the line, one on the bottom edge. Neighbours make two triangles.
            vh.AddVert(new Vector3(x, y), top, Vector4.zero);
            vh.AddVert(new Vector3(x, r.yMin), bottom, Vector4.zero);
            if (i > 0)
            {
                int k = i * 2;
                vh.AddTriangle(k - 2, k, k - 1);
                vh.AddTriangle(k, k + 1, k - 1);
            }
        }

        // Line: a thin quad between each pair of points, drawn on top of the area.
        for (int i = 1; i < values.Length; i++)
        {
            Vector2 a = Point(r, max, i - 1), b = Point(r, max, i);
            Vector2 side = Vector2.Perpendicular((b - a).normalized) * lineWidth * 0.5f;
            int k = vh.currentVertCount;
            vh.AddVert(a - side, color, Vector4.zero);
            vh.AddVert(a + side, color, Vector4.zero);
            vh.AddVert(b + side, color, Vector4.zero);
            vh.AddVert(b - side, color, Vector4.zero);
            vh.AddTriangle(k, k + 1, k + 2);
            vh.AddTriangle(k, k + 2, k + 3);
        }
    }

    Vector2 Point(Rect r, float max, int i) =>
        new Vector2(r.xMin + r.width * i / (values.Length - 1), r.yMin + r.height * values[i] / max);
}
