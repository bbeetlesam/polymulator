using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

namespace Polymulator
{
    /// <summary>
    /// Catppuccin Mocha UI Toolkit HUD controller implementing fixed placement mode badges,
    /// Scan target readouts, read-only per-session Activity Log [L], canonical SIM/SYSTEM/TELEMETRY
    /// feed, mandatory Audit clear modal, and final-chamber Runtime Reserve endings.
    /// </summary>
    [RequireComponent(typeof(UIDocument))]
    public sealed class SimulationHUDController : MonoBehaviour
    {
        [Header("References")]
        public SimulationModeController modeController;
        public ObjectInteractor interactor;
        public ObjectCarryController carryController;
        public TelekinesisController telekinesisController;
        public WeightedPressurePlate pressurePlate;
        public AnchorSocketObjective anchorObjective;
        public SpatialBlueprintVisualizer blueprintVisualizer;

        private UIDocument uiDocument;
        private VisualElement boundVisualRoot;
        private VisualElement hudRoot;
        private static int interactiveHoverCount;

        public static bool IsPointerOverInteractiveUI => interactiveHoverCount > 0;

        private Label modeBadgeLabel;
        private Label creativeBadgeLabel;
        private Label objectiveLabel;
        private Label objectiveDetailLabel;

        private VisualElement reserveNotice;
        private Label reserveSourceLabel;
        private Label reserveClockLabel;
        private Label reserveMessageLabel;
        private ChamberRuntimeReserveController reserveController;
        private ChamberObjectiveTracker objectiveTracker;
        private bool falseInstructionArmed;
        private Transform falseInstructionRelay;
        private int lastDisplayedReserveSecond = -1;

        private VisualElement chamberOverlay;
        private VisualElement modalCard;
        private VisualElement modalMetrics;
        private Label modalTitle;
        private Label modalSubtitle;
        private VisualElement modalRank;
        private readonly UiVectorIcon[] modalRankStars = new UiVectorIcon[3];
        private Label modalRankTag;
        private Label metricTranslations;
        private Label metricRotations;
        private Label metricTethers;
        private Label metricAuditContext;
        private VisualElement tutorialAudit;
        private Label tutorialAuditMove;
        private Label tutorialAuditPickup;
        private Label tutorialAuditPlace;
        private int pickupCount;
        private int placeCount;
        private int partitionCount;
        private int fusionCount;
        private bool tutorialMovementConfirmed;
        private bool tutorialRectTracked;
        private Vector3 lastTutorialRectPosition;
        private VisualElement pauseSettingsPanel;
        private Slider pauseSliderVolume;
        private Label pauseValVolume;
        private Slider pauseSliderSensitivity;
        private Label pauseValSensitivity;
        private Toggle pauseToggleReduce;
        private Button btnNext;
        private Button btnResume;
        private Button btnPauseSettings;
        private Button btnReplay;
        private Button btnMainMenu;

        private VisualElement storyFeed;
        private Label storySpeakerLabel;
        private Label storyProgressLabel;
        private Label storyTextLabel;

        private VisualElement fusionStageBar;
        private Label fusionStageTitle;
        private Label fusionStageHint;

        private VisualElement targetCard;
        private Label targetNameLabel;
        private Label targetMetaLabel;
        private Label targetRotationLabel;
        private Label targetFragilityLabel;

        private VisualElement statusToast;
        private Label statusToastLabel;

        private VisualElement sessionLogPanel;
        private Label sessionLogStartLabel;
        private ScrollView sessionLogScroll;
        private VisualElement sessionLogList;
        private VisualElement sessionLogEmpty;
        private Button btnLogs;
        private SessionActivityLog sessionLog;
        private bool sessionLogOpen;

        private readonly List<Button> visibleModalButtons = new List<Button>(5);
        private int focusedModalIndex;

        private VisualElement controlsCard;
        private VisualElement slotPartition;
        private VisualElement slotFusion;
        private PartitionFusionController partitionFusionController;
        private VisualElement endingEpilogueBox;
        private Label endingSummaryLabel;
        private Label endingPara1;
        private Label endingPara2;
        private Label endingPara3;
        private Label endingPara4;
        private Label endingPara5;

        private VisualElement slotSpecial;
        private UiVectorIcon iconSpecial;
        private UiVectorIcon iconRotasi;
        private UiVectorIcon iconTranslasi;
        private UiVectorIcon iconElevasi;
        private UiVectorIcon iconPartition;
        private UiVectorIcon iconFusion;
        private Label titleSpecial;

        private bool controlsExpanded;
        private float toastTimer;
        private bool isPaused;
        private bool pauseSettingsOpen;
        private bool chamberCompleted;
        private float clearOverlayDelay = -1f;
        private string levelDisplayName = string.Empty;
        private string levelNumberLabel = "1.1";
        private string nextSceneName = string.Empty;
        private LevelInfo activeLevelInfo;
        private WeightedPressurePlate[] allPlates;
        private readonly List<(WeightedPressurePlate plate, System.Action<bool> handler)> plateSubscriptions =
            new List<(WeightedPressurePlate, System.Action<bool>)>(8);
        private EnergyBarrier[] allBarriers;
        private EnergyBridge[] allBridges;
        private int lastPlateMassSignature = -1;
        private bool lastTargetVisible;
        private string lastTargetName = string.Empty;
        private string lastTargetWeight = string.Empty;
        private string lastTargetRotation = string.Empty;
        private string lastTargetFragility = string.Empty;
        private int lastClearStars = 1;
        private readonly Queue<LevelInfo.StoryLine> storyQueue = new Queue<LevelInfo.StoryLine>();
        private float storyHoldTimer;
        private bool storyShowing;
        private bool storyTyping;
        private string currentSpeakerRaw = "SIM";
        private string currentFullLine = string.Empty;
        private int currentTypedChars;
        private float nextTypeCharAt;
        private int translationCount;
        private int rotationCount;
        private int throwOrTetherCount;
        private int brokenPropCount;
        private bool hasShownBlueprintConcept;
        private int hintStep;
        private bool openingBannerDispatched;

        private void Awake()
        {
            Time.timeScale = 1f;
            SimulationInputLock.SetLevelCompleted(false);
            EnsureEventSystem();
            uiDocument = GetComponent<UIDocument>();
            sessionLog = new SessionActivityLog();
            ResolveReferences();
            ResolveLevelMetadata();
            ConfigureRuntimeReserveIfNeeded();
        }

        private static void EnsureEventSystem()
        {
            EventSystem es = Object.FindAnyObjectByType<EventSystem>();
            if (es == null)
            {
                GameObject esGo = new GameObject("EventSystem");
                es = esGo.AddComponent<EventSystem>();
            }
            StandaloneInputModule legacy = es.GetComponent<StandaloneInputModule>();
            if (legacy != null) Destroy(legacy);
            if (es.GetComponent<InputSystemUIInputModule>() == null)
                es.gameObject.AddComponent<InputSystemUIInputModule>();
        }

        private void Start()
        {
            BindVisualTree();
            RefreshModeVisuals();
            RefreshObjectiveText();
            RefreshFusionStageBar();
            RefreshTargetAndPrompt(true);
            RecordSessionStartEntries();

            if (!SimulationInputLock.IsIntroLocked)
                DispatchOpeningBannerAndDialogue();
        }

        private void RecordSessionStartEntries()
        {
            if (sessionLog == null) return;
            string sceneName = SceneManager.GetActiveScene().name;
            sessionLog.Append(SessionLogTag.Sys, "log.sys.session_started", sceneName);

            string modeName = modeController != null ? modeController.ModeLabel : L.T("ui.mode.freeform");
            sessionLog.Append(SessionLogTag.Sys, "log.sys.mode_assigned", modeName);
            if (modeController != null && modeController.IsCreativeSandbox)
                sessionLog.Append(SessionLogTag.Sys, "log.sys.creative_profile");

            // Predefined, non-blocking technical diagnostic per MECHANICS.md section 8.7.
            sessionLog.Append(SessionLogTag.War, "log.war.render_sync");
        }

        private void DispatchOpeningBannerAndDialogue()
        {
            if (openingBannerDispatched || chamberCompleted) return;
            openingBannerDispatched = true;

            string modeAnnouncement = modeController != null && modeController.IsGridMode
                ? L.T("ui.hud.mode.grid_announcement")
                : L.T("ui.hud.mode.freeform_announcement");
            HandleStatusBanner(modeAnnouncement, modeController != null ? modeController.ModeColor : PaletteSettings.Sapphire);

            if (activeLevelInfo != null && activeLevelInfo.OpeningDialogue != null && activeLevelInfo.OpeningDialogue.Length > 0)
                EnqueueStoryLines(activeLevelInfo.OpeningDialogue);
        }

        private void ResolveLevelMetadata()
        {
            string sceneName = SceneManager.GetActiveScene().name;
            if (sceneName.StartsWith("Level") && sceneName.Length > 5)
                levelNumberLabel = sceneName.Substring(5);

            nextSceneName = SimulationProgress.GetNextSceneName(sceneName);
            activeLevelInfo = Resources.Load<LevelInfo>("Levels/" + sceneName);
            objectiveTracker = new ChamberObjectiveTracker(activeLevelInfo);
            objectiveTracker.OnObjectiveRejected += HandleObjectiveRejected;
            if (activeLevelInfo != null && !string.IsNullOrEmpty(activeLevelInfo.Title))
                levelDisplayName = activeLevelInfo.Title;
            else
                levelDisplayName = L.T("ui.hud.default_level");
        }

        private void ConfigureRuntimeReserveIfNeeded()
        {
            bool enableReserve = activeLevelInfo != null && activeLevelInfo.EnableRuntimeReserve;
            if (!enableReserve) return;

            reserveController = Object.FindAnyObjectByType<ChamberRuntimeReserveController>();
            if (reserveController == null)
                reserveController = gameObject.AddComponent<ChamberRuntimeReserveController>();

            reserveController.Configure(activeLevelInfo.RuntimeReserveSeconds);
        }

        private void OnEnable()
        {
            ResolveReferences();
            BindVisualTree();
            SubscribeEvents();
            RefreshModeVisuals();
            RefreshObjectiveText();
            RefreshFusionStageBar();
            RefreshTargetAndPrompt(true);
            RebuildSessionLogView();
        }

