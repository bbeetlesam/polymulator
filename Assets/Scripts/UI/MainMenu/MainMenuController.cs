using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.UIElements;

namespace Polymulator
{
    /// <summary>
    /// Controls the POLYMULATOR Title Screen, Chapter Index, Settings modal, and direct
    /// chamber launch transition. The 3D diorama is reserved for chamber launch.
    /// </summary>
    [RequireComponent(typeof(UIDocument))]
    public sealed partial class MainMenuController : MonoBehaviour
    {
        private enum MenuState { Title, LevelMenu, PortalLaunch, Done }

        private const int ChapterCount = 5;

        [SerializeField] private string levelSceneFormat = "Level{0}.{1}";
        [SerializeField] private float portalLaunchDuration = 0.44f;

        private UIDocument uiDocument;
        private VisualElement boundRoot;
        private VisualElement menuRoot;
        private ModalController modal;
        private VisualElement terminalView;
        private MainMenuCameraOrbit cameraOrbit;
        private GameObject dioramaEnvironment;
        private GameObject showcaseRect;
        private GameObject showcaseVfx;

        private enum RingTransition { None, ToLevel, ToMenu }

        private RingTransition ringTransition;
        private float ringTransitionElapsed;
        private float ringTransitionDuration;
        private float ringStageDuration = 0.08f;

        private MenuState state = MenuState.Title;
        private int currentChapter = 1;
        private int currentLevel = 1;
        private int selectedChapter = 1;
        private int selectedLevel = 1;
        private bool settingsOpen;
        private bool shutdownConfirming;
        private bool shutdownExiting;
        private float shutdownExitElapsed;

        private float portalStartTime;
        private string portalSceneName;
        private bool portalSceneDispatched;

        private void Awake()
        {
            Time.timeScale = 1f;
            UnityEngine.Cursor.lockState = CursorLockMode.None;
            UnityEngine.Cursor.visible = true;

            EnsureEventSystem();
            SimulationSettings.ApplyAudioVolume();
            SimulationAudio.EnsureInstance();
            uiDocument = GetComponent<UIDocument>();
            cameraOrbit = Object.FindFirstObjectByType<MainMenuCameraOrbit>();
            dioramaEnvironment = GameObject.Find("Diorama Environment");
            showcaseRect = GameObject.Find("Showcase Rect");
            showcaseVfx = GameObject.Find("Showcase VFX Services");
            ApplyMenuWorldVisibility();

            RefreshCurrentProgress();
            selectedChapter = currentChapter;
            selectedLevel = currentLevel;
            LoadLevelCatalogTitles();
        }

        private void ApplyMenuWorldVisibility()
        {
            bool hideWorld = state == MenuState.Title || state == MenuState.LevelMenu;
            if (dioramaEnvironment != null) dioramaEnvironment.SetActive(!hideWorld);
            if (showcaseRect != null) showcaseRect.SetActive(!hideWorld);
            if (showcaseVfx != null) showcaseVfx.SetActive(!hideWorld);
        }

        private void OnEnable()
        {
            L.OnLanguageChanged += RefreshLocalizedMenuText;
            TryBindAndRefresh();
        }

        private void OnDisable()
        {
            L.OnLanguageChanged -= RefreshLocalizedMenuText;
        }

        private void Start()
        {
            TryBindAndRefresh();
        }

        private void EnsureEventSystem()
        {
            EventSystem es = Object.FindFirstObjectByType<EventSystem>();
            if (es == null)
            {
                GameObject esGo = new GameObject("EventSystem");
                es = esGo.AddComponent<EventSystem>();
            }

            // Input System package requires InputSystemUIInputModule for runtime pointer and keyboard events.
            StandaloneInputModule legacy = es.GetComponent<StandaloneInputModule>();
            if (legacy != null) Destroy(legacy);
            if (es.GetComponent<InputSystemUIInputModule>() == null)
                es.gameObject.AddComponent<InputSystemUIInputModule>();
        }

