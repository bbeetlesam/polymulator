using UnityEngine;

namespace Polymulator
{
    /// <summary>
    /// Centralized gameplay input lock shared across movement, camera orbit/zoom,
    /// object interaction, telekinesis, mode switching, partition/fusion, and blueprint controls.
    /// </summary>
    public static class SimulationInputLock
    {
        private static bool introLocked;
        private static bool levelCompleted;

        public static bool IsIntroLocked => introLocked;
        public static bool IsLevelCompleted => levelCompleted;
        public static bool IsGameplayBlocked => introLocked || levelCompleted;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStaticState()
        {
            introLocked = false;
            levelCompleted = false;
        }

        public static void SetIntroLocked(bool locked)
        {
            introLocked = locked;
        }

        public static void SetLevelCompleted(bool completed)
        {
            levelCompleted = completed;
        }
    }
}