        private void OnDisable()
        {
            UnsubscribeEvents();
            interactiveHoverCount = 0;
            SimulationInputLock.SetLevelCompleted(false);
            if (isPaused)
            {
                isPaused = false;
                Time.timeScale = 1f;
            }
        }

        private void ResolveReferences()
        {
            if (modeController == null) modeController = Object.FindAnyObjectByType<SimulationModeController>();
            if (interactor == null) interactor = Object.FindAnyObjectByType<ObjectInteractor>();
            if (carryController == null) carryController = Object.FindAnyObjectByType<ObjectCarryController>();
            if (telekinesisController == null) telekinesisController = Object.FindAnyObjectByType<TelekinesisController>();
            if (pressurePlate == null) pressurePlate = Object.FindAnyObjectByType<WeightedPressurePlate>();

            allPlates = Object.FindObjectsByType<WeightedPressurePlate>(FindObjectsInactive.Exclude);
            if (allPlates != null && allPlates.Length > 1)
            {
                System.Array.Sort(allPlates, (a, b) =>
                {
                    if (a == null && b == null) return 0;
                    if (a == null) return 1;
                    if (b == null) return -1;
                    int xCmp = a.transform.position.x.CompareTo(b.transform.position.x);
                    return xCmp != 0 ? xCmp : string.CompareOrdinal(a.gameObject.name, b.gameObject.name);
                });
            }
            allBarriers = Object.FindObjectsByType<EnergyBarrier>(FindObjectsInactive.Exclude);
            allBridges = Object.FindObjectsByType<EnergyBridge>(FindObjectsInactive.Exclude);

            if (anchorObjective == null) anchorObjective = Object.FindAnyObjectByType<AnchorSocketObjective>();
            if (blueprintVisualizer == null) blueprintVisualizer = Object.FindAnyObjectByType<SpatialBlueprintVisualizer>();
            if (partitionFusionController == null) partitionFusionController = Object.FindAnyObjectByType<PartitionFusionController>();
            if (reserveController == null) reserveController = Object.FindAnyObjectByType<ChamberRuntimeReserveController>();
            SimulationSettings.ApplyAudioVolume();
        }

        private void BindVisualTree()
        {
            if (uiDocument == null) uiDocument = GetComponent<UIDocument>();
            if (uiDocument == null || uiDocument.rootVisualElement == null) return;
            VisualElement root = uiDocument.rootVisualElement;
            if (boundVisualRoot == root) return;
            boundVisualRoot = root;
            hudRoot = root.Q<VisualElement>("hud-root");
            ApplyReduceMotionClass();

            modeBadgeLabel = root.Q<Label>("mode-badge-label");
            creativeBadgeLabel = root.Q<Label>("creative-badge-label");
            objectiveLabel = root.Q<Label>("objective-label");
            objectiveDetailLabel = root.Q<Label>("objective-detail-label");

            reserveNotice = root.Q<VisualElement>("reserve-notice");
            reserveSourceLabel = root.Q<Label>("reserve-source-label");
            reserveClockLabel = root.Q<Label>("reserve-clock-label");
            reserveMessageLabel = root.Q<Label>("reserve-message-label");

            chamberOverlay = root.Q<VisualElement>("chamber-overlay");
            modalCard = root.Q<VisualElement>("modal-card");
            modalMetrics = root.Q<VisualElement>("modal-metrics");
            modalTitle = modalCard?.Q<Label>("panel-title");
            modalSubtitle = modalCard?.Q<Label>("panel-subtitle");
            modalRank = root.Q<VisualElement>("modal-rank-label");
            for (int i = 0; i < modalRankStars.Length; i++) modalRankStars[i] = root.Q<UiVectorIcon>("modal-star-" + i);
            modalRankTag = root.Q<Label>("modal-rank-tag");
            endingEpilogueBox = root.Q<VisualElement>("ending-epilogue-box");
            endingSummaryLabel = root.Q<Label>("ending-summary-label");
            endingPara1 = root.Q<Label>("ending-epilogue-p1");
            endingPara2 = root.Q<Label>("ending-epilogue-p2");
            endingPara3 = root.Q<Label>("ending-epilogue-p3");
            endingPara4 = root.Q<Label>("ending-epilogue-p4");
            endingPara5 = root.Q<Label>("ending-epilogue-p5");
            metricTranslations = root.Q<Label>("metric-translations");
            metricRotations = root.Q<Label>("metric-rotations");
            metricTethers = root.Q<Label>("metric-tethers");
            metricAuditContext = root.Q<Label>("metric-audit-context");
            tutorialAudit = root.Q<VisualElement>("tutorial-audit");
            tutorialAuditMove = root.Q<Label>("tutorial-audit-move");
            tutorialAuditPickup = root.Q<Label>("tutorial-audit-pickup");
            tutorialAuditPlace = root.Q<Label>("tutorial-audit-place");
            pauseSettingsPanel = root.Q<VisualElement>("pause-settings-panel");
            pauseSliderVolume = root.Q<Slider>("pause-slider-volume");
            pauseValVolume = root.Q<Label>("pause-val-volume");
            pauseSliderSensitivity = root.Q<Slider>("pause-slider-sensitivity");
            pauseValSensitivity = root.Q<Label>("pause-val-sensitivity");
            pauseToggleReduce = root.Q<Toggle>("pause-toggle-reduce");
            btnNext = root.Q<Button>("btn-next");
            btnResume = root.Q<Button>("btn-resume");
            btnPauseSettings = root.Q<Button>("btn-pause-settings");
            btnReplay = root.Q<Button>("btn-replay");
            btnMainMenu = root.Q<Button>("btn-mainmenu");

            storyFeed = root.Q<VisualElement>("story-feed");
            storySpeakerLabel = root.Q<Label>("story-speaker-label");
            storyProgressLabel = root.Q<Label>("story-progress-label");
            storyTextLabel = root.Q<Label>("story-text-label");

            fusionStageBar = root.Q<VisualElement>("fusion-stage-bar");
            fusionStageTitle = root.Q<Label>("fusion-stage-title");
            fusionStageHint = root.Q<Label>("fusion-stage-hint");

            targetCard = root.Q<VisualElement>("target-card");
            targetNameLabel = root.Q<Label>("target-name-label");
            targetMetaLabel = root.Q<Label>("target-meta-label");
            targetRotationLabel = root.Q<Label>("target-rotation-label");
            targetFragilityLabel = root.Q<Label>("target-fragility-label");

            statusToast = root.Q<VisualElement>("status-toast");
            statusToastLabel = root.Q<Label>("status-toast-label");

            sessionLogPanel = root.Q<VisualElement>("session-log-panel");
            sessionLogStartLabel = root.Q<Label>("session-log-start-label");
            sessionLogScroll = root.Q<ScrollView>("session-log-scroll");
            if (sessionLogScroll != null) sessionLogScroll.focusable = false;
            sessionLogList = root.Q<VisualElement>("session-log-list");
            sessionLogEmpty = root.Q<VisualElement>("session-log-empty");
            btnLogs = root.Q<Button>("btn-logs");
            if (btnLogs != null)
            {
                btnLogs.focusable = false;
                btnLogs.clicked += () =>
                {
                    btnLogs.Blur();
                    ToggleSessionLog();
                };
                RegisterInteractiveHover(btnLogs);
            }
            if (sessionLogPanel != null)
                RegisterInteractiveHover(sessionLogPanel);

            controlsCard = root.Q<VisualElement>("controls-card");
            if (controlsCard != null)
            {
                controlsCard.EnableInClassList("controls-card--collapsed", !controlsExpanded);
                controlsCard.RegisterCallback<PointerDownEvent>(evt =>
                {
                    if (evt.button != 0) return;
                    controlsExpanded = !controlsExpanded;
                    controlsCard.EnableInClassList("controls-card--collapsed", !controlsExpanded);
                    SimulationAudio.PlayMenuHover();
                    evt.StopPropagation();
                });
            }

            if (storyFeed != null)
            {
                storyFeed.RegisterCallback<PointerDownEvent>(OnStoryCardClicked);
                RegisterInteractiveHover(storyFeed);
            }
            RegisterInteractiveHover(modalCard);
            RegisterInteractiveHover(controlsCard);

            BindModalButton(btnNext, LoadNextChamber);
            BindModalButton(btnResume, TogglePauseMenu);
            BindModalButton(btnPauseSettings, TogglePauseSettingsPanel);
            BindModalButton(btnReplay, ReplayCurrentChamber);
            BindModalButton(btnMainMenu, HandleReturnToLevelSelectionRequested);

            if (pauseSliderVolume != null) pauseSliderVolume.RegisterValueChangedCallback(evt =>
            {
                SimulationSettings.MasterVolume = evt.newValue / 100f;
                if (pauseValVolume != null) pauseValVolume.text = Mathf.RoundToInt(evt.newValue) + "%";
            });
            if (pauseSliderSensitivity != null) pauseSliderSensitivity.RegisterValueChangedCallback(evt =>
            {
                SimulationSettings.CameraSensitivity = evt.newValue / 100f;
                if (pauseValSensitivity != null) pauseValSensitivity.text = (evt.newValue / 100f).ToString("0.0") + "x";
            });
            if (pauseToggleReduce != null) pauseToggleReduce.RegisterValueChangedCallback(evt =>
            {
                SimulationSettings.ReduceMotion = evt.newValue;
                ApplyReduceMotionClass();
                SimulationAudio.PlayMenuHover();
            });

            if (btnNext != null && !string.IsNullOrEmpty(nextSceneName))
                btnNext.text = L.T("ui.hud.overlay.next_room", nextSceneName.Replace("Level", ""));

            slotSpecial = root.Q<VisualElement>("slot-special");
            slotPartition = root.Q<VisualElement>("slot-partition");
            slotFusion = root.Q<VisualElement>("slot-fusion");
            iconTranslasi = root.Q<UiVectorIcon>("icon-translasi");
            iconElevasi = root.Q<UiVectorIcon>("icon-elevasi");
            iconRotasi = root.Q<UiVectorIcon>("icon-rotasi");
            iconSpecial = root.Q<UiVectorIcon>("icon-special");
            iconPartition = root.Q<UiVectorIcon>("icon-partition");
            iconFusion = root.Q<UiVectorIcon>("icon-fusion");
            titleSpecial = root.Q<Label>("title-special");

            if (iconPartition != null) iconPartition.SetTint(PaletteSettings.Peach);
            if (iconFusion != null) iconFusion.SetTint(PaletteSettings.Subtext1);

            if (sessionLogStartLabel != null && sessionLog != null)
                sessionLogStartLabel.text = L.T("ui.hud.logs.started", sessionLog.FormattedSessionStart);
        }