        private void TryBindAndRefresh()
        {
            if (uiDocument == null) uiDocument = GetComponent<UIDocument>();
            if (uiDocument == null || uiDocument.rootVisualElement == null) return;
            if (boundRoot == uiDocument.rootVisualElement) return;

            BindUI();
            RebuildRadialCampaign();
            if (state == MenuState.Title)
            {
                ShowTitleView();
                terminalView?.AddToClassList("terminal-view--idle");
                if (campaignRadial != null) campaignRadial.pickingMode = PickingMode.Ignore;
                OnMenuArcChanged(0);
            }
            ApplySettingsValuesToUI();
            UpdateTitleAndMetaLabels();
            ShowEmptyPreview();
            if (state == MenuState.Title) menuRadial?.Focus();
        }

        private static void BindTopActionButton(Button button)
        {
            if (button == null) return;
            button.focusable = false;
            button.RegisterCallback<PointerEnterEvent>(_ => SimulationAudio.PlayMenuHover());
        }

        private void BindUI()
        {
            VisualElement root = uiDocument.rootVisualElement;
            boundRoot = root;
            modal = new ModalController();
            modal.Bind(root);
            menuRoot = root.Q<VisualElement>("menu-root");
            terminalView = root.Q<VisualElement>("terminal-view");
            ApplyReduceMotionClass();

            titleView = root.Q<VisualElement>("title-view");
            menuRadial = root.Q<MainMenuRadialSelector>("menu-radial");
            menuCenterIcon = root.Q<UiVectorIcon>("menu-center-icon");
            for (int i = 0; i < menuArcLabels.Length; i++)
                menuArcLabels[i] = root.Q<Label>("menu-arc-label-" + i);
            RefreshArcLabelText();
            menuTitle = root.Q<VisualElement>("menu-title");
            shutdownPrompt = root.Q<VisualElement>("shutdown-prompt");
            shutdownPromptLabel = root.Q<Label>("shutdown-prompt-label");
            shutdownCancelKey = root.Q<Label>("shutdown-cancel-key");
            shutdownConfirmKey = root.Q<Label>("shutdown-confirm-key");
            titleProgressLabel = root.Q<Label>("title-progress-label");
            btnEnter = root.Q<Button>("btn-enter");
            btnEnterLabel = root.Q<Label>("btn-enter-label");
            btnChapters = root.Q<Button>("btn-chapters");
            btnTitleShowcase = root.Q<Button>("btn-title-showcase");
            btnTitleSettings = root.Q<Button>("btn-title-settings");
            btnShutdown = root.Q<Button>("btn-shutdown");
            btnCredits = root.Q<Button>("btn-credits");
            BindTopActionButton(btnCredits);
            titleNavButtons = new[] { btnEnter, btnChapters, btnTitleShowcase, btnTitleSettings, btnShutdown };

            ribbonView = root.Q<VisualElement>("ribbon-view");
            if (ribbonView != null) ribbonView.pickingMode = PickingMode.Ignore;
            ribbonMetaLabel = root.Q<Label>("ribbon-meta-label");
            campaignRadial = root.Q<CampaignRadialSelector>("campaign-radial");
            if (campaignRadial != null) ringStageDuration = campaignRadial.RevealDuration;
            btnRibbonSettings = root.Q<Button>("btn-ribbon-settings");
            btnRibbonBack = root.Q<Button>("btn-ribbon-back");
            BindTopActionButton(btnRibbonSettings);
            BindTopActionButton(btnRibbonBack);

            chamberPreviewCard = root.Q<VisualElement>("chamber-preview-card");
            chapterFooterLabel = root.Q<Label>("chapter-footer-label");
            previewTitleLabel = root.Q<Label>("preview-title-label");
            for (int i = 0; i < previewStars.Length; i++) previewStars[i] = root.Q<UiVectorIcon>("preview-star-" + i);
            previewMemoryLabel = root.Q<Label>("preview-memory-label");
            previewEmptyLabel = root.Q<Label>("preview-empty-label");
            btnPreviewLaunch = root.Q<Button>("btn-preview-launch");
            previewLaunchLabel = root.Q<Label>("preview-launch-label");
            previewLaunchIcon = root.Q<UiVectorIcon>("preview-launch-icon");
            if (btnPreviewLaunch != null) btnPreviewLaunch.focusable = false;

            settingsContent = root.Q<VisualElement>("settings-content");
            creditsContent = root.Q<VisualElement>("credits-content");
            btnCreditsClose = root.Q<Button>("btn-credits-close");
            btnCreditsGithub = root.Q<Button>("btn-credits-github");
            btnCreditsItch = root.Q<Button>("btn-credits-itch");
            if (settingsContent != null) settingsContent.style.display = DisplayStyle.None;
            if (creditsContent != null) creditsContent.style.display = DisplayStyle.None;
            sliderVolume = root.Q<Slider>("slider-volume");
            valVolume = root.Q<Label>("val-volume");
            sliderSensitivity = root.Q<Slider>("slider-sensitivity");
            valSensitivity = root.Q<Label>("val-sensitivity");
            toggleReduceMotion = root.Q<Toggle>("toggle-reduce-motion");
            btnLanguage = root.Q<Button>("btn-language");
            btnResetSave = root.Q<Button>("btn-reset-save");
            btnSettingsClose = root.Q<Button>("btn-settings-close");

            for (int i = 0; i < titleNavButtons.Length; i++)
            {
                int idx = i;
                Button b = titleNavButtons[i];
                if (b == null) continue;
                b.RegisterCallback<PointerEnterEvent>(_ =>
                {
                    focusedTitleIndex = idx;
                    SimulationAudio.PlayMenuHover();
                });
                b.RegisterCallback<FocusInEvent>(_ => focusedTitleIndex = idx);
            }

            if (btnEnter != null) btnEnter.clicked += LaunchActiveChamberFromTitle;
            if (btnChapters != null) btnChapters.clicked += OpenChapterIndex;
            if (btnTitleShowcase != null) btnTitleShowcase.clicked += LaunchShowcase;
            if (btnTitleSettings != null) btnTitleSettings.clicked += () => OpenSettings(btnTitleSettings);
            if (btnShutdown != null) btnShutdown.clicked += BeginShutdown;
            if (btnCredits != null) btnCredits.clicked += () => OpenCredits(btnCredits);
            if (btnCreditsClose != null) btnCreditsClose.clicked += CloseCredits;
            if (btnCreditsGithub != null) btnCreditsGithub.clicked += OpenGithubLink;
            if (btnCreditsItch != null) btnCreditsItch.clicked += OpenItchLink;

            if (menuRadial != null)
            {
                menuRadial.PreviewChanged += OnMenuArcChanged;
                menuRadial.Activated += OnMenuArcActivated;
            }

            if (btnRibbonSettings != null) btnRibbonSettings.clicked += () => OpenSettings(btnRibbonSettings);
            if (btnRibbonBack != null) btnRibbonBack.clicked += ReturnToTitle;
            if (btnSettingsClose != null) btnSettingsClose.clicked += CloseSettings;
            if (btnLanguage != null) btnLanguage.clicked += ToggleLanguage;
            if (btnResetSave != null) btnResetSave.clicked += HandleResetSaveClicked;
            if (btnPreviewLaunch != null) btnPreviewLaunch.clicked += LaunchSelectedChamber;

            if (campaignRadial != null)
            {
                campaignRadial.PreviewChanged += OnRadialPreviewChanged;
                campaignRadial.LevelLaunched += LaunchLevel;
                campaignRadial.LevelRejected += RejectLevelSelection;
                campaignRadial.HighlightCleared += ShowEmptyPreview;
            }

            if (sliderVolume != null) sliderVolume.RegisterValueChangedCallback(evt =>
            {
                SimulationSettings.MasterVolume = evt.newValue / 100f;
                if (valVolume != null) valVolume.text = Mathf.RoundToInt(evt.newValue) + "%";
            });
            if (sliderSensitivity != null) sliderSensitivity.RegisterValueChangedCallback(evt =>
            {
                SimulationSettings.CameraSensitivity = evt.newValue / 100f;
                if (valSensitivity != null) valSensitivity.text = (evt.newValue / 100f).ToString("0.0") + "x";
            });
            if (toggleReduceMotion != null) toggleReduceMotion.RegisterValueChangedCallback(evt =>
            {
                SimulationSettings.ReduceMotion = evt.newValue;
                ApplyReduceMotionClass();
                SimulationAudio.PlayMenuHover();
            });
        }

