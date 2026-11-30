using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace Polymulator
{
    /// <summary>
    /// Four-arc title menu. Uses the same radial geometry language as the campaign
    /// selector, but the arcs are actions instead of chapters.
    /// </summary>
    [UxmlElement]
    public sealed partial class MainMenuRadialSelector : VisualElement
    {
        private struct RadialGeometry
        {
            public Vector2 Center;
            public float Scale;
            public float Inner;
            public float Outer;
            public float Outline;
            public float GapHalf;
        }

        private float radius = 250f;
        private float thickness = 100f;
        private float outlineThickness = 8f;
        private float labelPadding = 30f;
        private float arcGrowDepth = 40f;
        private readonly float[] arcGrowth = new float[4];
        private int activeIndex;

        private enum ShutdownPhase { None, Confirming, Cancelling, Exiting }
        private ShutdownPhase shutdownPhase;
        private float shutdownElapsed;
        private readonly float[] shutdownFill = new float[4];
        private readonly float[] shutdownFillStart = new float[4];
        private readonly float[] shutdownErase = new float[4];
        private static readonly int[] ConfirmOrder = { 2, 1, 0 };
        private static readonly int[] ExitOrder = { 0, 1, 2, 3 };

        [UxmlAttribute("radius")]
        public float Radius
        {
            get => radius;
            set
            {
                float next = Mathf.Max(80f, value);
                if (Mathf.Approximately(radius, next)) return;
                radius = next;
                MarkDirtyRepaint();
            }
        }

        [UxmlAttribute("thickness")]
        public float Thickness
        {
            get => thickness;
            set
            {
                float next = Mathf.Max(24f, value);
                if (Mathf.Approximately(thickness, next)) return;
                thickness = next;
                MarkDirtyRepaint();
            }
        }

        [UxmlAttribute("outline-thickness")]
        public float OutlineThickness
        {
            get => outlineThickness;
            set
            {
                float next = Mathf.Max(0.5f, value);
                if (Mathf.Approximately(outlineThickness, next)) return;
                outlineThickness = next;
                MarkDirtyRepaint();
            }
        }

        [UxmlAttribute("label-padding")]
        public float LabelPadding
        {
            get => labelPadding;
            set => labelPadding = Mathf.Max(0f, value);
        }

        [UxmlAttribute("arc-grow-depth")]
        public float ArcGrowDepth
        {
            get => arcGrowDepth;
            set => arcGrowDepth = Mathf.Max(0f, value);
        }

        public bool InShutdownFlow => shutdownPhase != ShutdownPhase.None;

        public Color GetArcColor(int index)
        {
            return ActiveColor(Mathf.Clamp(index, 0, arcGrowth.Length - 1));
        }

        public Vector2 GetLabelPosition(int index)
        {
            int i = Mathf.Clamp(index, 0, arcGrowth.Length - 1);
            RadialGeometry geo = GetGeometry();
            float angle = i * 90f + 45f;
            float radius = geo.Outer + arcGrowDepth * arcGrowth[i] * geo.Scale + labelPadding * geo.Scale;
            return PolarPoint(geo.Center, radius, angle);
        }

        public float GetArcGrowth(int index)
        {
            return arcGrowth[Mathf.Clamp(index, 0, arcGrowth.Length - 1)];
        }

        public event Action<int> PreviewChanged;
        public event Action<int> Activated;

        public MainMenuRadialSelector()
        {
            pickingMode = PickingMode.Position;
            focusable = true;
            generateVisualContent += OnGenerateVisualContent;
            RegisterCallback<PointerMoveEvent>(OnPointerMove);
            RegisterCallback<PointerDownEvent>(OnPointerDown);
        }

        public void SetActive(int index)
        {
            if (InShutdownFlow) return;
            int next = ((index % 4) + 4) % 4;
            if (next == activeIndex) return;
            activeIndex = next;
            MarkDirtyRepaint();
            NotifyPreview();
        }

        public void MoveSelection(int delta)
        {
            if (InShutdownFlow) return;
            activeIndex = ((activeIndex + delta) % 4 + 4) % 4;
            MarkDirtyRepaint();
            NotifyPreview();
        }

        public void BeginEntryAnimation()
        {
            for (int i = 0; i < arcGrowth.Length; i++) arcGrowth[i] = 0f;
            MarkDirtyRepaint();
        }

        public void BeginShutdownConfirm()
        {
            shutdownPhase = ShutdownPhase.Confirming;
            shutdownElapsed = 0f;
            activeIndex = 3;
            for (int i = 0; i < shutdownFill.Length; i++) shutdownFill[i] = 0f;
            for (int i = 0; i < shutdownErase.Length; i++) shutdownErase[i] = 0f;
            MarkDirtyRepaint();
        }

        public void CancelShutdownConfirm()
        {
            if (shutdownPhase != ShutdownPhase.Confirming) return;
            shutdownPhase = ShutdownPhase.Cancelling;
            shutdownElapsed = 0f;
            for (int i = 0; i < shutdownFillStart.Length; i++) shutdownFillStart[i] = shutdownFill[i];
            MarkDirtyRepaint();
        }

        public void BeginShutdownExit()
        {
            if (shutdownPhase != ShutdownPhase.Confirming) return;
            shutdownPhase = ShutdownPhase.Exiting;
            shutdownElapsed = 0f;
            MarkDirtyRepaint();
        }

        private static float SmoothStep(float t)
        {
            return t * t * (3f - 2f * t);
        }

        private static Color WithAlpha(Color color, float alpha)
        {
            Color result = color;
            result.a = alpha;
            return result;
        }

        private void TickShutdown(float deltaTime, bool reduceMotion, float duration)
        {
            duration = Mathf.Max(0.01f, duration);
            shutdownElapsed += deltaTime;

            if (shutdownPhase == ShutdownPhase.Confirming)
            {
                for (int k = 0; k < ConfirmOrder.Length; k++)
                {
                    float t = reduceMotion
                        ? 1f
                        : Mathf.Clamp01((shutdownElapsed - k * duration) / duration);
                    shutdownFill[ConfirmOrder[k]] = SmoothStep(t);
                }
            }
            else if (shutdownPhase == ShutdownPhase.Cancelling)
            {
                float t = reduceMotion ? 1f : Mathf.Clamp01(shutdownElapsed / (3f * duration));
                float fade = 1f - SmoothStep(t);
                for (int i = 0; i < shutdownFill.Length; i++)
                    shutdownFill[i] = shutdownFillStart[i] * fade;
                if (t >= 1f)
                {
                    for (int i = 0; i < shutdownFill.Length; i++) shutdownFill[i] = 0f;
                    shutdownPhase = ShutdownPhase.None;
                }
            }
            else if (shutdownPhase == ShutdownPhase.Exiting)
            {
                for (int k = 0; k < ExitOrder.Length; k++)
                {
                    float t = reduceMotion
                        ? 1f
                        : Mathf.Clamp01((shutdownElapsed - k * duration) / duration);
                    shutdownErase[ExitOrder[k]] = SmoothStep(t);
                }
            }
            MarkDirtyRepaint();
        }

        public void Tick(float deltaTime, bool reduceMotion, float duration)
        {
            if (shutdownPhase != ShutdownPhase.None)
            {
                TickShutdown(deltaTime, reduceMotion, duration);
                return;
            }

            float speed = reduceMotion ? 1f : 1f - Mathf.Exp(-deltaTime / Mathf.Max(0.01f, duration));
            bool changed = false;
            for (int i = 0; i < arcGrowth.Length; i++)
            {
                float target = i == activeIndex ? 1f : 0f;
                if (Mathf.Approximately(arcGrowth[i], target)) continue;
                arcGrowth[i] = reduceMotion ? target : Mathf.Lerp(arcGrowth[i], target, speed);
                if (Mathf.Approximately(arcGrowth[i], target)) arcGrowth[i] = target;
                changed = true;
            }
            if (changed) MarkDirtyRepaint();
        }

        public void ActivateSelected()
        {
            if (InShutdownFlow) return;
            Activated?.Invoke(activeIndex);
        }

        private void NotifyPreview()
        {
            PreviewChanged?.Invoke(activeIndex);
        }

        private RadialGeometry GetGeometry()
        {
            Rect rect = contentRect;
            float size = Mathf.Min(rect.width, rect.height);
            float extent = radius + outlineThickness * 2f + 8f;
            float scale = Mathf.Clamp(size * 0.5f / Mathf.Max(1f, extent), 0.2f, 1f);
            float gap = Mathf.Min(10f, Mathf.Rad2Deg * outlineThickness / Mathf.Max(1f, radius));

            return new RadialGeometry
            {
                Center = new Vector2(rect.width * 0.5f, rect.height * 0.5f),
                Scale = scale,
                Inner = Mathf.Max(radius - thickness, radius * 0.5f) * scale,
                Outer = radius * scale,
                Outline = Mathf.Max(1f, outlineThickness * scale),
                GapHalf = gap * 0.5f
            };
        }

        private static Vector2 PolarPoint(Vector2 center, float distance, float angle)
        {
            float radians = angle * Mathf.Deg2Rad;
            return center + new Vector2(Mathf.Sin(radians), -Mathf.Cos(radians)) * distance;
        }

        private static void AddWedge(Painter2D painter, RadialGeometry geo, float start, float end, float outer)
        {
            int steps = Mathf.Max(2, Mathf.CeilToInt((end - start) / 2f));
            painter.BeginPath();
            painter.MoveTo(PolarPoint(geo.Center, outer, start));
            for (int i = 1; i <= steps; i++)
                painter.LineTo(PolarPoint(geo.Center, outer, Mathf.Lerp(start, end, i / (float)steps)));
            for (int i = steps; i >= 0; i--)
                painter.LineTo(PolarPoint(geo.Center, geo.Inner, Mathf.Lerp(start, end, i / (float)steps)));
            painter.ClosePath();
        }

        private static Color BaseColor(int index)
        {
            return PaletteSettings.Surface0;
        }

        private static Color ActiveColor(int index)
        {
            switch (index)
            {
                case 1: return PaletteSettings.Teal;
                case 2: return PaletteSettings.Mauve;
                case 3: return PaletteSettings.Red;
                default: return PaletteSettings.Blue;
            }
        }

        private void OnGenerateVisualContent(MeshGenerationContext ctx)
        {
            RadialGeometry geo = GetGeometry();
            if (geo.Scale <= 0f) return;

            Painter2D painter = ctx.painter2D;
            painter.lineJoin = LineJoin.Round;
            for (int i = 0; i < 4; i++)
            {
                float visible = 1f - shutdownErase[i];
                if (visible <= 0.001f) continue;

                float start = i * 90f + geo.GapHalf;
                float end = (i + 1) * 90f - geo.GapHalf;
                float outer = geo.Outer + arcGrowDepth * arcGrowth[i] * geo.Scale;
                AddWedge(painter, geo, start, end, outer);
                painter.fillColor = WithAlpha(i == activeIndex ? ActiveColor(i) : BaseColor(i), visible);
                painter.Fill();
                if (shutdownFill[i] > 0f)
                {
                    AddWedge(painter, geo, start, end, outer);
                    painter.fillColor = WithAlpha(PaletteSettings.Red, shutdownFill[i] * visible);
                    painter.Fill();
                }
                painter.strokeColor = WithAlpha(PaletteSettings.Base, visible);
                painter.lineWidth = geo.Outline;
                painter.Stroke();
            }

            float centerVisible = 1f - shutdownErase[3];
            if (centerVisible > 0.001f)
            {
                painter.BeginPath();
                painter.Arc(geo.Center, geo.Inner, Angle.Degrees(0f), Angle.Degrees(360f), ArcDirection.Clockwise);
                painter.ClosePath();
                painter.fillColor = WithAlpha(PaletteSettings.Crust, centerVisible);
                painter.Fill();
                painter.strokeColor = WithAlpha(PaletteSettings.Base, centerVisible);
                painter.lineWidth = geo.Outline;
                painter.Stroke();
            }
        }

        private int HitTest(Vector2 localPoint)
        {
            RadialGeometry geo = GetGeometry();
            Vector2 delta = localPoint - geo.Center;

            float angle = Mathf.Atan2(delta.x, -delta.y) * Mathf.Rad2Deg;
            if (angle < 0f) angle += 360f;
            if (angle >= 359.99f) angle = 359.99f;

            int index = Mathf.Clamp(Mathf.FloorToInt(angle / 90f), 0, 3);
            float local = angle - index * 90f;
            if (local < geo.GapHalf || local > 90f - geo.GapHalf) return -1;

            float outer = geo.Outer + arcGrowDepth * arcGrowth[index] * geo.Scale;
            float distance = delta.magnitude;
            if (distance < geo.Inner - 4f * geo.Scale || distance > outer + 2f * geo.Scale) return -1;
            return index;
        }

        private void OnPointerMove(PointerMoveEvent evt)
        {
            if (InShutdownFlow) return;
            int index = HitTest(evt.localPosition);
            if (index < 0) return;
            if (!hasFocusPseudoState) Focus();
            SetActive(index);
        }

        private void OnPointerDown(PointerDownEvent evt)
        {
            if (InShutdownFlow) return;
            int index = HitTest(evt.localPosition);
            if (index < 0) return;
            evt.StopPropagation();
            SetActive(index);
            Focus();
            Activated?.Invoke(index);
        }
    }
}