        private void BindModalButton(Button button, System.Action onClick)
        {
            if (button == null) return;
            button.clicked += onClick;
            button.RegisterCallback<PointerEnterEvent>(_ =>
            {
                int idx = visibleModalButtons.IndexOf(button);
                if (idx >= 0) focusedModalIndex = idx;
                SimulationAudio.PlayMenuHover();
            });
            button.RegisterCallback<FocusInEvent>(_ =>
            {
                int idx = visibleModalButtons.IndexOf(button);
                if (idx >= 0) focusedModalIndex = idx;
            });
        }

        private void ApplyReduceMotionClass()
        {
            if (hudRoot != null)
                hudRoot.EnableInClassList("hud-root--reduce-motion", SimulationSettings.ReduceMotion);
        }

        private void SubscribeEvents()
        {
            if (modeController != null)
            {
                modeController.OnModeChanged += HandleModeChanged;
                modeController.OnStatusBanner += HandleStatusBanner;
            }
            if (carryController != null)
            {
                carryController.OnPickedUp += HandlePickedUp;
                carryController.OnDropped += HandleDropped;
                carryController.OnThrown += HandleThrown;
                carryController.OnRotated += HandleRotated;
            }
            if (telekinesisController != null)
            {
                telekinesisController.OnTetherStarted += HandleTetherStarted;
                telekinesisController.OnTetherReleased += HandleTetherReleased;
            }
            plateSubscriptions.Clear();
            if (allPlates != null && allPlates.Length > 0)
            {
                for (int i = 0; i < allPlates.Length; i++)
                {
                    WeightedPressurePlate p = allPlates[i];
                    if (p == null) continue;
                    System.Action<bool> handler = active => HandlePlateChangedWithSource(p, active);
                    p.OnActivatedChanged += handler;
                    plateSubscriptions.Add((p, handler));
                }
            }
            else if (pressurePlate != null)
            {
                WeightedPressurePlate p = pressurePlate;
                System.Action<bool> handler = active => HandlePlateChangedWithSource(p, active);
                p.OnActivatedChanged += handler;
                plateSubscriptions.Add((p, handler));
            }
            if (allBarriers != null)
            {
                for (int i = 0; i < allBarriers.Length; i++)
                {
                    if (allBarriers[i] != null) allBarriers[i].OnStateChanged += HandleBarrierStateChanged;
                }
            }
            if (allBridges != null)
            {
                for (int i = 0; i < allBridges.Length; i++)
                {
                    if (allBridges[i] != null) allBridges[i].OnStateChanged += HandleBridgeStateChanged;
                }
            }
            if (anchorObjective != null)
            {
                anchorObjective.OnObjectiveCompleted += HandleObjectiveCompleted;
                anchorObjective.OnObjectiveFeedback += HandleStatusBanner;
            }
            if (blueprintVisualizer != null)
                blueprintVisualizer.OnBlueprintToggled += HandleBlueprintToggled;
            if (partitionFusionController != null)
            {
                partitionFusionController.OnPartitionPerformed += HandlePartitionPerformed;
                partitionFusionController.OnFusionPerformed += HandleFusionPerformed;
                partitionFusionController.OnCutAxisModeChanged += HandleCutAxisModeChanged;
                partitionFusionController.OnFusionStagingChanged += HandleFusionStagingChanged;
                partitionFusionController.OnFusionSideChanged += HandleFusionSideChanged;
            }
            if (reserveController != null)
            {
                reserveController.OnReserveNotification += HandleReserveNotification;
                reserveController.OnTakeoverCommandTriggered += HandleTakeoverCommandTriggered;
                reserveController.OnEndingResolved += HandleCanonicalEndingResolved;
            }
            if (sessionLog != null)
                sessionLog.OnEntryAdded += HandleSessionLogEntryAdded;

            InteractableObject.OnIntegrityChanged += HandleObjectIntegrityChanged;
            ChamberSpawnLiftIntro.OnSpawnIntroFinished += HandleSpawnIntroFinished;
        }

        private void UnsubscribeEvents()
        {
            if (modeController != null)
            {
                modeController.OnModeChanged -= HandleModeChanged;
                modeController.OnStatusBanner -= HandleStatusBanner;
            }
            if (carryController != null)
            {
                carryController.OnPickedUp -= HandlePickedUp;
                carryController.OnDropped -= HandleDropped;
                carryController.OnThrown -= HandleThrown;
                carryController.OnRotated -= HandleRotated;
            }
            if (telekinesisController != null)
            {
                telekinesisController.OnTetherStarted -= HandleTetherStarted;
                telekinesisController.OnTetherReleased -= HandleTetherReleased;
            }
            for (int i = 0; i < plateSubscriptions.Count; i++)
            {
                var sub = plateSubscriptions[i];
                if (sub.plate != null) sub.plate.OnActivatedChanged -= sub.handler;
            }
            plateSubscriptions.Clear();
            if (allBarriers != null)
            {
                for (int i = 0; i < allBarriers.Length; i++)
                {
                    if (allBarriers[i] != null) allBarriers[i].OnStateChanged -= HandleBarrierStateChanged;
                }
            }
            if (allBridges != null)
            {
                for (int i = 0; i < allBridges.Length; i++)
                {
                    if (allBridges[i] != null) allBridges[i].OnStateChanged -= HandleBridgeStateChanged;
                }
            }
            if (anchorObjective != null)
            {
                anchorObjective.OnObjectiveCompleted -= HandleObjectiveCompleted;
                anchorObjective.OnObjectiveFeedback -= HandleStatusBanner;
            }
            if (blueprintVisualizer != null)
                blueprintVisualizer.OnBlueprintToggled -= HandleBlueprintToggled;
            if (partitionFusionController != null)
            {
                partitionFusionController.OnPartitionPerformed -= HandlePartitionPerformed;
                partitionFusionController.OnFusionPerformed -= HandleFusionPerformed;
                partitionFusionController.OnCutAxisModeChanged -= HandleCutAxisModeChanged;
                partitionFusionController.OnFusionStagingChanged -= HandleFusionStagingChanged;
                partitionFusionController.OnFusionSideChanged -= HandleFusionSideChanged;
            }
            if (reserveController != null)
            {
                reserveController.OnReserveNotification -= HandleReserveNotification;
                reserveController.OnTakeoverCommandTriggered -= HandleTakeoverCommandTriggered;
                reserveController.OnEndingResolved -= HandleCanonicalEndingResolved;
            }
            if (sessionLog != null)
                sessionLog.OnEntryAdded -= HandleSessionLogEntryAdded;

            InteractableObject.OnIntegrityChanged -= HandleObjectIntegrityChanged;
            ChamberSpawnLiftIntro.OnSpawnIntroFinished -= HandleSpawnIntroFinished;
        }

        private void HandleSpawnIntroFinished()
        {
            DispatchOpeningBannerAndDialogue();
            RefreshTargetAndPrompt(true);
        }

        private void HandlePickedUp(InteractableObject obj)
        {
            pickupCount++;
            if (obj != null) sessionLog?.Append(SessionLogTag.Act, "log.act.pickup", obj.displayName);
            RefreshTargetAndPrompt(true);
        }

        private void HandleDropped(InteractableObject obj)
        {
            translationCount++;
            placeCount++;
            if (obj != null) sessionLog?.Append(SessionLogTag.Act, "log.act.place", obj.displayName);
            RefreshTargetAndPrompt(true);
        }

        private void HandleThrown(InteractableObject obj)
        {
            translationCount++;
            throwOrTetherCount++;
            if (obj != null) sessionLog?.Append(SessionLogTag.Act, "log.act.throw", obj.displayName);
            RefreshTargetAndPrompt(true);
        }

        private void HandleTetherStarted(InteractableObject obj)
        {
            throwOrTetherCount++;
            if (obj != null) sessionLog?.Append(SessionLogTag.Act, "log.act.tether", obj.displayName);
            RefreshTargetAndPrompt(true);
        }

        private void HandleTetherReleased(InteractableObject obj)
        {
            if (obj != null) sessionLog?.Append(SessionLogTag.Act, "log.act.release", obj.displayName);
            RefreshTargetAndPrompt(true);
        }

        private void HandleRotated(InteractableObject obj, float yaw)
        {
            rotationCount++;
            if (obj != null) sessionLog?.Append(SessionLogTag.Act, "log.act.rotate", obj.displayName, Mathf.RoundToInt(Mathf.Repeat(yaw, 360f)));
            RefreshTargetAndPrompt(true);
        }

        private void HandleObjectIntegrityChanged(InteractableObject obj, ObjectIntegrity integrity)
        {
            if (obj == null) return;
            if (integrity == ObjectIntegrity.Broken) brokenPropCount++;
            string key = integrity switch
            {
                ObjectIntegrity.Cracked => "log.set.object_cracked",
                ObjectIntegrity.Broken => "log.set.object_broken",
                _ => "log.set.object_restored"
            };
            sessionLog?.Append(SessionLogTag.Set, key, obj.displayName);
            RefreshTargetAndPrompt(true);
        }

        private void HandleBlueprintToggled(bool active)
        {
            if (!hasShownBlueprintConcept)
            {
                hasShownBlueprintConcept = true;
                HandleStatusBanner(L.T("ui.hud.blueprint.intro"), PaletteSettings.Teal);
            }
            else
            {
                HandleStatusBanner(active ? L.T("ui.hud.blueprint.on") : L.T("ui.hud.blueprint.off"), PaletteSettings.Teal);
            }
        }