        private static readonly UiIconKind[] MenuIcons =
        {
            UiIconKind.Play, UiIconKind.Settings, UiIconKind.Flexible, UiIconKind.Power
        };

        private static readonly string[] MenuLabelKeys =
        {
            "ui.menu.radial.train", "ui.menu.radial.settings",
            "ui.menu.radial.sandbox", "ui.menu.radial.quit"
        };

        private void LoadLevelCatalogTitles()
        {
            for (int c = 1; c <= ChapterCount; c++)
            {
                int count = SimulationProgress.GetLevelsInChapter(c);
                for (int l = 1; l <= count; l++)
                {
                    string scene = LevelSceneName(c, l);
                    LevelInfo info = Resources.Load<LevelInfo>("Levels/" + scene);
                    if (info != null && !string.IsNullOrEmpty(info.Title))
                    {
                        levelTitles[c, l] = info.Title;
                        continue;
                    }
                    for (int k = 0; k < SimulationProgress.Catalog.Length; k++)
                    {
                        if (SimulationProgress.Catalog[k].chapter == c && SimulationProgress.Catalog[k].level == l)
                        {
                            levelTitles[c, l] = SimulationProgress.CampaignTitle(SimulationProgress.Catalog[k]);
                            break;
                        }
                    }
                }
            }
        }

