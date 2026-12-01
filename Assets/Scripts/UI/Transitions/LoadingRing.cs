using UnityEngine;
using UnityEngine.UIElements;

namespace Polymulator
{
    /// <summary>
    /// Sectioned clockwise progress ring used by the scene-load transition.
    /// Geometry defaults match the main-menu radial selector.
    /// </summary>
    [UxmlElement]
    public sealed partial class LoadingRing : VisualElement
    {
        private const int SegmentCount = 12;

        private float progress;
        private float radius = 250f;
        private float thickness = 100f;
        private float outlineThickness = 8f;

        [UxmlAttribute("progress")]
        public float Progress
        {
            get => progress;
            set
            {
                float next = Mathf.Clamp01(value);
                if (Mathf.Approximately(progress, next)) return;
                progress = next;
                MarkDirtyRepaint();
            }
        }

        [UxmlAttribute("ring-radius")]
        public float Radius
        {
            get => radius;
            set
            {
                radius = Mathf.Max(80f, value);
                MarkDirtyRepaint();
            }
        }

        [UxmlAttribute("ring-thickness")]
        public float Thickness
        {
            get => thickness;
            set
            {
                thickness = Mathf.Max(24f, value);
                MarkDirtyRepaint();
            }
        }

        [UxmlAttribute("ring-outline")]
        public float OutlineThickness
        {
            get => outlineThickness;
            set
            {
                outlineThickness = Mathf.Max(0.5f, value);
                MarkDirtyRepaint();
            }
        }

        public LoadingRing()
        {
            pickingMode = PickingMode.Ignore;
            generateVisualContent += OnGenerateVisualContent;
        }

        private void OnGenerateVisualContent(MeshGenerationContext ctx)
        {
            RadialDrawing.Geometry geo = RadialDrawing.Fit(contentRect, radius, thickness, outlineThickness);
            if (geo.Scale <= 0f) return;

            float gap = Mathf.Min(10f, Mathf.Rad2Deg * outlineThickness / Mathf.Max(1f, radius));
            float gapHalf = gap * 0.5f;
            float segmentSpan = 360f / SegmentCount;
            int activeSegments = Mathf.CeilToInt(progress * SegmentCount);

            Painter2D painter = ctx.painter2D;
            painter.lineJoin = LineJoin.Round;

            for (int i = 0; i < SegmentCount; i++)
            {
                float start = i * segmentSpan + gapHalf;
                float end = (i + 1) * segmentSpan - gapHalf;
                bool active = i < activeSegments;

                RadialDrawing.AddWedge(painter, geo.Center, geo.Inner, geo.Outer, start, end);
                painter.fillColor = active
                    ? PaletteSettings.Blue
                    : RadialDrawing.WithAlpha(PaletteSettings.Surface0, 0.55f);
                painter.Fill();
            }

            // One solid gap per boundary, matching the level menu's single-line separator.
            painter.fillColor = PaletteSettings.Base;
            for (int i = 0; i < SegmentCount; i++)
            {
                float boundary = i * segmentSpan;
                RadialDrawing.AddWedge(painter, geo.Center, geo.Inner, geo.Outer,
                    boundary - gapHalf, boundary + gapHalf);
                painter.Fill();
            }

            // Keep the inner and outer ring outlines continuous.
            painter.strokeColor = PaletteSettings.Base;
            painter.lineWidth = geo.Outline;
            painter.BeginPath();
            painter.Arc(geo.Center, geo.Outer, Angle.Degrees(0f), Angle.Degrees(360f), ArcDirection.Clockwise);
            painter.Stroke();
            painter.BeginPath();
            painter.Arc(geo.Center, geo.Inner, Angle.Degrees(0f), Angle.Degrees(360f), ArcDirection.Clockwise);
            painter.Stroke();
        }
    }
}
