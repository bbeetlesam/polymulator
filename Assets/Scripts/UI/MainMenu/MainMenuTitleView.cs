using UnityEngine;
using UnityEngine.UIElements;

namespace Polymulator
{
    public sealed partial class MainMenuController
    {
        // Title view behaviour: radial action menu, centre icon and per-arc labels.
        private VisualElement titleView;
        private MainMenuRadialSelector menuRadial;
        private UiVectorIcon menuCenterIcon;
        private UiIconKind? currentMenuIcon;
        private float menuIconReveal = 1f;
        private readonly Label[] menuArcLabels = new Label[4];
        private VisualElement menuTitle;
        private float shutdownIconScale = 1f;
        private float shutdownIconTarget = 1f;
        private VisualElement shutdownPrompt;
        private Label shutdownPromptLabel;
        private Label shutdownCancelKey;
        private Label shutdownConfirmKey;
        private IVisualElementScheduledItem titleExitSchedule;
        private Label titleProgressLabel;
        private Label btnEnterLabel;
        private Button btnEnter;
        private Button btnChapters;
        private Button btnTitleShowcase;
        private Button btnTitleSettings;
        private Button btnShutdown;
        private Button[] titleNavButtons;
        private int focusedTitleIndex;

        private void ResetMenuIconReveal()
        {
            menuIconReveal = 0f;
            shutdownIconScale = 1f;
            shutdownIconTarget = 1f;
            if (menuCenterIcon == null) return;
            menuCenterIcon.ClearTint();
            menuCenterIcon.style.opacity = 0f;
            ApplyIconScale();
        }



        private void OnMenuArcChanged(int index)
        {
            if (index < 0 || index >= MenuIcons.Length) return;
            UiIconKind icon = MenuIcons[index];
            if (menuCenterIcon != null && currentMenuIcon != icon)
            {
                currentMenuIcon = icon;
                menuCenterIcon.IconKind = icon;
                menuCenterIcon.ClearTint();
                ResetMenuIconReveal();
            }
            SimulationAudio.PlayMenuHover();
        }



        private void OnMenuArcActivated(int index)
        {
            switch (index)
            {
                case 0: BeginMenuToLevelTransition(); break;
                case 1: OpenSettings(btnTitleSettings); break;
                case 2: LaunchShowcase(); break;
                case 3: BeginShutdown(); break;
            }
        }



        private void FocusTitleButton(int index)
        {
            if (titleNavButtons == null || titleNavButtons.Length == 0) return;
            focusedTitleIndex = (index + titleNavButtons.Length) % titleNavButtons.Length;
            titleNavButtons[focusedTitleIndex]?.Focus();
        }



        private void ActivateTitleButton(int index)
        {
            if (titleNavButtons == null || index < 0 || index >= titleNavButtons.Length) return;
            Button target = titleNavButtons[index];
            if (target == btnEnter) LaunchActiveChamberFromTitle();
            else if (target == btnChapters) OpenChapterIndex();
            else if (target == btnTitleShowcase) LaunchShowcase();
            else if (target == btnTitleSettings) OpenSettings(btnTitleSettings);
            else if (target == btnShutdown) BeginShutdown();
        }



        private void ApplyIconScale()
        {
            if (menuCenterIcon == null) return;
            float revealScale = menuIconReveal >= 1f ? 1f : 0.9f + 0.1f * menuIconReveal;
            float size = revealScale * shutdownIconScale;
            menuCenterIcon.style.scale = new Scale(new Vector2(size, size));
        }

        private void BeginShutdownIcon()
        {
            shutdownIconTarget = 1.35f;
            if (menuCenterIcon != null) menuCenterIcon.SetTint(PaletteSettings.Red);
        }

        private void CancelShutdownIcon()
        {
            shutdownIconTarget = 1f;
            if (menuCenterIcon != null) menuCenterIcon.ClearTint();
        }

        private void TickShutdownIcon(float deltaTime, bool reduceMotion)
        {
            if (state != MenuState.Title || menuCenterIcon == null ||
                Mathf.Approximately(shutdownIconScale, shutdownIconTarget)) return;

            float speed = reduceMotion ? 1f : 1f - Mathf.Exp(-deltaTime / Mathf.Max(0.01f, RevealDuration));
            shutdownIconScale = Mathf.Lerp(shutdownIconScale, shutdownIconTarget, speed);
            if (Mathf.Approximately(shutdownIconScale, shutdownIconTarget)) shutdownIconScale = shutdownIconTarget;
            ApplyIconScale();
        }

        private void TickMenuIcon(float deltaTime, bool reduceMotion)
        {
            if (state != MenuState.Title || menuCenterIcon == null || menuIconReveal >= 1f) return;

            float speed = reduceMotion ? 1f : 1f - Mathf.Exp(-deltaTime / Mathf.Max(0.01f, RevealDuration));
            menuIconReveal = Mathf.Lerp(menuIconReveal, 1f, speed);
            if (menuIconReveal > 0.995f) menuIconReveal = 1f;

            menuCenterIcon.style.opacity = menuIconReveal >= 1f ? 1f : 0.28f + 0.72f * menuIconReveal;
            ApplyIconScale();
        }