        private void ApplyReduceMotionClass()
        {
            if (menuRoot != null)
                menuRoot.EnableInClassList("menu-root--reduce-motion", SimulationSettings.ReduceMotion);
        }

        private float RevealDuration => Mathf.Max(0.01f, ringStageDuration);

        private void BeginMenuToLevelTransition()
        {
            if (state != MenuState.Title || settingsOpen || ringTransition != RingTransition.None) return;
            SimulationAudio.PlayMenuClick();
            ringTransition = RingTransition.ToLevel;
            ringTransitionElapsed = 0f;
            ringTransitionDuration = RevealDuration;
            menuTitle?.AddToClassList("menu-title--offscreen");
            if (titleView != null) titleView.pickingMode = PickingMode.Ignore;
            if (menuRadial != null) menuRadial.pickingMode = PickingMode.Ignore;
        }

        private void BeginLevelToMenuTransition()
        {
            if (state != MenuState.LevelMenu || ringTransition != RingTransition.None) return;
            SimulationAudio.PlayMenuHover();
            ringTransition = RingTransition.ToMenu;
            ringTransitionElapsed = 0f;
            ringTransitionDuration = RevealDuration;
            if (campaignRadial != null) campaignRadial.pickingMode = PickingMode.Ignore;
        }

        private void TickRingTransition(float deltaTime, bool reduceMotion)
        {
            if (ringTransition == RingTransition.None) return;
            ringTransitionElapsed += deltaTime;
            float t = reduceMotion ? 1f : Mathf.Clamp01(ringTransitionElapsed / Mathf.Max(0.01f, ringTransitionDuration));
            float eased = t * t * (3f - 2f * t);

            if (ringTransition == RingTransition.ToLevel)
            {
                float s = Mathf.Lerp(1f, 0f, eased);
                if (menuRadial != null)
                {
                    menuRadial.style.scale = new Scale(new Vector2(s, s));
                    menuRadial.style.opacity = 1f - eased;
                }
                if (titleView != null) titleView.style.opacity = 1f - eased;
                if (t >= 1f)
                {
                    ringTransition = RingTransition.None;
                    OpenChapterIndexNow();
                }
                return;
            }

            float levelScale = Mathf.Lerp(1f, 0f, eased);
            if (terminalView != null)
            {
                terminalView.style.scale = new Scale(new Vector2(levelScale, levelScale));
                terminalView.style.opacity = 1f - eased;
            }
            if (t >= 1f)
            {
                ringTransition = RingTransition.None;
                FinishLevelToMenu();
            }
        }

