using UnityEngine.UIElements;

namespace Polymulator
{
    /// <summary>
    /// Reusable UI Toolkit modal wrapper. Owns the dim overlay; the SurfacePanelController
    /// owns the card's title, subtitle and content. Key/escape policy stays with the caller.
    /// </summary>
    public sealed class ModalController
    {
        private readonly SurfacePanelController panel = new SurfacePanelController();
        private VisualElement overlay;

        public bool IsOpen { get; private set; }

        public void Bind(VisualElement root)
        {
            overlay = root.Q<VisualElement>("modal-overlay");
            panel.Bind(overlay);
        }

        public void Open(VisualElement contentElement, string title, string subtitle)
        {
            if (overlay == null) return;

            panel.SetContent(contentElement);
            panel.SetTitle(title);
            panel.SetSubtitle(subtitle);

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