        private void HandleModeChanged(SimulationMode mode)
        {
            RefreshModeVisuals();
            RefreshTargetAndPrompt(true);
            string modeName = modeController != null ? modeController.ModeLabel : L.T("ui.mode.freeform");
            sessionLog?.Append(SessionLogTag.Sys, "log.sys.mode_switched", modeName);
        }

        private void HandlePlateChangedWithSource(WeightedPressurePlate plate, bool active)
        {
            if (plate != null)
            {
                string id = plate.gameObject.name;
                objectiveTracker?.SetWorldState(id, active);
                if (active) objectiveTracker?.MarkObjective(id);
                sessionLog?.Append(SessionLogTag.Set,
                    active ? "log.set.plate_on" : "log.set.plate_off",
                    id);
            }
            HandlePlateChanged(active);
            TryAuthoritativeClear();
        }

        private void TryAuthoritativeClear()
        {
            if (chamberCompleted || objectiveTracker == null || !objectiveTracker.HasAuthoredObjectives) return;
            string reason;
            if (objectiveTracker.CanClear(out reason)) HandleObjectiveCompleted();
        }

        private void HandleObjectiveRejected(string id)
        {
            HandleStatusBanner(L.T("ui.hud.objective.dependency_pending", id), PaletteSettings.Peach);
        }

        private void HandlePlateChanged(bool active)
        {
            RefreshObjectiveText();
            if (chamberCompleted) return;
            HandleStatusBanner(
                active ? L.T("ui.hud.plate.active") : L.T("ui.hud.plate.released"),
                active ? PaletteSettings.Green : PaletteSettings.Peach);
        }

        private void HandleBarrierStateChanged(EnergyBarrier barrier, bool open)
        {
            if (barrier == null) return;
            sessionLog?.Append(SessionLogTag.Set,
                open ? "log.set.barrier_open" : "log.set.barrier_closed",
                barrier.gameObject.name);
        }

        private void HandleBridgeStateChanged(EnergyBridge bridge, bool powered)
        {
            if (bridge == null) return;
            sessionLog?.Append(SessionLogTag.Set,
                powered ? "log.set.bridge_on" : "log.set.bridge_off",
                bridge.gameObject.name);
        }

        private void HandleReserveNotification(string message, float remainingSeconds, bool isInitialInterruption)
        {
            if (reserveNotice == null) return;
            reserveNotice.RemoveFromClassList("reserve-notice--hidden");
            if (reserveSourceLabel != null)
            {
                reserveSourceLabel.text = "SYSTEM";
                reserveSourceLabel.EnableInClassList("reserve-source-tag--urgent", remainingSeconds <= 20f);
            }
            if (reserveClockLabel != null)
            {
                reserveClockLabel.text = ChamberRuntimeReserveController.FormatClock(remainingSeconds);
                reserveClockLabel.EnableInClassList("reserve-clock-label--urgent", remainingSeconds <= 20f);
            }
            if (reserveMessageLabel != null)
                reserveMessageLabel.text = message;

            lastDisplayedReserveSecond = Mathf.CeilToInt(remainingSeconds);
            SimulationAudio.PlaySignalGlitch();
            sessionLog?.Append(SessionLogTag.Sys,
                isInitialInterruption ? "log.sys.reserve_interrupted" : "log.sys.reserve_update",
                ChamberRuntimeReserveController.FormatClock(remainingSeconds));
        }

        private void HandleTakeoverCommandTriggered()
        {
            // Canonical post-notification cold SIM tone shift (STORY_BIBLE.md section 10).
            storyQueue.Clear();
            EnqueueStoryLines(new[]
            {
                new LevelInfo.StoryLine { speaker = "SIM", text = L.T("ending.takeover.sim_command") }
            });
            falseInstructionArmed = true;
            falseInstructionRelay = GameObject.Find("BARRIER-FINAL")?.transform;
            HandleStatusBanner(L.T("ending.prompt.follow_instruction"), PaletteSettings.Peach);
        }

        private void EnqueueStoryLines(LevelInfo.StoryLine[] lines)
        {
            int added = 0;
            for (int i = 0; i < lines.Length; i++)
            {
                if (!string.IsNullOrEmpty(lines[i].text))
                {
                    storyQueue.Enqueue(lines[i]);
                    added++;
                }
            }
            if (added <= 0) return;

            if (!storyShowing)
                AdvanceStoryQueue();
            else
                UpdateStoryProgressLabel();
        }

        private void OnStoryCardClicked(PointerDownEvent evt)
        {
            if (storyShowing && evt.button == 0)
            {
                SkipOrAdvanceStory();
                evt.StopPropagation();
            }
        }

        private void SkipOrAdvanceStory()
        {
            if (!storyShowing) return;
            if (storyTyping)
            {
                currentTypedChars = currentFullLine.Length;
                storyTyping = false;
                storyHoldTimer = Mathf.Clamp(2.8f + currentFullLine.Length * 0.042f, 3.2f, 6.2f);
                UpdateStoryProgressLabel();
                RenderStoryTextWithCaret();
                return;
            }
            AdvanceStoryQueue();
        }

        private static string SanitizeCanonicalSpeaker(string raw)
        {
            if (string.IsNullOrWhiteSpace(raw)) return "SIM";
            string upper = raw.Trim().ToUpperInvariant();
            if (upper == "SYSTEM" || upper == "TELEMETRY" || upper == "SIM")
                return upper;
            return "SIM";
        }

        private void AdvanceStoryQueue()
        {
            if (storyFeed == null || storyTextLabel == null) return;
            if (storyQueue.Count == 0)
            {
                storyShowing = false;
                storyTyping = false;
                storyHoldTimer = 0f;
                storyFeed.AddToClassList("story-feed--hidden");
                return;
            }

            LevelInfo.StoryLine next = storyQueue.Dequeue();
            currentSpeakerRaw = SanitizeCanonicalSpeaker(next.speaker);
            currentFullLine = next.text ?? string.Empty;
            bool instantReveal = SimulationSettings.ReduceMotion;
            currentTypedChars = instantReveal ? currentFullLine.Length : 0;
            storyShowing = true;
            storyTyping = !instantReveal;
            nextTypeCharAt = Time.unscaledTime;
            storyHoldTimer = instantReveal
                ? Mathf.Clamp(3.2f + currentFullLine.Length * 0.045f, 3.6f, 6.8f)
                : 0f;

            if (storySpeakerLabel != null)
            {
                storySpeakerLabel.text = currentSpeakerRaw;
                storySpeakerLabel.style.color = currentSpeakerRaw == "SYSTEM"
                    ? PaletteSettings.Peach
                    : (currentSpeakerRaw == "TELEMETRY" ? PaletteSettings.Teal : PaletteSettings.Sapphire);
            }

            storyFeed.RemoveFromClassList("story-feed--hidden");
            UpdateStoryProgressLabel();
            RenderStoryTextWithCaret();
            SimulationAudio.PlayDialogBlip(currentSpeakerRaw != "SIM");
        }

        private void UpdateStoryTypewriter()
        {
            if (!storyShowing || storyTextLabel == null) return;

            if (storyTyping)
            {
                while (storyTyping && Time.unscaledTime >= nextTypeCharAt)
                {
                    if (currentTypedChars >= currentFullLine.Length)
                    {
                        storyTyping = false;
                        storyHoldTimer = Mathf.Clamp(2.8f + currentFullLine.Length * 0.042f, 3.2f, 6.2f);
                        UpdateStoryProgressLabel();
                        break;
                    }

                    char ch = currentFullLine[currentTypedChars++];
                    if (ch != ' ' && currentTypedChars % 3 == 1)
                        SimulationAudio.PlayTypewriterTick(currentSpeakerRaw);

                    float step = 0.022f;
                    if (ch == '.' || ch == '!' || ch == '?') step = 0.17f;
                    else if (ch == ',' || ch == ':' || ch == ';') step = 0.085f;
                    nextTypeCharAt = Time.unscaledTime + step;
                }
                RenderStoryTextWithCaret();
            }
            else
            {
                RenderStoryTextWithCaret();
                if (storyHoldTimer > 0f)
                {
                    storyHoldTimer -= Time.unscaledDeltaTime;
                    if (storyHoldTimer <= 0f) AdvanceStoryQueue();
                }
            }
        }

        private void RenderStoryTextWithCaret()
        {
            if (storyTextLabel == null) return;
            string visible = currentTypedChars >= currentFullLine.Length
                ? currentFullLine
                : currentFullLine.Substring(0, currentTypedChars);
            storyTextLabel.text = visible;
        }

        private void UpdateStoryProgressLabel()
        {
            if (storyProgressLabel == null) return;
            storyProgressLabel.text = L.T("ui.hud.story.next");
        }

        private void HandlePartitionPerformed(InteractableObject a, InteractableObject b)
        {
            partitionCount++;
            string label = a != null ? a.displayName : "OBJECT";
            sessionLog?.Append(SessionLogTag.Act, "log.act.partition", label);
            objectiveTracker?.MarkObjective("PARTITION_DONE");
            RefreshTargetAndPrompt(true);
            TryAuthoritativeClear();
        }

        private void HandleFusionPerformed(InteractableObject merged)
        {
            fusionCount++;
            string label = merged != null ? merged.displayName : "ASSEMBLY";
            sessionLog?.Append(SessionLogTag.Act, "log.act.fusion", label);
            RefreshTargetAndPrompt(true);
        }

        private void HandleCutAxisModeChanged(PartitionAxisMode mode)
        {
            RefreshPartitionFusionDock();
            RefreshTargetAndPrompt(true);
        }

        private void HandleFusionStagingChanged(bool staging) => RefreshFusionStageBar();
        private void HandleFusionSideChanged(FusionAttachmentSide side, bool valid) => RefreshFusionStageBar();