        private void Update()
        {
            if (boundRoot == null) TryBindAndRefresh();

            float revealDuration = RevealDuration;
            campaignRadial?.Tick(Time.unscaledDeltaTime, SimulationSettings.ReduceMotion);
            if (state == MenuState.Title && ringTransition == RingTransition.None)
                menuRadial?.Tick(Time.unscaledDeltaTime, SimulationSettings.ReduceMotion, revealDuration);
            TickRingTransition(Time.unscaledDeltaTime, SimulationSettings.ReduceMotion);
            TickMenuIcon(Time.unscaledDeltaTime, SimulationSettings.ReduceMotion);
            TickMenuArcLabels();
            TickShutdownIcon(Time.unscaledDeltaTime, SimulationSettings.ReduceMotion);
            TickShutdownExit(Time.unscaledDeltaTime, SimulationSettings.ReduceMotion);
            HandleKeyboard();

            if (state == MenuState.PortalLaunch)
                UpdateStaticPortalLaunch();

            if (resetConfirmUntil > 0f && Time.unscaledTime > resetConfirmUntil)
            {
                resetConfirmUntil = 0f;
                if (btnResetSave != null) btnResetSave.text = L.T("ui.menu.settings.reset");
            }
        }

        private void HandleKeyboard()
        {
            Keyboard kb = Keyboard.current;
            if (kb == null) return;

            if (settingsOpen)
            {
                if (kb.escapeKey.wasPressedThisFrame) CloseSettings();
                return;
            }

            if (creditsOpen)
            {
                if (kb.escapeKey.wasPressedThisFrame) CloseCredits();
                return;
            }

            if (shutdownConfirming)
            {
                if (kb.escapeKey.wasPressedThisFrame) CancelShutdown();
                else if (kb.enterKey.wasPressedThisFrame || kb.numpadEnterKey.wasPressedThisFrame) ConfirmShutdown();
                return;
            }

            if (shutdownExiting || ringTransition != RingTransition.None) return;

            if (state == MenuState.Title)
            {
                if (kb.leftArrowKey.wasPressedThisFrame || kb.aKey.wasPressedThisFrame)
                {
                    menuRadial?.MoveSelection(-1);
                }
                else if (kb.rightArrowKey.wasPressedThisFrame || kb.dKey.wasPressedThisFrame)
                {
                    menuRadial?.MoveSelection(1);
                }
                else if (kb.enterKey.wasPressedThisFrame || kb.numpadEnterKey.wasPressedThisFrame || kb.spaceKey.wasPressedThisFrame)
                {
                    menuRadial?.ActivateSelected();
                }
                return;
            }

            if (state != MenuState.LevelMenu) return;

            if (kb.f9Key.wasPressedThisFrame)
                ExecuteResetProgress();
            else if (kb.escapeKey.wasPressedThisFrame)
                ReturnToTitle();
            else
                HandleRadialKeyboard(kb);
        }

