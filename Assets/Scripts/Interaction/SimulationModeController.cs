using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace Polymulator
{
    public enum SimulationMode
    {
        Grid = 0,
        Freeform = 1
    }

    /// <summary>
    /// Owns the fixed placement mode for the active chamber, the Sandbox Creative profile
    /// (Telekinesis in Freeform), and the per-chamber ability allowlists.
    /// </summary>
    public sealed class SimulationModeController : MonoBehaviour
    {
        public static SimulationModeController Instance { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStaticState()
        {
            Instance = null;
        }

        [Header("Placement Mode (Fixed Per Chamber)")]
        [SerializeField] private ChamberPlacementMode placementMode = ChamberPlacementMode.Freeform;
        [SerializeField] private bool allowModeSwitch;
        [SerializeField] private bool isSandboxChamber;
        [SerializeField] private SandboxToolProfile sandboxProfile = SandboxToolProfile.None;
        [Tooltip("When enabled in the Editor, uses the Inspector placement/ability settings below instead of loading from LevelInfo.")]
        [SerializeField] private bool overrideLevelAsset = false;

        [Header("Ability Allowlist & Overrides")]
        [SerializeField] private bool allowRotation = true;
        [SerializeField] private bool allowThrowInGrid;
        [SerializeField] private bool allowPartition;
        [SerializeField] private bool allowFusion;

        [Header("References")]
        public ObjectCarryController carryController;
        public TelekinesisController telekinesisController;
        public ObjectInteractor interactor;
        public PartitionFusionController partitionFusionController;

        private bool prevTabPressed;
        private float lastLockedModeNoticeAt = -10f;

        public ChamberPlacementMode PlacementMode => placementMode;
        public SimulationMode CurrentMode => IsGridMode ? SimulationMode.Grid : SimulationMode.Freeform;
        public bool IsGridMode => placementMode == ChamberPlacementMode.Grid;
        public bool IsFreeformMode => placementMode == ChamberPlacementMode.Freeform;
        public bool AllowModeSwitch => allowModeSwitch;
        public bool IsSandboxChamber => isSandboxChamber;
        public SandboxToolProfile SandboxProfile => isSandboxChamber ? sandboxProfile : SandboxToolProfile.None;
        public bool IsCreativeSandbox => isSandboxChamber && sandboxProfile == SandboxToolProfile.Creative;

        // Compatibility aliases for visual systems (Grid = Sapphire + grid visible, Freeform = Mauve + smooth floor).
        public bool IsLimited => IsGridMode;
        public bool IsFlexible => IsFreeformMode;

        public bool CanUseRotation => IsCreativeSandbox || allowRotation;
        public bool CanUseThrow => IsFreeformMode || allowThrowInGrid;
        public bool CanUseTelekinesis => IsCreativeSandbox && IsFreeformMode;
        public bool CanUsePartition => IsCreativeSandbox || allowPartition || SimulationProgress.IsDemoUnlocked;
        public bool CanUseFusion => IsCreativeSandbox || allowFusion || SimulationProgress.IsDemoUnlocked;

        public Color ModeColor => IsGridMode ? PaletteSettings.ModeLimited : PaletteSettings.ModeFlexible;

        public string ModeLabel => L.T(IsGridMode ? "ui.mode.grid" : "ui.mode.freeform");
        public string ModeBadgeLabel => IsCreativeSandbox
            ? L.T("ui.mode.creative_badge", ModeLabel)
            : ModeLabel;
        public string ModeSummary => IsCreativeSandbox
            ? L.T("ui.mode.creative_summary")
            : L.T(IsGridMode ? "ui.mode.grid_summary" : "ui.mode.freeform_summary");

        public event Action<SimulationMode> OnModeChanged;
        public event Action<string, Color> OnStatusBanner;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(this);
                return;
            }
            Instance = this;

            if (carryController == null) carryController = GetComponent<ObjectCarryController>();
            if (telekinesisController == null) telekinesisController = GetComponent<TelekinesisController>();
            if (interactor == null) interactor = GetComponent<ObjectInteractor>();
            if (partitionFusionController == null)
            {
                partitionFusionController = GetComponent<PartitionFusionController>();
                if (partitionFusionController == null)
                    partitionFusionController = gameObject.AddComponent<PartitionFusionController>();
            }

            ApplyChamberConfiguration();
        }

        private void ApplyChamberConfiguration()
        {
            string sceneName = SceneManager.GetActiveScene().name;
            LevelInfo info = Resources.Load<LevelInfo>("Levels/" + sceneName);

            if (!overrideLevelAsset && info != null)
            {
                placementMode = info.PlacementMode;
                allowModeSwitch = info.AllowModeSwitch;
                isSandboxChamber = info.IsSandboxChamber;
                sandboxProfile = info.SandboxProfile;
                allowRotation = info.AllowRotation;
                allowThrowInGrid = info.AllowThrowInGrid;
                allowPartition = info.AllowPartition;
                allowFusion = info.AllowFusion;
            }
            else if (!overrideLevelAsset && SimulationProgress.IsSandboxScene(sceneName))
            {
                placementMode = ChamberPlacementMode.Freeform;
                allowModeSwitch = false;
                isSandboxChamber = true;
                sandboxProfile = SandboxToolProfile.Creative;
                allowRotation = true;
                allowThrowInGrid = true;
                allowPartition = true;
                allowFusion = true;
            }

            if (!isSandboxChamber)
                sandboxProfile = SandboxToolProfile.None;
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        private void Update()
        {
            if (Time.timeScale <= 0f || SimulationInputLock.IsGameplayBlocked)
            {
                prevTabPressed = false;
                return;
            }
            Keyboard keyboard = Keyboard.current;
            if (keyboard == null) return;

            bool tabDown = keyboard.tabKey.isPressed;
            if (keyboard.tabKey.wasPressedThisFrame || (tabDown && !prevTabPressed))
                HandleModeSwitchAttempt();
            prevTabPressed = tabDown;

            if (keyboard.digit1Key.wasPressedThisFrame)
                TriggerPartitionHook();
            if (keyboard.digit2Key.wasPressedThisFrame)
                TriggerFusionHook();
            if (keyboard.digit3Key.wasPressedThisFrame)
                TriggerCycleCutAxisHook();
        }

        private void HandleModeSwitchAttempt()
        {
            // Never interrupt an active Fusion staging UI or mid-animation Partition/Fusion coroutine.
            if (partitionFusionController != null &&
                (partitionFusionController.IsFusionStaging || partitionFusionController.IsTransitioning))
            {
                return;
            }

            if (!allowModeSwitch)
            {
                if (Time.unscaledTime - lastLockedModeNoticeAt < 0.8f) return;
                lastLockedModeNoticeAt = Time.unscaledTime;
                SimulationAudio.PlayAnchorReject(transform.position);
                OnStatusBanner?.Invoke(L.T("ui.mode.fixed_probe", ModeLabel), PaletteSettings.Peach);
                return;
            }

            SetPlacementMode(IsGridMode ? ChamberPlacementMode.Freeform : ChamberPlacementMode.Grid);
        }

        public void SetPlacementMode(ChamberPlacementMode nextMode)
        {
            if (!allowModeSwitch || placementMode == nextMode) return;

            if (partitionFusionController != null && partitionFusionController.IsTransitioning)
                return;

            if (partitionFusionController != null && partitionFusionController.IsFusionStaging)
                partitionFusionController.CancelFusionStage(silent: true);

            placementMode = nextMode;

            // Release Telekinesis cleanly if entering Grid mode; keep direct-carried objects seamlessly.
            if (!CanUseTelekinesis && telekinesisController != null && telekinesisController.HasTether)
                telekinesisController.Release(false);

            carryController?.OnPlacementModeChanged(IsGridMode);

            Color tint = ModeColor;
            SimulationAudio.PlayModeSwitch(IsFreeformMode);
            SimulationVFX.Ring(transform.position, tint, 1.85f, 0.42f);
            SimulationVFX.Burst(transform.position + Vector3.up * GridSettings.ToWorld(0.6f), tint, 16, 2.2f);
            SimulationVisualBridge.TriggerFloorRipple(transform.position, tint, 4.8f, 0.95f, 0.58f);
            RectVisualRig.NotifyActionStretch(transform, 0.14f);

            OnModeChanged?.Invoke(CurrentMode);
            OnStatusBanner?.Invoke(L.T("ui.mode.active", ModeBadgeLabel), tint);
        }

        public void NotifyBanner(string message, Color color)
        {
            OnStatusBanner?.Invoke(message, color);
        }

        /// <summary>Executes Partition [1] when unlocked in this chamber or Sandbox Creative profile.</summary>
        public void TriggerPartitionHook()
        {
            if (partitionFusionController != null && partitionFusionController.IsFusionStaging)
                return;
            if (!CanUsePartition)
            {
                OnStatusBanner?.Invoke(L.T("ui.mode.partition_locked"), PaletteSettings.Peach);
                return;
            }
            partitionFusionController?.TryPartition();
        }

        /// <summary>Executes Fusion [2] (enters/confirms interactive Fusing Stage) when unlocked.</summary>
        public void TriggerFusionHook()
        {
            if (partitionFusionController != null && partitionFusionController.ConsumedCancelOrConfirmThisFrame)
                return;
            if (!CanUseFusion)
            {
                OnStatusBanner?.Invoke(L.T("ui.mode.fusion_locked"), PaletteSettings.Green);
                return;
            }
            partitionFusionController?.TryFusion();
        }

        /// <summary>Cycles Partition cut-plane orientation ([3]), or Fusion attachment side while staging.</summary>
        public void TriggerCycleCutAxisHook()
        {
            if (partitionFusionController != null && partitionFusionController.IsFusionStaging)
            {
                partitionFusionController.CycleFusionSide(1);
                return;
            }
            if (!CanUsePartition)
            {
                OnStatusBanner?.Invoke(L.T("ui.mode.partition_locked"), PaletteSettings.Peach);
                return;
            }
            partitionFusionController?.CycleCutAxis();
        }
    }
}
