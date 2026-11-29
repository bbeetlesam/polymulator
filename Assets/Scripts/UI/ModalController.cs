using UnityEngine.UIElements;

namespace Polymulator
{
    /// <summary>
    /// Reusable UI Toolkit modal shell. Owns visibility, title/subtitle and the content slot;
    /// the caller supplies the content template and handles key/escape policy.
    /// </summary>
    public sealed class ModalController
    {
        private VisualElement overlay;
        private VisualElement content;
        private Label titleLabel;
        private Label subtitleLabel;

        public bool IsOpen { get; private set; }
        public VisualElement ContentRoot => content;

        public void Bind(VisualElement root)
        {
            overlay = root.Q<VisualElement>("modal-overlay");
            content = root.Q<VisualElement>("modal-content");
            titleLabel = root.Q<Label>("modal-title");
            subtitleLabel = root.Q<Label>("modal-subtitle");
        }

        public void Open(VisualElement contentElement, string title, string subtitle)
        {
            if (overlay == null || content == null) return;

            content.Clear();
            if (contentElement != null) content.Add(contentElement);
            if (titleLabel != null) titleLabel.text = title ?? string.Empty;
            if (subtitleLabel != null) subtitleLabel.text = subtitle ?? string.Empty;

            overlay.RemoveFromClassList("modal-overlay--hidden");
            IsOpen = true;
        }

        public void Close()
        {
            if (overlay == null) return;
            overlay.AddToClassList("modal-overlay--hidden");
            IsOpen = false;
        }
    }
}