        private void LaunchActiveChamberFromTitle()
        {
            if (state != MenuState.Title || settingsOpen) return;
            selectedChapter = currentChapter;
            selectedLevel = currentLevel;
            LaunchChamber(LevelSceneName(currentChapter, currentLevel));
        }

        private void OpenChapterIndex()
        {
            BeginMenuToLevelTransition();
        }

        private void LaunchChamber(string sceneName)
        {
            if (state == MenuState.PortalLaunch || state == MenuState.Done) return;
            state = MenuState.PortalLaunch;
            portalSceneName = sceneName;
            portalStartTime = Time.unscaledTime;
            portalSceneDispatched = false;

            ApplyMenuWorldVisibility();
            if (campaignRadial != null) campaignRadial.pickingMode = PickingMode.Ignore;
            SimulationAudio.PlayModeSwitch(true);
            SimulationVFX.PlaySpawnAperture(new Vector3(-0.7f, 0.3f, -0.5f), ChapterAccentColor(selectedChapter));
            SimulationVisualBridge.TriggerFloorRipple(new Vector3(-0.7f, 0f, -0.5f), ChapterAccentColor(selectedChapter), 8.5f, 1.3f, 0.65f);

            HideTitleView();
            if (ribbonView != null)
            {
                CancelRibbonFade();
                ribbonView.RemoveFromClassList("ribbon-view--hidden");
                ribbonView.AddToClassList("ribbon-view--fading");
            }
        }

        private void CancelRibbonFade()
        {
            if (ribbonFadeSchedule == null) return;
            ribbonFadeSchedule.Pause();
            ribbonFadeSchedule = null;
        }

        private void UpdateStaticPortalLaunch()
        {
            float duration = SimulationSettings.ReduceMotion ? 0.08f : Mathf.Max(0.24f, portalLaunchDuration);
            float elapsed = Time.unscaledTime - portalStartTime;
            float camProgress = Mathf.Clamp01(elapsed / duration);
            float eased = 1f - Mathf.Pow(1f - camProgress, 3f);

            if (cameraOrbit != null)
                cameraOrbit.SetPortalDive(eased);

            if (!portalSceneDispatched && elapsed >= duration)
            {
                portalSceneDispatched = true;
                state = MenuState.Done;
                Texture2D staticSnapshot = CaptureRearRectCameraSnapshot();
                StaticPortalTransition.Begin(portalSceneName, staticSnapshot, 0.05f, 0.26f);
            }
        }

        private static Texture2D CaptureRearRectCameraSnapshot()
        {
            Camera cam = Camera.main;
            if (cam == null) cam = Object.FindFirstObjectByType<Camera>();
            if (cam == null) return null;

            int width = Mathf.Clamp(Screen.width, 640, 1920);
            int height = Mathf.Clamp(Screen.height, 360, 1080);

            RenderTexture rt = RenderTexture.GetTemporary(width, height, 24, RenderTextureFormat.Default);
            RenderTexture prevTarget = cam.targetTexture;
            RenderTexture prevActive = RenderTexture.active;

            Texture2D capture = null;
            try
            {
                cam.targetTexture = rt;
                cam.Render();
                RenderTexture.active = rt;

                capture = new Texture2D(width, height, TextureFormat.RGB24, false);
                capture.ReadPixels(new Rect(0, 0, width, height), 0, 0);
                capture.Apply(false, false);
            }
            finally
            {
                cam.targetTexture = prevTarget;
                RenderTexture.active = prevActive;
                RenderTexture.ReleaseTemporary(rt);
            }
            return capture;
        }

        private static Color ChapterAccentColor(int chapter)
        {
            switch (chapter)
            {
                case 1: return PaletteSettings.Sapphire;
                case 2: return PaletteSettings.Lavender;
                case 3: return PaletteSettings.Peach;
                case 4: return PaletteSettings.Teal;
                default: return PaletteSettings.Rosewater;
            }
        }

