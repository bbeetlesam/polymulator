using UnityEngine;
using UnityEngine.UIElements;

namespace Polymulator
{
    public sealed partial class MainMenuController
    {
        private const string GithubUrl = "https://github.com/bbeetlesam/polymulator";
        private const string ItchUrl = "https://bbeetlesam.itch.io/polymulator";

        private VisualElement creditsContent;
        private Button btnCredits;
        private Button btnCreditsClose;
        private Button btnCreditsGithub;
        private Button btnCreditsItch;
        private Button creditsReturnFocus;
        private bool creditsOpen;

        private void OpenCredits(Button triggerButton)
        {
            if (state != MenuState.Title || settingsOpen || creditsOpen) return;
            creditsReturnFocus = triggerButton;
            creditsOpen = true;
            if (creditsContent != null) creditsContent.style.display = DisplayStyle.Flex;
            modal?.Open(creditsContent, L.T("ui.menu.credits.title"), L.T("ui.menu.credits.intro"));
            SimulationAudio.PlayMenuClick();
            if (btnCreditsClose != null) btnCreditsClose.Focus();
        }

        private void CloseCredits()
        {
            if (!creditsOpen) return;
            creditsOpen = false;
            modal?.Close();
            if (creditsContent != null) creditsContent.style.display = DisplayStyle.None;
            SimulationAudio.PlayMenuHover();
            if (creditsReturnFocus != null) creditsReturnFocus.Focus();
            else if (state == MenuState.Title) menuRadial?.Focus();
        }

        private void OpenGithubLink()
        {
            Application.OpenURL(GithubUrl);
            SimulationAudio.PlayMenuClick();
        }

        private void OpenItchLink()
        {
            Application.OpenURL(ItchUrl);
            SimulationAudio.PlayMenuClick();
        }
    }
}