        private void RefreshFusionStageBar()
        {
            if (fusionStageBar == null) return;
            bool active = partitionFusionController != null && partitionFusionController.IsFusionStaging && !isPaused && !chamberCompleted;
            fusionStageBar.EnableInClassList("fusion-stage-bar--hidden", !active);
            if (!active) return;

            string sideLabel = partitionFusionController.SelectedFusionSideLabel;
            string presetName = partitionFusionController.SelectedPresetDisplayName;
            string pairLabel = partitionFusionController.SelectedPairLabel;
            bool valid = partitionFusionController.IsSelectedSideValid;
            Color accent = valid ? partitionFusionController.SelectedPresetAccent : PaletteSettings.Red;

            if (fusionStageTitle != null)
            {
                string presetTag = !string.IsNullOrEmpty(pairLabel)
                    ? presetName + " (" + pairLabel + ")"
                    : presetName;
                fusionStageTitle.text = valid
                    ? L.T("ui.hud.fusion.stage.valid", presetTag, sideLabel)
                    : L.T("ui.hud.fusion.stage.blocked", presetName, sideLabel);
                fusionStageTitle.style.color = accent;
            }
            if (fusionStageHint != null)
                fusionStageHint.text = L.T("ui.hud.fusion.stage.hint");
        }

        private void LockGameplayForCompletion()
        {
            SimulationInputLock.SetLevelCompleted(true);
            if (partitionFusionController != null && partitionFusionController.IsFusionStaging)
                partitionFusionController.CancelFusionStage(silent: true);
            if (carryController != null && carryController.IsCarrying)
                carryController.Release();
            if (telekinesisController != null && telekinesisController.HasTether)
                telekinesisController.Release(false);

            RectController rect = Object.FindAnyObjectByType<RectController>();
            if (rect != null) rect.SetMovementLocked(true);
            RefreshTargetAndPrompt(true);
        }

        private void HandleObjectiveCompleted()
        {
            if (chamberCompleted) return;
            objectiveTracker?.MarkObjective("CORE_SEATED");
            if (objectiveTracker != null && objectiveTracker.HasAuthoredObjectives)
            {
                string reason;
                if (!objectiveTracker.CanClear(out reason))
                {
                    HandleStatusBanner(reason, PaletteSettings.Peach);
                    return;
                }
            }
            falseInstructionArmed = false;
            chamberCompleted = true;
            LockGameplayForCompletion();
            RefreshObjectiveText();

            int totalActions = translationCount + rotationCount + throwOrTetherCount + brokenPropCount * 2;
            int par = activeLevelInfo != null ? activeLevelInfo.ParActions : 8;
            lastClearStars = SimulationProgress.RecordClear(SceneManager.GetActiveScene().name, totalActions, par);
            sessionLog?.Append(SessionLogTag.Obj, "log.obj.completed", levelNumberLabel);

            if (reserveController != null && !reserveController.IsResolved)
            {
                reserveController.TriggerCertifiedEnding();
                return;
            }

            HandleStatusBanner(L.T("ui.hud.objective.completed", levelNumberLabel), PaletteSettings.Green);

            if (activeLevelInfo != null)
            {
                if (activeLevelInfo.TriggerGlitchOnClear)
                {
                    SimulationAudio.PlaySignalGlitch();
                    SimulationVisualBridge.TriggerFloorRipple(Vector3.zero, PaletteSettings.Red, 14f, 1.4f, 0.9f);
                }
                if (activeLevelInfo.PlayChimeOnClear)
                    SimulationAudio.TriggerChamberChimeMotif();
                if (activeLevelInfo.ClearDialogue != null && activeLevelInfo.ClearDialogue.Length > 0)
                    EnqueueStoryLines(activeLevelInfo.ClearDialogue);
            }

            clearOverlayDelay = activeLevelInfo != null && activeLevelInfo.ClearDialogue != null && activeLevelInfo.ClearDialogue.Length > 0
                ? 2.2f
                : 0.9f;
        }

        private void HandleCanonicalEndingResolved(CanonicalEndingOutcome outcome)
        {
            falseInstructionArmed = false;
            chamberCompleted = true;
            if (isPaused)
            {
                isPaused = false;
                Time.timeScale = 1f;
            }
            LockGameplayForCompletion();
            if (reserveNotice != null) reserveNotice.AddToClassList("reserve-notice--hidden");
            RefreshObjectiveText();

            sessionLog?.Append(SessionLogTag.Obj,
                outcome.kind == CanonicalEndingKind.Certified ? "log.obj.ending_certified" : "log.obj.ending_erased");
            if (outcome.kind == CanonicalEndingKind.Certified)
                SimulationAudio.TriggerChamberChimeMotif();
            else
                SimulationAudio.PlaySignalGlitch();

            ShowCanonicalEndingOverlay(outcome);
        }

        private void RefreshPlateMassIfChanged()
        {
            if (chamberCompleted) return;
            int sig = 17;
            if (allPlates != null && allPlates.Length > 0)
            {
                for (int i = 0; i < allPlates.Length; i++)
                {
                    WeightedPressurePlate p = allPlates[i];
                    if (p == null) continue;
                    int decMass = Mathf.RoundToInt(p.CurrentMass * 10f);
                    sig = sig * 31 + decMass * 2 + (p.IsActivated ? 1 : 0);
                }
            }
            else if (pressurePlate != null)
            {
                sig = sig * 31 + Mathf.RoundToInt(pressurePlate.CurrentMass * 10f) * 2 + (pressurePlate.IsActivated ? 1 : 0);
            }
            else
            {
                return;
            }

            if (sig != lastPlateMassSignature)
            {
                lastPlateMassSignature = sig;
                RefreshObjectiveText();
            }
        }

        private void RefreshObjectiveText()
        {
            if (objectiveLabel == null) return;

            void SetDetail(string text, Color color)
            {
                if (objectiveDetailLabel == null) return;
                bool hasText = !string.IsNullOrEmpty(text);
                objectiveDetailLabel.style.display = hasText ? DisplayStyle.Flex : DisplayStyle.None;
                if (hasText)
                {
                    objectiveDetailLabel.text = text;
                    objectiveDetailLabel.style.color = color;
                }
            }

            if (chamberCompleted)
            {
                objectiveLabel.text = reserveController != null
                    ? L.T("ui.hud.objective.final_resolved")
                    : L.T("ui.hud.objective.chapter_complete");
                objectiveLabel.style.color = PaletteSettings.Green;
                SetDetail(L.T("ui.hud.objective.core_locked"), PaletteSettings.Green);
                return;
            }

            WeightedPressurePlate[] plates = (allPlates != null && allPlates.Length > 0)
                ? allPlates
                : (pressurePlate != null ? new[] { pressurePlate } : null);

            if (plates != null && plates.Length > 0)
            {
                int totalPlates = 0;
                int activeCount = 0;
                float sumCurrent = 0f;
                float sumRequired = 0f;

                for (int i = 0; i < plates.Length; i++)
                {
                    if (plates[i] == null) continue;
                    totalPlates++;
                    if (plates[i].IsActivated) activeCount++;
                    sumCurrent += plates[i].CurrentMass;
                    sumRequired += plates[i].requiredMass;
                }

                int totalSteps = totalPlates + 1;
                bool allActive = totalPlates > 0 && activeCount >= totalPlates;

                if (allActive)
                {
                    objectiveLabel.text = L.T("ui.hud.objective.plates",
                        activeCount, totalPlates, activeCount, totalSteps);
                    objectiveLabel.style.color = PaletteSettings.Green;
                    SetDetail(L.T("ui.hud.objective.bring_core"), PaletteSettings.Green);
                }
                else
                {
                    objectiveLabel.text = L.T("ui.hud.objective.plates",
                        activeCount, totalPlates, activeCount, totalSteps);
                    objectiveLabel.style.color = PaletteSettings.Text;

                    if (totalPlates == 1)
                    {
                        WeightedPressurePlate single = plates[0];
                        SetDetail(L.T("ui.hud.objective.plate_weight", single.CurrentMass, single.requiredMass),
                            PaletteSettings.Teal);
                    }
                    else if (totalPlates <= 3)
                    {
                        System.Text.StringBuilder sb = new System.Text.StringBuilder(L.T("ui.hud.objective.weights"));
                        bool first = true;
                        for (int i = 0; i < plates.Length; i++)
                        {
                            if (plates[i] == null) continue;
                            if (!first) sb.Append("  •  ");
                            first = false;
                            sb.Append(L.T("ui.hud.objective.weight_item",
                                plates[i].CurrentMass, plates[i].requiredMass));
                        }
                        SetDetail(sb.ToString(), PaletteSettings.Teal);
                    }
                    else
                    {
                        SetDetail(L.T("ui.hud.objective.total_weight", sumCurrent, sumRequired),
                            PaletteSettings.Teal);
                    }
                }
                return;
            }

            objectiveLabel.text = L.T("ui.hud.objective.lock_core");
            objectiveLabel.style.color = PaletteSettings.Text;
            SetDetail(string.Empty, PaletteSettings.Teal);
        }

        private void HandleStatusBanner(string message, Color _)
        {
            if (statusToast == null || statusToastLabel == null) return;
            statusToastLabel.text = message;
            statusToast.RemoveFromClassList("status-toast--hidden");
            toastTimer = 2.4f;
        }

        private void RefreshModeVisuals()
        {
            bool isGrid = modeController != null && modeController.IsGridMode;
            bool isCreative = modeController != null && modeController.IsCreativeSandbox;
            bool showTelekinesis = modeController != null && modeController.CanUseTelekinesis;
            bool canThrow = modeController == null || modeController.CanUseThrow;
            bool canRotate = modeController == null || modeController.CanUseRotation;

            if (modeBadgeLabel != null)
            {
                modeBadgeLabel.text = modeController != null ? modeController.ModeLabel : L.T("ui.mode.freeform");
                modeBadgeLabel.EnableInClassList("mode-badge--grid", isGrid);
            }
            if (creativeBadgeLabel != null)
            {
                creativeBadgeLabel.text = L.T("ui.mode.creative");
                creativeBadgeLabel.EnableInClassList("creative-badge--hidden", !isCreative);
            }

            if (iconTranslasi != null) iconTranslasi.SetTint(PaletteSettings.Text);
            if (iconElevasi != null) iconElevasi.SetTint(PaletteSettings.Text);
            if (iconRotasi != null) iconRotasi.SetTint(canRotate ? PaletteSettings.Text : PaletteSettings.Overlay0);

            if (slotSpecial != null)
            {
                bool specialAvailable = showTelekinesis || canThrow;
                slotSpecial.EnableInClassList("ability-slot--queued", !specialAvailable);
                slotSpecial.EnableInClassList("ability-slot--highlight", !showTelekinesis && canThrow);
                slotSpecial.EnableInClassList("ability-slot--flexible", showTelekinesis);
            }
            if (iconSpecial != null)
            {
                iconSpecial.IconKind = showTelekinesis ? UiIconKind.Telekinesis : UiIconKind.Throw;
                Color specialTint = showTelekinesis
                    ? PaletteSettings.Mauve
                    : (canThrow ? PaletteSettings.Sapphire : PaletteSettings.Overlay0);
                iconSpecial.SetTint(specialTint);
            }
            if (titleSpecial != null)
            {
                titleSpecial.text = showTelekinesis
                    ? L.T("ui.hud.ability.telekinesis")
                    : L.T("ui.hud.ability.throw");
            }

            RefreshPartitionFusionDock();
        }

