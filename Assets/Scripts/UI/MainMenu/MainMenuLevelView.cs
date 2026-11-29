using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace Polymulator
{
    public sealed partial class MainMenuController
    {
        // Level selection view behaviour: campaign radial, preview, keyboard and launch wiring.
        private VisualElement ribbonView;
        private IVisualElementScheduledItem ribbonFadeSchedule;
        private Label ribbonMetaLabel;
        private CampaignRadialSelector campaignRadial;
        private Button btnRibbonSettings;
        private Button btnRibbonBack;

        private VisualElement chamberPreviewCard;
        private Label chapterFooterLabel;
        private Label previewTitleLabel;
        private readonly UiVectorIcon[] previewStars = new UiVectorIcon[3];
        private Label previewMemoryLabel;
        private Label previewEmptyLabel;
        private Button btnPreviewLaunch;
        private Label previewLaunchLabel;
        private UiVectorIcon previewLaunchIcon;
        private int previewChapter = 1;
        private int previewLevel = 1;
        private readonly string[,] levelTitles = new string[ChapterCount + 1, 5];
        private readonly List<Vector2Int> keyboardLevels = new List<Vector2Int>();

        private void OnRadialPreviewChanged(int chapter, int level)
        {
            previewChapter = chapter;
            previewLevel = level;
            UpdatePreviewCard(chapter, level);
            UpdateChapterFooter(chapter);
            UpdateRadialCenter(chapter);
            SimulationAudio.PlayMenuHover();
        }



        private void UpdateChapterFooter(int chapter)
        {
            if (chapterFooterLabel == null) return;
            string theme = chapter > 0 && chapter < SimulationProgress.ChapterNames.Length
                ? SimulationProgress.ChapterName(chapter) : L.T("ui.menu.archive_short");
            chapterFooterLabel.text = L.T("ui.menu.chapter_footer", chapter, theme);
        }



        private void ShowEmptyPreview()
        {
            UpdateChapterFooter(currentChapter);
            if (chamberPreviewCard != null) chamberPreviewCard.style.display = DisplayStyle.None;
            if (previewEmptyLabel != null) previewEmptyLabel.style.display = DisplayStyle.Flex;
            campaignRadial?.SetCenterNumber(currentChapter.ToString());
        }



        private void UpdateRadialCenter(int chapter)
        {
            campaignRadial?.SetCenterNumber(chapter.ToString());
        }



        private void UpdatePreviewCard(int chapter, int level)
        {
            if (chamberPreviewCard != null) chamberPreviewCard.style.display = DisplayStyle.Flex;
            if (previewEmptyLabel != null) previewEmptyLabel.style.display = DisplayStyle.None;

            string sceneName = LevelSceneName(chapter, level);
            bool unlocked = SimulationProgress.IsUnlocked(chapter, level);
            bool cleared = SimulationProgress.IsCleared(sceneName);
            string title = levelTitles[chapter, level];
            if (string.IsNullOrEmpty(title)) title = L.T("ui.menu.room_fallback", chapter, level);
            Color chapColor = ChapterAccentColor(chapter);

            if (previewTitleLabel != null)
                previewTitleLabel.text = L.T("ui.menu.preview.title", chapter, level, title);

            int stars = cleared ? Mathf.Clamp(SimulationProgress.GetStars(sceneName), 0, 3) : 0;
            for (int i = 0; i < previewStars.Length; i++)
            {
                UiVectorIcon star = previewStars[i];
                if (star == null) continue;
                star.IconKind = i < stars ? UiIconKind.StarFilled : UiIconKind.StarOutline;
                star.SetTint(i < stars ? PaletteSettings.Green : PaletteSettings.Yellow);
            }

            bool hasMemory = unlocked && SimulationProgress.HasFragment(sceneName);
            if (previewMemoryLabel != null)
                previewMemoryLabel.style.display = hasMemory ? DisplayStyle.Flex : DisplayStyle.None;

            if (btnPreviewLaunch != null)
            {
                btnPreviewLaunch.style.display = DisplayStyle.Flex;
                btnPreviewLaunch.SetEnabled(unlocked);
                btnPreviewLaunch.style.backgroundColor = unlocked ? chapColor : PaletteSettings.Surface1;
                btnPreviewLaunch.style.color = unlocked ? PaletteSettings.Crust : PaletteSettings.Subtext0;
                if (previewLaunchIcon != null)
                {
                    previewLaunchIcon.IconKind = unlocked ? UiIconKind.Play : UiIconKind.Lock;
                    previewLaunchIcon.SetTint(unlocked ? PaletteSettings.Crust : PaletteSettings.TextPrimary);
                }
                if (previewLaunchLabel != null)
                    previewLaunchLabel.text = cleared
                        ? L.T("ui.menu.preview.launch.replay")
                        : (unlocked ? L.T("ui.menu.preview.launch.start") : L.T("ui.menu.preview.launch.locked"));
            }
        }



        private void RejectLevelSelection()
        {
            SimulationAudio.PlayAnchorReject(Vector3.zero);
        }



        private void LaunchLevel(int chapter, int level)
        {
            if (!SimulationProgress.IsUnlocked(chapter, level))
            {
                RejectLevelSelection();
                return;
            }

            selectedChapter = chapter;
            selectedLevel = level;
            previewChapter = chapter;
            previewLevel = level;
            campaignRadial?.SetSelection(chapter, level);
            SimulationAudio.PlayMenuClick();
            LaunchChamber(LevelSceneName(chapter, level));
        }



        private void HandleRadialKeyboard(Keyboard kb)
        {
            if (campaignRadial == null) return;

            bool right = kb.rightArrowKey.wasPressedThisFrame || kb.dKey.wasPressedThisFrame;
            bool horizontal = right || kb.leftArrowKey.wasPressedThisFrame || kb.aKey.wasPressedThisFrame;
            bool up = kb.upArrowKey.wasPressedThisFrame || kb.wKey.wasPressedThisFrame;
            bool down = kb.downArrowKey.wasPressedThisFrame || kb.sKey.wasPressedThisFrame;
            bool confirm = kb.enterKey.wasPressedThisFrame || kb.numpadEnterKey.wasPressedThisFrame;

            if (!campaignRadial.HasActiveHighlight && !horizontal && !up && !down) return;

            if (!campaignRadial.HasActiveHighlight)
            {
                campaignRadial.SetFocus(currentChapter, currentLevel, true);
                return;
            }

            int chapter = campaignRadial.ActiveChapterIndex;
            int level = campaignRadial.ActiveLevelIndex;

            if (horizontal && keyboardLevels.Count > 0)
            {
                int index = -1;
                for (int i = 0; i < keyboardLevels.Count; i++)
                {
                    if (keyboardLevels[i].x == chapter && keyboardLevels[i].y == level)
                    {
                        index = i;
                        break;
                    }
                }
                if (index < 0) return;

                int next = index + (right ? 1 : -1);
                if (next < 0 || next >= keyboardLevels.Count) return;
                Vector2Int target = keyboardLevels[next];
                if (!SimulationProgress.IsUnlocked(target.x, target.y)) return;
                campaignRadial.SetFocus(target.x, target.y, true);
                return;
            }

            if (up || down)
            {
                int nextChapter = chapter + (down ? 1 : -1);
                if (nextChapter < 1 || nextChapter > ChapterCount) return;
                Vector2Int target = KeyboardLevelForChapter(nextChapter);
                if (!SimulationProgress.IsUnlocked(target.x, target.y)) return;
                campaignRadial.SetFocus(target.x, target.y, true);
                return;
            }

            if (confirm && chapter > 0 && level > 0)
                LaunchLevel(chapter, level);
        }



        private void RebuildRadialCampaign()
        {
            if (campaignRadial == null) return;

            var chapters = new List<CampaignRadialChapter>();
            for (int c = 1; c <= ChapterCount; c++)
            {
                var chapter = new CampaignRadialChapter { Index = c };

                int count = SimulationProgress.GetLevelsInChapter(c);
                for (int l = 1; l <= count; l++)
                {
                    string sceneName = LevelSceneName(c, l);
                    bool unlocked = SimulationProgress.IsUnlocked(c, l);
                    bool cleared = SimulationProgress.IsCleared(sceneName);
                    if (cleared) chapter.ClearedCount++;

                    chapter.Levels.Add(new CampaignRadialLevel
                    {
                        Chapter = c,
                        Level = l,
                        Code = c + "." + l,
                        Unlocked = unlocked,
                        Cleared = cleared,
                        Current = c == currentChapter && l == currentLevel && !cleared,
                        Stars = cleared ? SimulationProgress.GetStars(sceneName) : 0
                    });
                }

                chapters.Add(chapter);
            }

            campaignRadial.SetCampaign(chapters, currentChapter, currentLevel);
            campaignRadial.SetSelection(selectedChapter, selectedLevel);
        }



        private void RefreshCurrentProgress()
        {
            var highest = SimulationProgress.GetHighestUnlocked();
            currentChapter = highest.chapter;
            currentLevel = highest.level;
            RebuildKeyboardLevels();
        }



        private void RebuildKeyboardLevels()
        {
            keyboardLevels.Clear();
            SimulationProgress.CampaignEntry[] catalog = SimulationProgress.Catalog;
            for (int i = 0; i < catalog.Length; i++)
                keyboardLevels.Add(new Vector2Int(catalog[i].chapter, catalog[i].level));
        }



        private Vector2Int KeyboardLevelForChapter(int chapter)
        {
            for (int i = 0; i < keyboardLevels.Count; i++)
            {
                if (keyboardLevels[i].x == chapter) return keyboardLevels[i];
            }
            return new Vector2Int(chapter, 1);
        }



        private void OpenChapterIndexNow()
        {
            if (state != MenuState.Title) return;
            state = MenuState.LevelMenu;

            if (terminalView != null)
            {
                terminalView.RemoveFromClassList("terminal-view--idle");
                terminalView.style.display = DisplayStyle.Flex;
                terminalView.style.scale = new Scale(Vector2.one);
                terminalView.style.opacity = 1f;
            }
            if (campaignRadial != null) campaignRadial.pickingMode = PickingMode.Position;
            ApplyMenuWorldVisibility();
            HideTitleView();
            if (ribbonView != null)
            {
                CancelRibbonFade();
                ribbonView.RemoveFromClassList("ribbon-view--hidden");
                ribbonView.AddToClassList("ribbon-view--fading");
                ribbonFadeSchedule = ribbonView.schedule.Execute(() =>
                {
                    ribbonFadeSchedule = null;
                    ribbonView.RemoveFromClassList("ribbon-view--fading");
                }).StartingIn(16);
            }

            previewChapter = currentChapter;
            previewLevel = currentLevel;
            if (campaignRadial != null)
            {
                campaignRadial.BeginEntryAnimation();
                campaignRadial.SetFocus(currentChapter, currentLevel, true);
                campaignRadial.Focus();
            }
        }



        private void LaunchShowcase()
        {
            if (state == MenuState.PortalLaunch || state == MenuState.Done || settingsOpen) return;
            selectedChapter = 5;
            LaunchChamber(SimulationProgress.ShowcaseSceneName);
        }



        private void LaunchSelectedChamber()
        {
            if (!SimulationProgress.IsUnlocked(selectedChapter, selectedLevel))
            {
                SimulationAudio.PlayAnchorReject(Vector3.zero);
                return;
            }
            LaunchChamber(LevelSceneName(selectedChapter, selectedLevel));
        }



        private void ExecuteResetProgress()
        {
            SimulationProgress.ResetAll();
            RefreshCurrentProgress();
            selectedChapter = currentChapter;
            selectedLevel = currentLevel;
            UpdateTitleAndMetaLabels();
            RebuildRadialCampaign();
            campaignRadial?.ClearActive();
            ShowEmptyPreview();
            SimulationAudio.PlayMenuSmash();
        }



        private void HandleResetSaveClicked()
        {
            if (resetConfirmUntil <= Time.unscaledTime)
            {
                resetConfirmUntil = Time.unscaledTime + 3.0f;
                if (btnResetSave != null) btnResetSave.text = L.T("ui.menu.settings.reset_confirm");
                SimulationAudio.PlayMenuHover();
                return;
            }
            resetConfirmUntil = 0f;
            if (btnResetSave != null) btnResetSave.text = L.T("ui.menu.settings.reset");
            ExecuteResetProgress();
        }


    }
}
