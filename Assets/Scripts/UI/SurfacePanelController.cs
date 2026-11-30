using UnityEngine.UIElements;

namespace Polymulator
{
    /// <summary>
    /// Adapts a SurfacePanel instance: assigns its text slots and content.
    /// The caller keeps ownership of visibility, accent children and input policy.
    /// </summary>
    public sealed class SurfacePanelController
    {
        private Label title;
        private Label subtitle;
        private VisualElement content;

        public void Bind(VisualElement scope)
        {
            if (scope == null) return;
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

        public void SetContent(VisualElement element)
        {
            if (content == null) return;
            content.Clear();
            if (element == null) return;
            content.Add(element);
        }
    }
}
