using UnityEngine;

namespace Polymulator
{
    public enum ChamberPlacementMode
    {
        Freeform = 0,
        Grid = 1
    }

    public enum SandboxToolProfile
    {
        None = 0,
        Creative = 1
    }

    /// <summary>
    /// Per-level metadata, fixed placement mode, ability allowlist, runtime reserve,
    /// and canonical SIM narrative beats stored in Assets/Resources/Levels/Level{c}.{l}.asset.
    /// </summary>
    [CreateAssetMenu(fileName = "LevelInfo", menuName = "POLYMULATOR/Level Info")]
    public sealed class LevelInfo : ScriptableObject
    {
        [System.Serializable]
        public struct StoryLine
        {
            public string speaker;
            public string text;
        }
        public enum ObjectiveFamily
        {
            Placement = 0,
            Access = 1,
            LoadBalance = 2,
            Alignment = 3,
            Crossing = 4,
            Stabilise = 5,
            Decompose = 6,
            Recombine = 7
        }
        public enum AuditEmphasis
        {
            Efficiency = 0,
            Orientation = 1,
            ObjectiveCoverage = 2,
            ModeRules = 3
        }
        [System.Serializable]
        public struct SubObjective
        {
            public string id;
            public ObjectiveFamily family;
            public string description;
            public bool required;
        }
        [System.Serializable]
        public struct ObjectiveDependency
        {
            public string objectiveId;
            public string[] prerequisites;
        }
        [System.Serializable]
        public struct StatePredicate
        {
            public string id;
            public bool checkAtClearTime;
            public float maintainSeconds;
        }
        [System.Serializable]
        public struct ClearCondition
        {
            public string[] requiredObjectiveIds;
            public StatePredicate[] simultaneousStates;
        }
        [System.Serializable]
        public struct ModeOverride
        {
            public string id;
            public bool enabled;
        }

        [Header("Identity")]
        [SerializeField] private string levelTitle = string.Empty;
        [SerializeField] private string chapterSubtitle = "CHAPTER";
        [SerializeField] private string districtLabel = "TEST CHAMBER";
        [SerializeField, Min(1)] private int parActions = 8;

        [Header("Placement Mode & Sandbox Profile (Fixed Per Chamber)")]
        [Tooltip("Placement regime fixed for this chamber. Campaign chambers never switch mode at runtime.")]
        [SerializeField] private ChamberPlacementMode chamberMode = ChamberPlacementMode.Freeform;
        [SerializeField] private bool isSandboxChamber;
        [Tooltip("Creative is valid only in Sandbox chambers; enables full toolset including Telekinesis.")]
        [SerializeField] private SandboxToolProfile sandboxProfile = SandboxToolProfile.None;
        [SerializeField] private bool isTutorialChamber;
        [Tooltip("Off for every certification chamber; the legacy [TAB] input only reports the fixed rule.")]
        [SerializeField] private bool allowModeSwitch;

        [Header("Ability Allowlist & Overrides")]
        [SerializeField] private bool allowRotation = true;
        [Tooltip("Grid disables Throw by default. Opt in per chamber; landing still snaps X/Z to grid cells.")]
        [SerializeField] private bool allowThrowInGrid;
        [SerializeField] private bool allowPartition;
        [SerializeField] private bool allowFusion;

        [Header("Objective & Runtime Reserve")]
        [SerializeField] private bool requireFacingAngle;
        [SerializeField] private float requiredFacingYaw;
        [SerializeField] private bool triggerGlitchOnClear;
        [SerializeField] private bool playChimeOnClear;
        [Tooltip("Final narrative chamber only. Enables the top-right SYSTEM power-loss countdown.")]
        [SerializeField] private bool enableRuntimeReserve;
        [SerializeField, Min(10f)] private float runtimeReserveSeconds = 90f;

        [Header("Authored Objectives & Clear Condition")]
        [SerializeField] private SubObjective[] objectives = System.Array.Empty<SubObjective>();
        [SerializeField] private ObjectiveDependency[] objectiveDependencies = System.Array.Empty<ObjectiveDependency>();
        [SerializeField] private ClearCondition clearCondition;
        [SerializeField] private AuditEmphasis auditEmphasis = AuditEmphasis.Efficiency;
        [SerializeField] private ModeOverride[] modeOverrides = System.Array.Empty<ModeOverride>();
        [SerializeField] private float[] reserveNotificationThresholds = { 45f, 20f, 10f };

        [Header("Canonical SIM Narrative & Hints")]
        [SerializeField] private StoryLine[] openingDialogue = System.Array.Empty<StoryLine>();
        [SerializeField] private StoryLine[] clearDialogue = System.Array.Empty<StoryLine>();
        [SerializeField] private string[] hints = System.Array.Empty<string>();

        private string Key(string suffix) => LocalizationKeys.Level(name, suffix);

