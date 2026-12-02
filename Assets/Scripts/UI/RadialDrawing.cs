using UnityEngine;
using UnityEngine.UIElements;

namespace Polymulator
{
    /// <summary>
    /// Shared radial geometry and Painter2D helpers used by the menu rings and the
    /// scene-load progress ring. Keeps fit/polar/wedge math in one place.
    /// </summary>
    internal static class RadialDrawing
    {
        internal struct Geometry
        {
            public Vector2 Center;
            public float Scale;
            public float Inner;
            public float Outer;
            public float Outline;
            public float GapHalf;
        }

        internal static Geometry Fit(Rect rect, float radius, float thickness, float outlineThickness)
        {
            float size = Mathf.Min(rect.width, rect.height);
            float extent = radius + outlineThickness * 2f + 8f;
            float scale = Mathf.Clamp(size * 0.5f / Mathf.Max(1f, extent), 0.2f, 1f);
            return new Geometry
            {
                Center = new Vector2(rect.width * 0.5f, rect.height * 0.5f),
                Scale = scale,
                Inner = Mathf.Max(radius - thickness, radius * 0.5f) * scale,
                Outer = radius * scale,
                Outline = Mathf.Max(1f, outlineThickness * scale)
            };
        }

        internal static Vector2 PolarPoint(Vector2 center, float distance, float angleDegrees)
        {
            float radians = angleDegrees * Mathf.Deg2Rad;
            return center + new Vector2(Mathf.Sin(radians), -Mathf.Cos(radians)) * distance;
        }

        internal static void AddWedge(Painter2D painter, Vector2 center, float inner, float outer, float start, float end)
        {
            int steps = Mathf.Max(2, Mathf.CeilToInt((end - start) / 2f));
            painter.BeginPath();
            painter.MoveTo(PolarPoint(center, outer, start));
            for (int i = 1; i <= steps; i++)
                painter.LineTo(PolarPoint(center, outer, Mathf.Lerp(start, end, i / (float)steps)));
            for (int i = steps; i >= 0; i--)
                painter.LineTo(PolarPoint(center, inner, Mathf.Lerp(start, end, i / (float)steps)));
            painter.ClosePath();
        }

        internal static Color WithAlpha(Color color, float alpha)
        {
            Color result = color;
            result.a = alpha;
            return result;
        }
    }
}
