using UnityEngine;
using UnityEngine.UIElements;

namespace Polymulator
{
    public sealed partial class MainMenuController
    {
        // Shared settings modal behaviour.
        private VisualElement settingsContent;
        private Slider sliderVolume;
        private Label valVolume;
        private Slider sliderSensitivity;
        private Label valSensitivity;
        private Toggle toggleReduceMotion;
        private Button btnLanguage;
        private Button btnResetSave;
        private Button btnSettingsClose;
        private Button settingsReturnFocus;
        private float resetConfirmUntil;

        private void OpenSettings(Button triggerButton)
        {
            settingsReturnFocus = triggerButton;
            settingsOpen = true;
            ApplySettingsValuesToUI();
            if (settingsContent != null) settingsContent.style.display = DisplayStyle.Flex;
            modal?.Open(settingsContent, L.T("ui.menu.settings.title"), L.T("ui.menu.settings.subtitle"));
            SimulationAudio.PlayMenuClick();
            if (btnSettingsClose != null) btnSettingsClose.Focus();
        }



        private void CloseSettings()
        {
            settingsOpen = false;
            resetConfirmUntil = 0f;
            if (btnResetSave != null) btnResetSave.text = L.T("ui.menu.settings.reset");
            modal?.Close();
            if (settingsContent != null) settingsContent.style.display = DisplayStyle.None;
            SimulationAudio.PlayMenuHover();
            if (settingsReturnFocus != null) settingsReturnFocus.Focus();
            else if (state == MenuState.Title) menuRadial?.Focus();
        }



        private void ApplySettingsValuesToUI()
        {
            float vol = SimulationSettings.MasterVolume * 100f;
            if (sliderVolume != null) sliderVolume.SetValueWithoutNotify(vol);
            if (valVolume != null) valVolume.text = Mathf.RoundToInt(vol) + "%";

            float sens = SimulationSettings.CameraSensitivity * 100f;
            if (sliderSensitivity != null) sliderSensitivity.SetValueWithoutNotify(sens);
            if (valSensitivity != null) valSensitivity.text = SimulationSettings.CameraSensitivity.ToString("0.0") + "x";

            if (toggleReduceMotion != null) toggleReduceMotion.SetValueWithoutNotify(SimulationSettings.ReduceMotion);
            if (btnLanguage != null)
                btnLanguage.text = L.T(L.Language == GameLanguage.English
                    ? "ui.language.english"
                    : "ui.language.indonesian");
            if (btnResetSave != null) btnResetSave.text = L.T("ui.menu.settings.reset");
        }



        private void ToggleLanguage()
        {
            L.SetLanguage(L.Language == GameLanguage.English ? GameLanguage.Indonesian : GameLanguage.English);
            SimulationAudio.PlayMenuClick();
        }


    }
}
