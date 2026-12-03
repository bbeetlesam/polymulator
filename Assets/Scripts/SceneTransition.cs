using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Polymulator
{
    /// <summary>
    /// Persistent uGUI Screen-Space Overlay transition controller.
    /// Fades cleanly using Catppuccin Mantle/Crust without legacy OnGUI allocations,
    /// blocking pointer clicks while loading between MainMenu and simulation chambers.
    /// </summary>
    public sealed class SceneTransition : MonoBehaviour
    {
        private enum Phase { Waiting, FadeOut, Activating, FadeIn, Done }
        private enum Mode { LoadScene, ActivateAsyncOperation, Quit }

        private Image fadeImage;
        private string sceneName;
        private AsyncOperation asyncOperation;
        private float delay;
        private float fadeOutDuration;
        private float fadeInDuration;
        private float phaseElapsed;
        private int settleFrames;
        private float alpha;
        private Phase phase;
        private Mode mode;
        private Color fadeColor;

        private static SceneTransition activeTransition;

        public static bool IsActive => activeTransition != null;
        public static float CurrentAlpha => activeTransition != null ? activeTransition.alpha : 0f;
        public static bool IsOpaqueOrFadingOut =>
            activeTransition != null &&
            (activeTransition.phase == Phase.Waiting ||
             activeTransition.phase == Phase.FadeOut ||
             activeTransition.phase == Phase.Activating);

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStaticState()
        {
            activeTransition = null;
        }

        public static void Begin(string targetScene, float waitSeconds, float duration)
            => Begin(targetScene, waitSeconds, duration, PaletteSettings.Mantle);

        public static void Begin(string targetScene, float waitSeconds, float duration, Color color)
        {
            if (activeTransition != null) return;
            SceneTransition transition = Create(waitSeconds, duration, duration, color);
            transition.mode = Mode.LoadScene;
            transition.sceneName = targetScene;
        }

        public static void BeginFromAsyncOperation(AsyncOperation operation, float fadeOutSeconds, float fadeInSeconds, Color color)
        {
            if (operation == null) return;
            if (activeTransition != null) CancelIfActive();
            SceneTransition transition = Create(0f, fadeOutSeconds, fadeInSeconds, color);
            transition.mode = Mode.ActivateAsyncOperation;
            transition.asyncOperation = operation;
            transition.phase = Phase.FadeOut;
            transition.phaseElapsed = 0f;
        }

        public static void Quit(float waitSeconds, float duration)
        {
            if (activeTransition != null) return;
            SceneTransition transition = Create(waitSeconds, duration, duration, PaletteSettings.Crust);
            transition.mode = Mode.Quit;
        }

        /// <summary>Cancels and destroys any in-flight scene transition overlay.</summary>
        public static void CancelIfActive()
        {
            if (activeTransition == null) return;
            SceneTransition current = activeTransition;
            activeTransition = null;
            current.enabled = false;
            current.gameObject.SetActive(false);
            Destroy(current.gameObject);
        }

        private static SceneTransition Create(float waitSeconds, float outDuration, float inDuration, Color color)
        {
            GameObject overlay = new GameObject("Scene Transition");
            DontDestroyOnLoad(overlay);

            Canvas canvas = overlay.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 9999;

            GameObject panelGo = new GameObject("TransitionFadePanel");
            panelGo.transform.SetParent(overlay.transform, false);
            RectTransform rt = panelGo.AddComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;

            Image img = panelGo.AddComponent<Image>();
            img.raycastTarget = true;
            color.a = 0f;
            img.color = color;

            SceneTransition transition = overlay.AddComponent<SceneTransition>();
            transition.fadeImage = img;
            transition.fadeColor = color;
            activeTransition = transition;
            bool reduce = SimulationSettings.ReduceMotion;
            transition.delay = reduce ? 0f : Mathf.Max(0f, waitSeconds);
            transition.fadeOutDuration = reduce ? Mathf.Min(0.08f, Mathf.Max(0.05f, outDuration)) : Mathf.Max(0.05f, outDuration);
            transition.fadeInDuration = reduce ? Mathf.Min(0.10f, Mathf.Max(0.05f, inDuration)) : Mathf.Max(0.05f, inDuration);
            transition.phaseElapsed = 0f;
            transition.phase = Phase.Waiting;
            return transition;
        }

        private void Update()
        {
            float dt = Mathf.Min(Time.unscaledDeltaTime, 0.05f);

            switch (phase)
            {
                case Phase.Waiting:
                    phaseElapsed += dt;
                    if (phaseElapsed >= delay)
                    {
                        phase = Phase.FadeOut;
                        phaseElapsed = 0f;
                    }
                    break;

                case Phase.FadeOut:
                    phaseElapsed += dt;
                    alpha = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(phaseElapsed / fadeOutDuration));
                    ApplyAlpha();
                    if (phaseElapsed >= fadeOutDuration)
                    {
                        alpha = 1f;
                        ApplyAlpha();
                        if (mode == Mode.Quit)
                        {
                            phase = Phase.Done;
                            QuitGame();
                        }
                        else if (mode == Mode.ActivateAsyncOperation)
                        {
                            Time.timeScale = 1f;
                            if (asyncOperation != null) asyncOperation.allowSceneActivation = true;
                            phase = Phase.Activating;
                            settleFrames = 0;
                        }
                        else
                        {
                            Time.timeScale = 1f;
                            SceneManager.LoadScene(sceneName);
                            phase = Phase.Activating;
                            settleFrames = 0;
                        }
                    }
                    break;

                case Phase.Activating:
                    alpha = 1f;
                    ApplyAlpha();
                    if (mode == Mode.ActivateAsyncOperation && asyncOperation != null && !asyncOperation.isDone)
                        break;
                    settleFrames++;
                    if (settleFrames >= 2)
                    {
                        phase = Phase.FadeIn;
                        phaseElapsed = 0f;
                    }
                    break;

                case Phase.FadeIn:
                    phaseElapsed += dt;
                    alpha = 1f - Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(phaseElapsed / fadeInDuration));
                    ApplyAlpha();
                    if (phaseElapsed >= fadeInDuration)
                    {
                        alpha = 0f;
                        ApplyAlpha();
                        phase = Phase.Done;
                        Destroy(gameObject);
                    }
                    break;
            }
        }

        private void ApplyAlpha()
        {
            if (fadeImage == null) return;
            Color c = fadeColor;
            c.a = Mathf.Clamp01(alpha);
            fadeImage.color = c;
            fadeImage.raycastTarget = alpha > 0.02f;
        }

        private static void QuitGame()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        private void OnDestroy()
        {
            if (activeTransition == this) activeTransition = null;
        }
    }
}