        private void RefreshPartitionFusionDock()
        {
            bool canPart = modeController != null && modeController.CanUsePartition;
            bool canFuse = modeController != null && modeController.CanUseFusion;
            bool pairReady = canFuse && partitionFusionController != null && partitionFusionController.HasFusionPair;

            if (slotPartition != null)
            {
                slotPartition.EnableInClassList("ability-slot--queued", !canPart);
                slotPartition.EnableInClassList("ability-slot--active", canPart);
                slotPartition.EnableInClassList("ability-slot--partition-ready", canPart);
            }
            if (iconPartition != null)
                iconPartition.SetTint(canPart ? PaletteSettings.Peach : PaletteSettings.Overlay0);

            if (slotFusion != null)
            {
                slotFusion.EnableInClassList("ability-slot--queued", !canFuse);
                slotFusion.EnableInClassList("ability-slot--active", canFuse && !pairReady);
                slotFusion.EnableInClassList("ability-slot--fusion-ready", pairReady);
            }
            if (iconFusion != null)
                iconFusion.SetTint(canFuse ? (pairReady ? PaletteSettings.Green : PaletteSettings.Subtext1) : PaletteSettings.Overlay0);
        }

        private void ToggleSessionLog()
        {
            SetSessionLogOpen(!sessionLogOpen);
        }

        private void SetSessionLogOpen(bool open)
        {
            if (sessionLogOpen == open) return;
            sessionLogOpen = open;
            if (sessionLogPanel != null)
                sessionLogPanel.EnableInClassList("session-log-panel--hidden", !sessionLogOpen);
            if (btnLogs != null)
                btnLogs.EnableInClassList("logs-toggle-btn--open", sessionLogOpen);
            SimulationAudio.PlayMenuHover();
            if (sessionLogOpen) ScrollSessionLogToBottom();
        }

        private void HandleSessionLogEntryAdded(SessionActivityLog.Entry entry)
        {
            if (sessionLogList == null) return;
            if (sessionLogEmpty != null) sessionLogEmpty.style.display = DisplayStyle.None;

            while (sessionLogList.childCount >= SessionActivityLog.MaxEntries)
                sessionLogList.RemoveAt(0);

            sessionLogList.Add(BuildSessionLogRow(entry));
            if (sessionLogOpen) ScrollSessionLogToBottom();
        }

        private void RebuildSessionLogView()
        {
            if (sessionLogList == null || sessionLog == null) return;
            sessionLogList.Clear();
            if (sessionLogStartLabel != null)
                sessionLogStartLabel.text = L.T("ui.hud.logs.started", sessionLog.FormattedSessionStart);

            IReadOnlyList<SessionActivityLog.Entry> items = sessionLog.Entries;
            if (sessionLogEmpty != null)
                sessionLogEmpty.style.display = items.Count == 0 ? DisplayStyle.Flex : DisplayStyle.None;

            for (int i = 0; i < items.Count; i++)
                sessionLogList.Add(BuildSessionLogRow(items[i]));

            if (sessionLogOpen) ScrollSessionLogToBottom();
        }

        private static VisualElement BuildSessionLogRow(SessionActivityLog.Entry entry)
        {
            VisualElement row = new VisualElement();
            row.AddToClassList("session-log-row");
            row.pickingMode = PickingMode.Ignore;

            Label timeLabel = new Label(entry.FormattedTimestamp);
            timeLabel.AddToClassList("session-log-time");
            timeLabel.pickingMode = PickingMode.Ignore;

            Label tagLabel = new Label(SessionActivityLog.TagToken(entry.Tag));
            tagLabel.AddToClassList("session-log-tag");
            tagLabel.style.color = SessionActivityLog.TagColor(entry.Tag);
            tagLabel.pickingMode = PickingMode.Ignore;

            Label msgLabel = new Label(entry.FormatMessage());
            msgLabel.AddToClassList("session-log-msg");
            msgLabel.pickingMode = PickingMode.Ignore;

            row.Add(timeLabel);
            row.Add(tagLabel);
            row.Add(msgLabel);
            return row;
        }

        private void ScrollSessionLogToBottom()
        {
            if (sessionLogScroll == null) return;
            sessionLogScroll.schedule.Execute(() =>
            {
                if (sessionLogScroll != null && sessionLogScroll.verticalScroller != null)
                    sessionLogScroll.scrollOffset = new Vector2(0f, sessionLogScroll.verticalScroller.highValue);
            }).ExecuteLater(16);
        }

        private void Update()
        {
            if (boundVisualRoot == null)
            {
                BindVisualTree();
                if (boundVisualRoot != null)
                {
                    RefreshModeVisuals();
                    RefreshObjectiveText();
                    RefreshFusionStageBar();
                    RefreshTargetAndPrompt(true);
                    RebuildSessionLogView();
                }
            }

            objectiveTracker?.Tick(Time.deltaTime);
            if (reserveController != null && reserveController.IsCountdownActive && reserveClockLabel != null)
            {
                int sec = Mathf.CeilToInt(reserveController.RemainingSeconds);
                if (sec != lastDisplayedReserveSecond)
                {
                    lastDisplayedReserveSecond = sec;
                    reserveClockLabel.text = ChamberRuntimeReserveController.FormatClock(reserveController.RemainingSeconds);
                    bool urgent = reserveController.RemainingSeconds <= 20f;
                    reserveClockLabel.EnableInClassList("reserve-clock-label--urgent", urgent);
                    if (reserveSourceLabel != null)
                        reserveSourceLabel.EnableInClassList("reserve-source-tag--urgent", urgent);
                }
            }

            if (activeLevelInfo != null && activeLevelInfo.IsTutorialChamber && !chamberCompleted)
            {
                RectController rect = Object.FindAnyObjectByType<RectController>();
                if (rect != null)
                {
                    Vector3 pos = rect.transform.position;
                    if (tutorialRectTracked && (pos - lastTutorialRectPosition).sqrMagnitude > 0.0004f)
                        tutorialMovementConfirmed = true;
                    lastTutorialRectPosition = pos;
                    tutorialRectTracked = true;
                }
            }
            bool introLocked = SimulationInputLock.IsIntroLocked;
            bool modalVisible = chamberOverlay != null && !chamberOverlay.ClassListContains("chamber-overlay--hidden");
            bool inFusionStaging = partitionFusionController != null &&
                                   (partitionFusionController.IsFusionStaging ||
                                    partitionFusionController.ConsumedCancelOrConfirmThisFrame);
            Keyboard keyboard = Keyboard.current;
            if (keyboard != null && !introLocked)
            {
                if (keyboard.lKey.wasPressedThisFrame && !isPaused && !chamberCompleted && !inFusionStaging)
                    ToggleSessionLog();

                if (keyboard.escapeKey.wasPressedThisFrame && !chamberCompleted && !inFusionStaging)
                {
                    if (sessionLogOpen && !isPaused)
                    {
                        SetSessionLogOpen(false);
                    }
                    else if (isPaused && pauseSettingsOpen)
                    {
                        TogglePauseSettingsPanel();
                    }
                    else
                    {
                        TogglePauseMenu();
                    }
                }

                if (keyboard.hKey.wasPressedThisFrame && controlsCard != null && !isPaused && !chamberCompleted)
                {
                    controlsExpanded = !controlsExpanded;
                    controlsCard.EnableInClassList("controls-card--collapsed", !controlsExpanded);
                }
                if (falseInstructionArmed && !isPaused && !chamberCompleted && !inFusionStaging &&
                    keyboard.eKey.wasPressedThisFrame && carryController != null && !carryController.IsCarrying &&
                    (telekinesisController == null || !telekinesisController.HasTether))
                {
                    RectController rect = Object.FindAnyObjectByType<RectController>();
                    if (rect != null && falseInstructionRelay != null &&
                        Vector3.Distance(rect.transform.position, falseInstructionRelay.position) <= GridSettings.ToWorld(1.5f))
                    {
                        falseInstructionArmed = false;
                        reserveController?.TriggerErasureEnding(false);
                    }
                }

                if (keyboard.f1Key.wasPressedThisFrame && !isPaused && !chamberCompleted && !inFusionStaging)
                    ShowContextualSimHint();

                if (keyboard.spaceKey.wasPressedThisFrame && storyShowing && !isPaused && !modalVisible && !inFusionStaging)
                    SkipOrAdvanceStory();

                if ((isPaused || chamberCompleted) && modalVisible)
                {
                    if (!pauseSettingsOpen)
                    {
                        if (keyboard.downArrowKey.wasPressedThisFrame || keyboard.sKey.wasPressedThisFrame)
                        {
                            FocusModalButton(focusedModalIndex + 1);
                            SimulationAudio.PlayMenuHover();
                        }
                        else if (keyboard.upArrowKey.wasPressedThisFrame || keyboard.wKey.wasPressedThisFrame)
                        {
                            FocusModalButton(focusedModalIndex - 1);
                            SimulationAudio.PlayMenuHover();
                        }
                        else if (keyboard.enterKey.wasPressedThisFrame || keyboard.numpadEnterKey.wasPressedThisFrame)
                        {
                            ActivateFocusedModalButton();
                        }
                        else if (keyboard.rKey.wasPressedThisFrame)
                        {
                            ReplayCurrentChamber();
                        }
                        else if (keyboard.mKey.wasPressedThisFrame)
                        {
                            HandleReturnToLevelSelectionRequested();
                        }
                    }
                }
            }

            UpdateStoryTypewriter();
            RefreshPlateMassIfChanged();
            RefreshPartitionFusionDock();

            if (clearOverlayDelay > 0f)
            {
                clearOverlayDelay -= Time.unscaledDeltaTime;
                if (clearOverlayDelay <= 0f)
                {
                    clearOverlayDelay = -1f;
                    ShowChamberOverlay(true);
                }
            }

            if (toastTimer > 0f && statusToast != null)
            {
                toastTimer -= Time.unscaledDeltaTime;
                if (toastTimer <= 0f)
                {
                    toastTimer = 0f;
                    statusToast.AddToClassList("status-toast--hidden");
                }
            }

            RefreshTargetAndPrompt(false);
        }

