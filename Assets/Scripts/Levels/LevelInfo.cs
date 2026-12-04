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
        public bool PlayPianoOnClear => playChimeOnClear;
        public bool EnableRuntimeReserve => enableRuntimeReserve;
        public float RuntimeReserveSeconds => Mathf.Max(10f, runtimeReserveSeconds);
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
            bool allowSwitch = false)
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
            openingDialogue = opening ?? System.Array.Empty<StoryLine>();
            clearDialogue = clear ?? System.Array.Empty<StoryLine>();
            hints = simHints ?? System.Array.Empty<string>();
        }
    }
}
