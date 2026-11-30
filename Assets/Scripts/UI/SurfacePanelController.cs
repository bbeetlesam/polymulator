using UnityEngine;
using UnityEngine.UIElements;

namespace Polymulator
{
    /// <summary>
    /// Adapts a SurfacePanel instance: assigns its text slots, accent colour and content.
    /// The caller keeps ownership of modal/HUD visibility and input policy.
    /// </summary>
    public sealed class SurfacePanelController
    {
        private VisualElement accent;
        private Label title;
        private Label subtitle;
        private VisualElement content;

        public void Bind(VisualElement scope)
        {
            if (scope == null) return;
            accent = scope.Q<VisualElement>("panel-accent");
            title = scope.Q<Label>("panel-title");
            subtitle = scope.Q<Label>("panel-subtitle");
            content = scope.Q<VisualElement>("panel-content");
        }

        public void SetTitle(string text)
        {
            if (title != null) title.text = text ?? string.Empty;
        }

        public void SetSubtitle(string text)
        {
            if (subtitle != null) subtitle.text = text ?? string.Empty;
        }

        public void SetAccentColor(Color color)
        {
            if (accent != null) accent.style.backgroundColor = color;
        }

        public void SetContent(VisualElement element)
        {
            if (content == null) return;
            content.Clear();
            if (element == null) return;
            element.RemoveFromClassList("panel-content-source");
            content.Add(element);
        }
    }
}
