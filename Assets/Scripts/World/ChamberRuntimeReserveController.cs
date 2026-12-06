using System;
using UnityEngine;

namespace Polymulator
{
    public enum CanonicalEndingKind
    {
        Certified = 0,
        Erased = 1
    }

    public struct CanonicalEndingOutcome
    {
        public CanonicalEndingKind kind;
        public string title;
        public string badge;
        public string summary;
        public string[] sequenceLines;
    }

    /// <summary>
    /// Manages the final-chamber runtime reserve countdown (STORY_BIBLE.md section 10, MECHANICS.md section 2.4).
    /// Only active on chambers where LevelInfo.EnableRuntimeReserve is true.
    /// Emits top-right SYSTEM push notifications, triggers SIM's post-notification tone shift,
    /// and resolves strictly into Ending A (Certified) or Ending B (Erased).
    /// </summary>
    public sealed class ChamberRuntimeReserveController : MonoBehaviour
    {
        private static readonly float[] EscalationThresholds = { 45f, 20f, 10f };

        [Header("Runtime Reserve (Final Chamber Only)")]
        [Min(10f)] public float reserveDurationSeconds = 90f;
        [Min(0.5f)] public float interruptDelayAfterIntro = 2.6f;

        private bool armed;
        private bool countdownStarted;
        private bool resolved;
        private float startDelayElapsed;
        private float remainingSeconds;
        private int nextThresholdIndex;

        public bool IsCountdownActive => countdownStarted && !resolved;
        public bool IsResolved => resolved;
        public float RemainingSeconds => Mathf.Max(0f, remainingSeconds);

        public event Action<string, float, bool> OnReserveNotification;
        public event Action OnTakeoverCommandTriggered;
        public event Action<CanonicalEndingOutcome> OnEndingResolved;

        public void Configure(float durationSeconds)
        {
            reserveDurationSeconds = Mathf.Max(10f, durationSeconds);
            remainingSeconds = reserveDurationSeconds;
            armed = true;
            countdownStarted = false;
            resolved = false;
            startDelayElapsed = 0f;
            nextThresholdIndex = 0;

            while (nextThresholdIndex < EscalationThresholds.Length &&
                   EscalationThresholds[nextThresholdIndex] >= reserveDurationSeconds)
            {
                nextThresholdIndex++;
            }
        }

        private void Update()
        {
            if (!armed || resolved || Time.timeScale <= 0f) return;
            if (SimulationInputLock.IsIntroLocked) return;

            if (!countdownStarted)
            {
                startDelayElapsed += Time.deltaTime;
                if (startDelayElapsed >= interruptDelayAfterIntro)
                {
                    countdownStarted = true;
                    remainingSeconds = reserveDurationSeconds;
                    string clock = FormatClock(remainingSeconds);
                    OnReserveNotification?.Invoke(L.T("ending.reserve.interrupted", clock), remainingSeconds, true);
                    // The SYSTEM notice is machine state first; SIM turns cold only after it.
                    OnTakeoverCommandTriggered?.Invoke();
                }
                return;
            }

            remainingSeconds -= Time.deltaTime;
            while (nextThresholdIndex < EscalationThresholds.Length &&
                   remainingSeconds <= EscalationThresholds[nextThresholdIndex])
            {
                float threshold = EscalationThresholds[nextThresholdIndex];
                nextThresholdIndex++;
                OnReserveNotification?.Invoke(L.T("ending.reserve.update", FormatClock(threshold)), remainingSeconds, false);
            }

            if (remainingSeconds <= 0f)
            {
                remainingSeconds = 0f;
                TriggerErasureEnding(false);
            }
        }

        public void TriggerCertifiedEnding()
        {
            if (resolved) return;
            resolved = true;

            SimulationProgress.RecordEnding("Certified");
            CanonicalEndingOutcome outcome = new CanonicalEndingOutcome
            {
                kind = CanonicalEndingKind.Certified,
                badge = L.T("ending.certified.badge"),
                title = L.T("ending.certified.title"),
                summary = L.T("ending.certified.summary"),
                sequenceLines = new[]
                {
                    L.T("ending.certified.line.sim_wipe"),
                    L.T("ending.certified.line.0"),
                    L.T("ending.certified.line.1"),
                    L.T("ending.certified.line.2"),
                    L.T("ending.certified.line.3")
                }
            };
            OnEndingResolved?.Invoke(outcome);
        }

        public void TriggerErasureEnding(bool leftEarly)
        {
            if (resolved) return;
            resolved = true;

            SimulationProgress.RecordEnding("Erased");
            string clockLine = leftEarly
                ? L.T("ending.erased.line.0_early", FormatClock(remainingSeconds))
                : L.T("ending.erased.line.0");

            CanonicalEndingOutcome outcome = new CanonicalEndingOutcome
            {
                kind = CanonicalEndingKind.Erased,
                badge = L.T("ending.erased.badge"),
                title = L.T("ending.erased.title"),
                summary = L.T("ending.erased.summary"),
                sequenceLines = new[]
                {
                    clockLine,
                    L.T("ending.erased.line.1"),
                    L.T("ending.erased.line.2"),
                    L.T("ending.erased.line.3")
                }
            };
            OnEndingResolved?.Invoke(outcome);
        }

        public static string FormatClock(float seconds)
        {
            int total = Mathf.Max(0, Mathf.CeilToInt(seconds));
            int mins = total / 60;
            int secs = total % 60;
            return mins.ToString("00") + ":" + secs.ToString("00");
        }
    }
}