        private void TogglePauseMenu()
        {
            isPaused = !isPaused;
            pauseSettingsOpen = false;
            if (pauseSettingsPanel != null) pauseSettingsPanel.AddToClassList("pause-settings-panel--hidden");
            Time.timeScale = isPaused ? 0f : 1f;
            SimulationAudio.PlayMenuClick();
            if (isPaused)
            {
                SyncPauseSettingsToUI();
                ShowChamberOverlay(false);
            }
            else if (chamberOverlay != null)
            {
                chamberOverlay.AddToClassList("chamber-overlay--hidden");
                hudRoot?.focusController?.focusedElement?.Blur();
            }
        }

        private void TogglePauseSettingsPanel()
        {
            if (pauseSettingsPanel == null || chamberCompleted) return;
            pauseSettingsOpen = !pauseSettingsOpen;
            if (pauseSettingsOpen) SyncPauseSettingsToUI();
            pauseSettingsPanel.EnableInClassList("pause-settings-panel--hidden", !pauseSettingsOpen);
            if (btnPauseSettings != null) btnPauseSettings.text = pauseSettingsOpen
                ? L.T("ui.menu.settings.close")
                : L.T("ui.menu.settings.title");
            SimulationAudio.PlayMenuClick();
            if (pauseSettingsOpen && pauseSliderVolume != null) pauseSliderVolume.Focus();
            else if (!pauseSettingsOpen && btnPauseSettings != null) btnPauseSettings.Focus();
        }

        private void SyncPauseSettingsToUI()
        {
            float vol = SimulationSettings.MasterVolume * 100f;
            if (pauseSliderVolume != null) pauseSliderVolume.SetValueWithoutNotify(vol);
            if (pauseValVolume != null) pauseValVolume.text = Mathf.RoundToInt(vol) + "%";

            float sens = SimulationSettings.CameraSensitivity * 100f;
            if (pauseSliderSensitivity != null) pauseSliderSensitivity.SetValueWithoutNotify(sens);
            if (pauseValSensitivity != null) pauseValSensitivity.text = SimulationSettings.CameraSensitivity.ToString("0.0") + "x";

            if (pauseToggleReduce != null) pauseToggleReduce.SetValueWithoutNotify(SimulationSettings.ReduceMotion);
            if (btnPauseSettings != null) btnPauseSettings.text = pauseSettingsOpen
                ? L.T("ui.menu.settings.close")
                : L.T("ui.menu.settings.title");
        }

        private void ShowContextualSimHint()
        {
            SimulationAudio.PlayMenuHover();
            if (chamberCompleted)
            {
                HandleStatusBanner(L.T("ui.hud.hint.completed"), PaletteSettings.Green);
                return;
            }

            if (activeLevelInfo != null && activeLevelInfo.Hints != null && activeLevelInfo.Hints.Length > 0)
            {
                string customHint = activeLevelInfo.Hints[hintStep % activeLevelInfo.Hints.Length];
                hintStep++;
                HandleStatusBanner(L.T("ui.hud.hint.custom", customHint), PaletteSettings.Sky);
                return;
            }

            if (pressurePlate != null && !pressurePlate.IsActivated)
            {
                hintStep = (hintStep + 1) % 2;
                string msg = hintStep == 0
                    ? L.T("ui.hud.hint.plate_place")
                    : L.T("ui.hud.hint.modes");
                HandleStatusBanner(msg, PaletteSettings.Peach);
                return;
            }

            hintStep = (hintStep + 1) % 2;
            string bridgeMsg = hintStep == 0
                ? L.T("ui.hud.hint.core_to_anchor")
                : L.T("ui.hud.hint.rotate_core");
            HandleStatusBanner(bridgeMsg, PaletteSettings.Teal);
        }

        private void ShowChamberOverlay(bool completed)
        {
            if (chamberOverlay == null) return;
            if (modalCard != null) modalCard.RemoveFromClassList("modal-card--ending");
            if (endingEpilogueBox != null) endingEpilogueBox.AddToClassList("ending-epilogue-box--hidden");

            if (modalTitle != null)
                modalTitle.text = completed
                    ? L.T("ui.hud.overlay.cleared_title", levelNumberLabel)
                    : L.T("ui.hud.overlay.paused_title");
            if (modalSubtitle != null)
                modalSubtitle.text = completed
                    ? L.T("ui.hud.overlay.cleared_subtitle", levelDisplayName)
                    : L.T("ui.hud.overlay.paused_subtitle", levelNumberLabel, levelDisplayName);
            if (modalRank != null)
            {
                modalRank.EnableInClassList("modal-rank--hidden", !completed);
                if (completed)
                {
                    for (int i = 0; i < modalRankStars.Length; i++)
                    {
                        UiVectorIcon star = modalRankStars[i];
                        if (star == null) continue;
                        bool earned = i < lastClearStars;
                        star.IconKind = earned ? UiIconKind.StarFilled : UiIconKind.StarOutline;
                        star.SetTint(earned ? PaletteSettings.Green : PaletteSettings.Yellow);
                    }
                    if (modalRankTag != null)
                        modalRankTag.text = L.T("ui.hud.audit.iteration_tag", SimulationProgress.IterationNumber);
                }
            }
            bool tutorial = activeLevelInfo != null && activeLevelInfo.IsTutorialChamber;
            if (modalMetrics != null)
                modalMetrics.EnableInClassList("modal-metrics--hidden", !completed || tutorial);
            if (tutorialAudit != null)
                tutorialAudit.EnableInClassList("modal-metrics--hidden", !completed || !tutorial);
            if (completed && tutorial)
            {
                if (tutorialAuditMove != null)
                    tutorialAuditMove.text = tutorialMovementConfirmed
                        ? L.T("ui.hud.audit.tutorial.move")
                        : L.T("ui.hud.audit.tutorial.move_pending");
                if (tutorialAuditPickup != null) tutorialAuditPickup.text = L.T("ui.hud.audit.tutorial.pickup");
                if (tutorialAuditPlace != null) tutorialAuditPlace.text = L.T("ui.hud.audit.tutorial.place");
            }
            else if (completed)
            {
                if (metricTranslations != null) metricTranslations.text = translationCount.ToString();
                if (metricRotations != null) metricRotations.text = rotationCount.ToString();
                if (metricTethers != null) metricTethers.text = throwOrTetherCount.ToString();
                if (metricAuditContext != null)
                {
                    string modeText = modeController != null ? modeController.ModeBadgeLabel : L.T("ui.mode.freeform");
                    int totalActions = translationCount + rotationCount + throwOrTetherCount;
                    int par = activeLevelInfo != null ? activeLevelInfo.ParActions : 8;
                    int unusedModules = 0;
                    if (modeController != null)
                    {
                        if (modeController.CanUseRotation && rotationCount == 0) unusedModules++;
                        if (modeController.CanUseThrow && throwOrTetherCount == 0) unusedModules++;
                        if (modeController.CanUsePartition && partitionCount == 0) unusedModules++;
                        if (modeController.CanUseFusion && fusionCount == 0) unusedModules++;
                    }
                    int redundantActions = Mathf.Max(0, totalActions - par);
                    metricAuditContext.text = L.T("ui.hud.audit.context", modeText, totalActions, par) +
                        "\n" + L.T("ui.hud.audit.decision_note", unusedModules, redundantActions);
                }
            }

            bool hasNext = completed && !string.IsNullOrEmpty(nextSceneName);
            if (btnNext != null)
            {
                btnNext.text = !string.IsNullOrEmpty(nextSceneName)
                    ? L.T("ui.hud.overlay.next_room", nextSceneName.Replace("Level", ""))
                    : L.T("ui.hud.overlay.next_generic");
                btnNext.EnableInClassList("modal-btn--hidden", !hasNext);
                btnNext.EnableInClassList("modal-btn--primary", hasNext);
            }
            if (btnResume != null)
            {
                btnResume.text = L.T("ui.hud.overlay.resume");
                btnResume.EnableInClassList("modal-btn--hidden", completed);
                btnResume.EnableInClassList("modal-btn--primary", !completed);
            }
            if (btnPauseSettings != null)
            {
                btnPauseSettings.text = L.T("ui.menu.settings.title");
                btnPauseSettings.EnableInClassList("modal-btn--hidden", completed);
            }
            if (btnReplay != null)
            {
                btnReplay.text = L.T("ui.hud.overlay.replay");
                btnReplay.EnableInClassList("modal-btn--primary", completed && !hasNext);
            }
            if (btnMainMenu != null)
            {
                btnMainMenu.text = L.T("ui.hud.overlay.main_menu");
                btnMainMenu.RemoveFromClassList("modal-btn--primary");
                btnMainMenu.AddToClassList("modal-btn--subtle");
            }
            if (pauseSettingsPanel != null)
                pauseSettingsPanel.AddToClassList("pause-settings-panel--hidden");

            RevealModalOverlay();
            RebuildModalFocusList();
            FocusModalButton(0);
        }

