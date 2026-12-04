using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

namespace Polymulator
{
    /// <summary>
    /// Standalone scene-load transition. Owns the async scene operation and its UI;
    /// the caller only supplies the scene name, display text and a menu-hide callback.
    /// </summary>
    public sealed class SceneLoadTransition
    {
        private const float MinimumLoadingDuration = 1.0f;
        private const float MinimumCollapseDuration = 0.24f;
        private const float FadeOutToChamberDuration = 0.28f;
        private const float FadeInChamberDuration = 0.42f;

        private enum Phase { Idle, ShrinkLevel, ExpandRing, Loading, Collapse, Activating }

        private VisualElement overlay;
        private VisualElement levelSurface;
        private LoadingRing ring;
        private Label label;
        private AsyncOperation operation;
        private IVisualElementScheduledItem tickItem;
        private Phase phase;
        private float phaseElapsed;
        private float stageDuration;
        private string baseText;
        private bool reduceMotion;

        private bool IsRunning => phase != Phase.Idle;

        public void Bind(VisualElement host)
        {
            if (host == null) return;
            overlay = host.Q<VisualElement>("scene-load-overlay");
            ring = host.Q<LoadingRing>("loading-ring");
            label = host.Q<Label>("loading-label");
        }

        public bool Begin(VisualElement levelSurface, string sceneName, string text, Action hideMenuUi, float stageDuration)
        {
            if (overlay == null || ring == null || label == null || IsRunning) return false;
            if (string.IsNullOrEmpty(sceneName)) return false;

            try
            {
                operation = SceneManager.LoadSceneAsync(sceneName);
            }
            catch (Exception)
            {
                operation = null;
                return false;
            }
            if (operation == null) return false;

            operation.allowSceneActivation = false;

            this.levelSurface = levelSurface;
            this.stageDuration = Mathf.Max(0.01f, stageDuration);
            baseText = text ?? string.Empty;
            reduceMotion = SimulationSettings.ReduceMotion;

            phaseElapsed = 0f;
            ring.Progress = 0f;
            SetScale(ring, 0.3f);
            label.style.opacity = 0f;
            label.text = baseText;
            overlay.RemoveFromClassList("scene-load-overlay--hidden");
            overlay.pickingMode = PickingMode.Position;

            hideMenuUi?.Invoke();
            SetPhase(Phase.ShrinkLevel);
            tickItem = overlay.schedule.Execute(() => Tick()).Every(16);
            return true;
        }

        private static void SetScale(VisualElement element, float scale)
        {
            element.style.scale = new Scale(new Vector2(scale, scale));
        }

        private void SetPhase(Phase next)
        {
            phase = next;
            phaseElapsed = 0f;
        }

        private float StageDuration => reduceMotion ? Mathf.Min(0.02f, stageDuration) : stageDuration;
        private float CollapseDuration => reduceMotion ? Mathf.Min(0.02f, stageDuration) : Mathf.Max(stageDuration, MinimumCollapseDuration);

        private void Tick()
        {
            if (phase == Phase.Idle) return;
            phaseElapsed += Time.unscaledDeltaTime;

            switch (phase)
            {
                case Phase.ShrinkLevel:
                    {
                        float t = Mathf.Clamp01(phaseElapsed / StageDuration);
                        float eased = Mathf.SmoothStep(0f, 1f, t);
                        if (levelSurface != null)
                        {
                            SetScale(levelSurface, Mathf.Lerp(1f, 0f, eased));
                            levelSurface.style.opacity = 1f - eased;
                            if (t >= 1f) levelSurface.style.display = DisplayStyle.None;
                        }
                        if (t >= 1f) SetPhase(Phase.ExpandRing);
                        break;
                    }

                case Phase.ExpandRing:
                    {
                        float t = Mathf.Clamp01(phaseElapsed / StageDuration);
                        float eased = Mathf.SmoothStep(0f, 1f, t);
                        SetScale(ring, Mathf.Lerp(0.3f, 1f, eased));
                        label.style.opacity = eased;
                        if (t >= 1f) SetPhase(Phase.Loading);
                        break;
                    }

                case Phase.Loading:
                    {
                        float p = operation == null ? 0f : operation.progress;
                        float realProgress = p >= 0.9f ? 1f : Mathf.Clamp01(p / 0.9f);
                        float displayDuration = reduceMotion ? 0.05f : MinimumLoadingDuration;
                        float timeProgress = Mathf.Clamp01(phaseElapsed / displayDuration);
                        float visualProgress = Mathf.Min(realProgress, timeProgress);
                        ring.Progress = visualProgress;
                        label.text = baseText + Ellipsis(phaseElapsed);
                        if (realProgress >= 1f && visualProgress >= 1f) SetPhase(Phase.Collapse);
                        break;
                    }

                case Phase.Collapse:
                    {
                        float t = Mathf.Clamp01(phaseElapsed / CollapseDuration);
                        float eased = Mathf.SmoothStep(0f, 1f, t);
                        SetScale(ring, Mathf.Lerp(1f, 0f, eased));
                        label.style.opacity = 1f - eased;
                        if (t >= 1f)
                        {
                            AsyncOperation handoff = operation;
                            operation = null;
                            SetPhase(Phase.Activating);
                            if (handoff != null)
                            {
                                SceneTransition.BeginFromAsyncOperation(
                                    handoff,
                                    FadeOutToChamberDuration,
                                    FadeInChamberDuration,
                                    PaletteSettings.Crust);
                            }
                            else
                            {
                                Cleanup();
                            }
                        }
                        break;
                    }

                case Phase.Activating:
                    if (!SceneTransition.IsActive) Cleanup();
                    break;
            }
        }

        private string Ellipsis(float elapsed)
        {
            if (reduceMotion) return "...";
            int count = 1 + (Mathf.FloorToInt(elapsed / 0.2f) % 3);
            return new string('.', count);
        }

        private void Cleanup()
        {
            tickItem?.Pause();
            tickItem = null;

            if (operation != null)
            {
                if (!operation.isDone) operation.allowSceneActivation = true;
                operation = null;
            }

            overlay?.AddToClassList("scene-load-overlay--hidden");
            if (overlay != null) overlay.pickingMode = PickingMode.Ignore;
            if (ring != null)
            {
                ring.Progress = 0f;
                ring.style.display = DisplayStyle.None;
            }
            if (label != null)
            {
                label.text = string.Empty;
                label.style.opacity = 0f;
            }
            if (levelSurface != null)
            {
                SetScale(levelSurface, 1f);
                levelSurface.style.opacity = 1f;
                levelSurface.style.display = DisplayStyle.Flex;
            }

            levelSurface = null;
            baseText = string.Empty;
            phase = Phase.Idle;
        }
    }
}