        private void RefreshArcLabelText()
        {
            for (int i = 0; i < menuArcLabels.Length && i < MenuLabelKeys.Length; i++)
            {
                if (menuArcLabels[i] != null) menuArcLabels[i].text = L.T(MenuLabelKeys[i]);
            }
        }

        private void TickMenuArcLabels()
        {
            if (state != MenuState.Title || menuRadial == null) return;

            for (int i = 0; i < menuArcLabels.Length; i++)
            {
                Label label = menuArcLabels[i];
                if (label == null) continue;

                Vector2 position = menuRadial.GetLabelPosition(i);
                if (float.IsNaN(position.x) || float.IsNaN(position.y) ||
                    float.IsInfinity(position.x) || float.IsInfinity(position.y)) continue;

                label.style.left = new Length(position.x, LengthUnit.Pixel);
                label.style.top = new Length(position.y, LengthUnit.Pixel);
                label.style.opacity = menuRadial.GetArcGrowth(i);
            }
        }



        private void ShowShutdownPrompt()
        {
            if (shutdownPromptLabel != null) shutdownPromptLabel.text = L.T("ui.menu.shutdown.prompt");
            if (shutdownCancelKey != null) shutdownCancelKey.text = L.T("ui.menu.shutdown.cancel");
            if (shutdownConfirmKey != null) shutdownConfirmKey.text = L.T("ui.menu.shutdown.confirm");
            if (shutdownPrompt != null)
            {
                shutdownPrompt.style.opacity = 1f;
                shutdownPrompt.RemoveFromClassList("shutdown-prompt--hidden");
            }
            if (menuTitle != null) menuTitle.style.opacity = 1f;
            for (int i = 0; i < menuArcLabels.Length; i++)
            {
                if (menuArcLabels[i] != null) menuArcLabels[i].style.display = DisplayStyle.None;
            }
        }

        private void HideShutdownPrompt()
        {
            if (shutdownPrompt != null)
            {
                shutdownPrompt.style.opacity = 1f;
                shutdownPrompt.AddToClassList("shutdown-prompt--hidden");
            }
            if (menuTitle != null) menuTitle.style.opacity = 1f;
            for (int i = 0; i < menuArcLabels.Length; i++)
            {
                if (menuArcLabels[i] == null) continue;
                menuArcLabels[i].style.opacity = 1f;
                menuArcLabels[i].style.display = DisplayStyle.Flex;
            }
        }

        private void ShowTitleView()
        {
            if (state != MenuState.Title || titleView == null) return;
            titleExitSchedule?.Pause();
            titleExitSchedule = null;
            titleView.style.display = DisplayStyle.Flex;
            titleView.style.opacity = 1f;
            if (menuCenterIcon != null) menuCenterIcon.style.opacity = 1f;
            titleView.RemoveFromClassList("title-view--hidden");
            menuTitle?.RemoveFromClassList("menu-title--offscreen");
            titleView.pickingMode = PickingMode.Position;
            if (menuRadial != null)
            {
                menuRadial.pickingMode = PickingMode.Position;
                menuRadial.style.scale = new Scale(Vector2.one);
                menuRadial.style.opacity = 1f;
                menuRadial.BeginEntryAnimation();
            }
            ResetMenuIconReveal();
            HideShutdownPrompt();
        }



        private void HideTitleView()
        {
            if (titleView == null) return;
            titleView.AddToClassList("title-view--hidden");
            menuTitle?.AddToClassList("menu-title--offscreen");
            titleView.pickingMode = PickingMode.Ignore;
            if (menuRadial != null) menuRadial.pickingMode = PickingMode.Ignore;
            titleExitSchedule?.Pause();
            titleExitSchedule = titleView.schedule.Execute(() =>
            {
                titleView.style.display = DisplayStyle.None;
                titleExitSchedule = null;
            }).StartingIn(SimulationSettings.ReduceMotion ? 0 : (long)(RevealDuration * 1000f));
        }



        private void UpdateTitleAndMetaLabels()
        {
            if (btnEnterLabel != null)
            {
                btnEnterLabel.text = currentChapter > 1 || currentLevel > 1
                    ? L.T("ui.menu.continue", currentChapter, currentLevel)
                    : L.T("ui.menu.start");
            }

            int totalLevels = SimulationProgress.Catalog.Length;
            int totalCleared = 0;
            for (int c = 1; c <= ChapterCount; c++)
            {
                int count = SimulationProgress.GetLevelsInChapter(c);
                for (int l = 1; l <= count; l++)
                {
                    if (SimulationProgress.IsCleared(LevelSceneName(c, l))) totalCleared++;
                }
            }

            int fragments = SimulationProgress.GetCollectedFragmentCount();
            if (titleProgressLabel != null)
                titleProgressLabel.text = L.T("ui.menu.progress.title", totalCleared, totalLevels, fragments);
            if (ribbonMetaLabel != null)
                ribbonMetaLabel.text = L.T("ui.menu.progress.ribbon", totalCleared, totalLevels, fragments);
        }


    }
}