        private void ShowCanonicalEndingOverlay(CanonicalEndingOutcome outcome)
        {
            if (chamberOverlay == null) return;
            storyQueue.Clear();
            storyShowing = false;
            storyTyping = false;
            if (storyFeed != null) storyFeed.AddToClassList("story-feed--hidden");
            if (modalCard != null) modalCard.AddToClassList("modal-card--ending");
            if (modalTitle != null) modalTitle.text = outcome.title;
            if (modalSubtitle != null) modalSubtitle.text = outcome.badge;
            if (modalRank != null) modalRank.AddToClassList("modal-rank--hidden");
            if (pauseSettingsPanel != null) pauseSettingsPanel.AddToClassList("pause-settings-panel--hidden");

            bool showAudit = outcome.kind == CanonicalEndingKind.Certified;
            if (tutorialAudit != null)
                tutorialAudit.EnableInClassList("modal-metrics--hidden", true);
            if (modalMetrics != null)
            {
                modalMetrics.EnableInClassList("modal-metrics--hidden", !showAudit);
                if (showAudit)
                {
                    if (metricTranslations != null) metricTranslations.text = translationCount.ToString();
                    if (metricRotations != null) metricRotations.text = rotationCount.ToString();
                    if (metricTethers != null) metricTethers.text = throwOrTetherCount.ToString();
                    if (metricAuditContext != null)
                    {
                        string modeText = modeController != null ? modeController.ModeBadgeLabel : L.T("ui.mode.freeform");
                        int totalActions = translationCount + rotationCount + throwOrTetherCount;
                        int par = activeLevelInfo != null ? activeLevelInfo.ParActions : 8;
                        metricAuditContext.text = L.T("ui.hud.audit.context", modeText, totalActions, par);
                    }
                }
            }

            if (endingEpilogueBox != null) endingEpilogueBox.RemoveFromClassList("ending-epilogue-box--hidden");
            if (endingSummaryLabel != null) endingSummaryLabel.text = outcome.summary;
            if (endingPara1 != null)
                endingPara1.text = outcome.sequenceLines != null && outcome.sequenceLines.Length > 0 ? outcome.sequenceLines[0] : string.Empty;
            if (endingPara2 != null)
                endingPara2.text = outcome.sequenceLines != null && outcome.sequenceLines.Length > 1 ? outcome.sequenceLines[1] : string.Empty;
            if (endingPara3 != null)
                endingPara3.text = outcome.sequenceLines != null && outcome.sequenceLines.Length > 2 ? outcome.sequenceLines[2] : string.Empty;
            if (endingPara4 != null)
                endingPara4.text = outcome.sequenceLines != null && outcome.sequenceLines.Length > 3 ? outcome.sequenceLines[3] : string.Empty;
            if (endingPara5 != null)
                endingPara5.text = outcome.sequenceLines != null && outcome.sequenceLines.Length > 4 ? outcome.sequenceLines[4] : string.Empty;

            if (btnNext != null)
            {
                btnNext.AddToClassList("modal-btn--hidden");
                btnNext.RemoveFromClassList("modal-btn--primary");
            }
            if (btnResume != null)
            {
                btnResume.AddToClassList("modal-btn--hidden");
                btnResume.RemoveFromClassList("modal-btn--primary");
            }
            if (btnPauseSettings != null) SetPauseSettingsButtonVisible(false);
            if (btnReplay != null)
            {
                btnReplay.text = L.T("ui.hud.overlay.replay_iteration");
                btnReplay.RemoveFromClassList("modal-btn--primary");
            }
            if (btnMainMenu != null)
            {
                btnMainMenu.text = L.T("ui.hud.overlay.back_to_menu");
                btnMainMenu.RemoveFromClassList("modal-btn--subtle");
                btnMainMenu.AddToClassList("modal-btn--primary");
            }

            RevealModalOverlay();
            RebuildModalFocusList();
            int mainIdx = visibleModalButtons.IndexOf(btnMainMenu);
            FocusModalButton(mainIdx >= 0 ? mainIdx : 0);
        }

        private void RevealModalOverlay()
        {
            if (modalCard != null && !SimulationSettings.ReduceMotion)
            {
                modalCard.AddToClassList("modal-card--entering");
                chamberOverlay.RemoveFromClassList("chamber-overlay--hidden");
                modalCard.schedule.Execute(() => modalCard.RemoveFromClassList("modal-card--entering")).ExecuteLater(16);
            }
            else
            {
                if (modalCard != null) modalCard.RemoveFromClassList("modal-card--entering");
                chamberOverlay.RemoveFromClassList("chamber-overlay--hidden");
            }
        }

        private void RebuildModalFocusList()
        {
            visibleModalButtons.Clear();
            Button[] ordered = { btnNext, btnResume, btnPauseSettings, btnReplay, btnMainMenu };
            for (int i = 0; i < ordered.Length; i++)
            {
                if (ordered[i] != null && !ordered[i].ClassListContains("modal-btn--hidden"))
                    visibleModalButtons.Add(ordered[i]);
            }
            focusedModalIndex = 0;
        }

        private void FocusModalButton(int index)
        {
            if (visibleModalButtons.Count == 0) return;
            focusedModalIndex = (index + visibleModalButtons.Count) % visibleModalButtons.Count;
            visibleModalButtons[focusedModalIndex]?.Focus();
        }

        private void ActivateFocusedModalButton()
        {
            if (visibleModalButtons.Count == 0) return;
            Button active = visibleModalButtons[Mathf.Clamp(focusedModalIndex, 0, visibleModalButtons.Count - 1)];
            if (active == btnNext) LoadNextChamber();
            else if (active == btnResume) TogglePauseMenu();
            else if (active == btnPauseSettings) TogglePauseSettingsPanel();
            else if (active == btnReplay) ReplayCurrentChamber();
            else if (active == btnMainMenu) HandleReturnToLevelSelectionRequested();
        }

        private void SetPauseSettingsButtonVisible(bool visible)
        {
            if (btnPauseSettings != null) btnPauseSettings.EnableInClassList("modal-btn--hidden", !visible);
        }

        public void LoadNextChamber()
        {
            if (string.IsNullOrEmpty(nextSceneName)) return;
            SimulationAudio.PlayMenuClick();
            Time.timeScale = 1f;
            SceneTransition.Begin(nextSceneName, 0.05f, 0.40f);
        }

        public void ReplayCurrentChamber()
        {
            SimulationAudio.PlayMenuClick();
            SimulationProgress.IncrementIterationOnRetry();
            Time.timeScale = 1f;
            SceneTransition.Begin(SceneManager.GetActiveScene().name, 0.05f, 0.35f);
        }

        private void HandleReturnToLevelSelectionRequested()
        {
            // Leaving the final chamber unfinished resolves Ending B (Erasure) per STORY_BIBLE.md section 10.
            if (reserveController != null && !reserveController.IsResolved && !chamberCompleted)
            {
                reserveController.TriggerErasureEnding(true);
                return;
            }
            ReturnToMainMenu();
        }

        public void ReturnToMainMenu()
        {
            SimulationAudio.PlayMenuClick();
            Time.timeScale = 1f;
            MainMenuController.RequestOpenLevelSelectOnLoad(SceneManager.GetActiveScene().name);
            SceneTransition.Begin("MainMenu", 0.05f, 0.40f);
        }

        private void RefreshTargetAndPrompt(bool force)
        {
            if (targetCard == null || targetNameLabel == null) return;

            if (isPaused || chamberCompleted || SimulationInputLock.IsIntroLocked)
            {
                if (force || lastTargetVisible)
                {
                    lastTargetVisible = false;
                    targetCard.AddToClassList("target-card--hidden");
                }
                return;
            }

            InteractableObject activeObj = null;
            if (carryController != null && carryController.IsCarrying)
                activeObj = carryController.CarriedObject;
            else if (telekinesisController != null && telekinesisController.HasTether)
                activeObj = telekinesisController.TetheredObject;
            else if (interactor != null && interactor.HasTarget)
                activeObj = interactor.CurrentTarget;

            bool showTargetCard = activeObj != null;
            string objName = showTargetCard ? activeObj.displayName : string.Empty;
            string weightText = string.Empty;
            if (showTargetCard)
            {
                weightText = (activeObj.CanBePickedUp && activeObj.Body != null)
                    ? L.T("ui.hud.target.weight", activeObj.Body.mass)
                    : L.T("ui.hud.target.static");
            }
            string rotationText = showTargetCard
                ? L.T("ui.hud.target.rotation", Mathf.Repeat(Mathf.Round(activeObj.transform.eulerAngles.y), 360f))
                : string.Empty;
            string fragilityText = showTargetCard
                ? L.T("ui.hud.target.fragility", activeObj.FragilityReadout)
                : string.Empty;

            if (!force &&
                showTargetCard == lastTargetVisible &&
                objName == lastTargetName &&
                weightText == lastTargetWeight &&
                rotationText == lastTargetRotation &&
                fragilityText == lastTargetFragility)
            {
                return;
            }

            lastTargetVisible = showTargetCard;
            lastTargetName = objName;
            lastTargetWeight = weightText;
            lastTargetRotation = rotationText;
            lastTargetFragility = fragilityText;

            targetCard.EnableInClassList("target-card--hidden", !showTargetCard);
            if (!showTargetCard) return;

            targetNameLabel.text = objName;
            if (targetMetaLabel != null)
            {
                bool hasWeight = !string.IsNullOrEmpty(weightText);
                targetMetaLabel.style.display = hasWeight ? DisplayStyle.Flex : DisplayStyle.None;
                if (hasWeight) targetMetaLabel.text = weightText;
            }
            if (targetRotationLabel != null)
            {
                bool hasRotation = !string.IsNullOrEmpty(rotationText);
                targetRotationLabel.style.display = hasRotation ? DisplayStyle.Flex : DisplayStyle.None;
                if (hasRotation) targetRotationLabel.text = rotationText;
            }
            if (targetFragilityLabel != null)
            {
                targetFragilityLabel.text = fragilityText;
                Color fragColor = activeObj.Integrity == ObjectIntegrity.Broken
                    ? PaletteSettings.Red
                    : (activeObj.Integrity == ObjectIntegrity.Cracked ? PaletteSettings.Yellow : PaletteSettings.Subtext0);
                targetFragilityLabel.style.color = fragColor;
            }
        }

        private static void RegisterInteractiveHover(VisualElement el)
        {
            if (el == null) return;
            el.RegisterCallback<PointerEnterEvent>(_ => interactiveHoverCount++);
            el.RegisterCallback<PointerLeaveEvent>(_ => interactiveHoverCount = Mathf.Max(0, interactiveHoverCount - 1));
        }
    }
}