        private void RefreshLocalizedMenuText()
        {
            if (uiDocument == null || boundRoot == null)
            {
                TryBindAndRefresh();
                return;
            }

            LoadLevelCatalogTitles();
            UpdateTitleAndMetaLabels();
            bool wasActive = campaignRadial != null && campaignRadial.HasActiveHighlight;
            RebuildRadialCampaign();
            if (wasActive && campaignRadial != null)
            {
                campaignRadial.SetFocus(previewChapter, previewLevel, true);
                UpdatePreviewCard(previewChapter, previewLevel);
                UpdateChapterFooter(previewChapter);
                UpdateRadialCenter(previewChapter);
            }
            else
            {
                ShowEmptyPreview();
            }
            RefreshArcLabelText();
            ApplySettingsValuesToUI();
        }

        private void ReturnToTitle()
        {
            BeginLevelToMenuTransition();
        }

        private void FinishLevelToMenu()
        {
            if (state != MenuState.LevelMenu) return;
            state = MenuState.Title;
            if (terminalView != null)
            {
                terminalView.AddToClassList("terminal-view--idle");
                terminalView.style.display = DisplayStyle.None;
                terminalView.style.opacity = 0f;
            }
            if (campaignRadial != null) campaignRadial.pickingMode = PickingMode.Ignore;
            ApplyMenuWorldVisibility();
            if (ribbonView != null)
            {
                CancelRibbonFade();
                ribbonView.AddToClassList("ribbon-view--fading");
                ribbonFadeSchedule = ribbonView.schedule.Execute(() =>
                {
                    ribbonFadeSchedule = null;
                    ribbonView.AddToClassList("ribbon-view--hidden");
                }).StartingIn(200);
            }
            ShowTitleView();
            menuRadial?.SetActive(0);
            OnMenuArcChanged(0);
            menuRadial?.Focus();
        }

        private void BeginShutdown()
        {
            if (state != MenuState.Title || settingsOpen || shutdownConfirming || shutdownExiting) return;
            SimulationAudio.PlayMenuClick();
            menuRadial?.SetActive(3);
            shutdownConfirming = true;
            menuRadial?.BeginShutdownConfirm();
            BeginShutdownIcon();
            ShowShutdownPrompt();
        }

        private void CancelShutdown()
        {
            if (!shutdownConfirming) return;
            shutdownConfirming = false;
            menuRadial?.CancelShutdownConfirm();
            CancelShutdownIcon();
            HideShutdownPrompt();
            SimulationAudio.PlayMenuHover();
        }

        private void ConfirmShutdown()
        {
            if (!shutdownConfirming) return;
            shutdownConfirming = false;
            shutdownExiting = true;
            shutdownExitElapsed = 0f;
            menuRadial?.BeginShutdownExit();
            SimulationAudio.PlayMenuClick();
        }

        private void TickShutdownExit(float deltaTime, bool reduceMotion)
        {
            if (!shutdownExiting) return;
            float duration = Mathf.Max(0.01f, 4f * RevealDuration);
            shutdownExitElapsed += deltaTime;
            float t = reduceMotion ? 1f : Mathf.Clamp01(shutdownExitElapsed / duration);

            if (menuCenterIcon != null) menuCenterIcon.style.opacity = 1f - t;
            if (menuTitle != null) menuTitle.style.opacity = 1f - t;
            if (shutdownPrompt != null) shutdownPrompt.style.opacity = 1f - t;
            for (int i = 0; i < menuArcLabels.Length; i++)
            {
                if (menuArcLabels[i] != null) menuArcLabels[i].style.opacity = 1f - t;
            }

            if (t >= 1f)
            {
                shutdownExiting = false;
                state = MenuState.Done;
                SceneTransition.Quit(0.18f, 0.35f);
            }
        }

        private string LevelSceneName(int chapter, int level) => string.Format(levelSceneFormat, chapter, level);
    }
}