        public string Title => L.TOr(Key("title"), levelTitle);
        public string ChapterSubtitle => L.TOr(Key("chapter_subtitle"), chapterSubtitle);
        public string DistrictLabel => L.TOr(Key("district_label"), districtLabel);
        public int ParActions => Mathf.Max(1, parActions);
        public ChamberPlacementMode PlacementMode => chamberMode;
        public bool IsSandboxChamber => isSandboxChamber;
        public SandboxToolProfile SandboxProfile => isSandboxChamber ? sandboxProfile : SandboxToolProfile.None;
        public bool IsTutorialChamber => isTutorialChamber;
        public bool AllowModeSwitch => allowModeSwitch;
        public bool AllowRotation => allowRotation;
        public bool AllowThrowInGrid => allowThrowInGrid;
        public bool AllowPartition => allowPartition;
        public bool AllowFusion => allowFusion;
        public bool RequireFacingAngle => requireFacingAngle;
        public float RequiredFacingYaw => requiredFacingYaw;
        public bool TriggerGlitchOnClear => triggerGlitchOnClear;
        public bool PlayChimeOnClear => playChimeOnClear;
        public bool EnableRuntimeReserve => enableRuntimeReserve;
        public float RuntimeReserveSeconds => Mathf.Max(10f, runtimeReserveSeconds);
        public SubObjective[] Objectives => objectives ?? System.Array.Empty<SubObjective>();
        public ObjectiveDependency[] ObjectiveDependencies => objectiveDependencies ?? System.Array.Empty<ObjectiveDependency>();
        public ClearCondition Clear => clearCondition;
        public AuditEmphasis AuditEmphasis => auditEmphasis;
        public ModeOverride[] ModeOverrides => modeOverrides ?? System.Array.Empty<ModeOverride>();
        public float[] ReserveNotificationThresholds => reserveNotificationThresholds ?? new[] { 45f, 20f, 10f };
        public StoryLine[] OpeningDialogue => LocalizeLines(openingDialogue, "openingDialogue");
        public StoryLine[] ClearDialogue => LocalizeLines(clearDialogue, "clearDialogue");
        public string[] Hints => LocalizeHints(hints);

        private StoryLine[] LocalizeLines(StoryLine[] source, string group)
        {
            if (source == null || source.Length == 0) return System.Array.Empty<StoryLine>();
            var result = new StoryLine[source.Length];
            for (int i = 0; i < source.Length; i++)
            {
                result[i] = source[i];
                result[i].text = L.TOr(Key(group + "." + i + ".text"), source[i].text);
            }
            return result;
        }

        private string[] LocalizeHints(string[] source)
        {
            if (source == null || source.Length == 0) return System.Array.Empty<string>();
            var result = new string[source.Length];
            for (int i = 0; i < source.Length; i++)
                result[i] = L.TOr(Key("hints." + i), source[i]);
            return result;
        }

        public void Configure(
            string title,
            string chapterSub,
            string district,
            int par,
            bool requireAngle,
            float targetYaw,
            bool glitchClear,
            bool chimeClear,
            StoryLine[] opening,
            StoryLine[] clear,
            string[] simHints,
            ChamberPlacementMode mode = ChamberPlacementMode.Freeform,
            bool canUsePartition = false,
            bool canUseFusion = false,
            bool canUseRotation = true,
            bool throwInGrid = false,
            bool sandbox = false,
            SandboxToolProfile profile = SandboxToolProfile.None,
            bool tutorial = false,
            bool hasRuntimeReserve = false,
            float reserveSeconds = 90f,
            bool allowSwitch = false,
            SubObjective[] authObjectives = null,
            ObjectiveDependency[] objectiveDeps = null,
            ClearCondition clearRule = default,
            AuditEmphasis emphasis = AuditEmphasis.Efficiency,
            ModeOverride[] overrides = null,
            float[] reserveThresholds = null)
        {
            levelTitle = title;
            chapterSubtitle = chapterSub;
            districtLabel = district;
            parActions = Mathf.Max(1, par);
            chamberMode = mode;
            isSandboxChamber = sandbox;
            sandboxProfile = sandbox ? profile : SandboxToolProfile.None;
            isTutorialChamber = tutorial;
            allowModeSwitch = allowSwitch;
            allowRotation = canUseRotation;
            allowThrowInGrid = throwInGrid;
            allowPartition = canUsePartition;
            allowFusion = canUseFusion;
            requireFacingAngle = requireAngle;
            requiredFacingYaw = targetYaw;
            triggerGlitchOnClear = glitchClear;
            playChimeOnClear = chimeClear;
            enableRuntimeReserve = hasRuntimeReserve;
            runtimeReserveSeconds = Mathf.Max(10f, reserveSeconds);
            objectives = authObjectives ?? System.Array.Empty<SubObjective>();
            objectiveDependencies = objectiveDeps ?? System.Array.Empty<ObjectiveDependency>();
            clearCondition = clearRule;
            auditEmphasis = emphasis;
            modeOverrides = overrides ?? System.Array.Empty<ModeOverride>();
            reserveNotificationThresholds = reserveThresholds ?? new[] { 45f, 20f, 10f };
            openingDialogue = opening ?? System.Array.Empty<StoryLine>();
            clearDialogue = clear ?? System.Array.Empty<StoryLine>();
            hints = simHints ?? System.Array.Empty<string>();
        }
    }
}
