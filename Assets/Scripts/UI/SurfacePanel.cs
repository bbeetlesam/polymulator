using UnityEngine;
using UnityEngine.UIElements;

namespace Polymulator
{
    /// <summary>
    /// Reusable architectural surface used by HUD cards and modal dialogs.
    /// Colour tunables are palette role names so the palette stays the single source of truth.
    /// </summary>
    [UxmlElement]
    public sealed partial class SurfacePanel : VisualElement
    {
        private const float DefaultOpacity = 1f;
        private const float DefaultPadding = 12f;
        private const float DefaultBorderSize = 3f;
        private const float DefaultBorderRadius = 0f;
        private const string DefaultBackgroundRole = "Base";
        private const string DefaultBorderRole = "Surface0";

        private readonly Label titleLabel;
        private readonly Label subtitleLabel;
        private readonly VisualElement contentRoot;

        private float backgroundOpacity = DefaultOpacity;
        private float paddingX = DefaultPadding;
        private float paddingY = DefaultPadding;
        private string backgroundRole = DefaultBackgroundRole;
        private string borderRole = DefaultBorderRole;
        private float borderSize = DefaultBorderSize;
        private float borderRadius = DefaultBorderRadius;

        [UxmlAttribute("bg-opacity")]
        public float BackgroundOpacity
        {
            get => backgroundOpacity;
            set
            {
                backgroundOpacity = Mathf.Clamp01(value);
                ApplyStyle();
            }
        }

        [UxmlAttribute("padding-x")]
        public float PaddingX
        {
            get => paddingX;
            set
            {
                paddingX = Mathf.Max(0f, value);
                ApplyStyle();
            }
        }

        [UxmlAttribute("padding-y")]
        public float PaddingY
        {
            get => paddingY;
            set
            {
                paddingY = Mathf.Max(0f, value);
                ApplyStyle();
            }
        }

        [UxmlAttribute("bg-role")]
        public string BackgroundRole
        {
            get => backgroundRole;
            set
            {
                backgroundRole = string.IsNullOrEmpty(value) ? DefaultBackgroundRole : value;
                ApplyStyle();
            }
        }

        [UxmlAttribute("border-role")]
        public string BorderRole
        {
            get => borderRole;
            set
            {
                borderRole = string.IsNullOrEmpty(value) ? DefaultBorderRole : value;
                ApplyStyle();
            }
        }

        [UxmlAttribute("border-size")]
        public float BorderSize
        {
            get => borderSize;
            set
            {
                borderSize = Mathf.Max(0f, value);
                ApplyStyle();
            }
        }

        [UxmlAttribute("border-radius")]
        public float BorderRadius
        {
            get => borderRadius;
            set
            {
                borderRadius = Mathf.Max(0f, value);
                ApplyStyle();
            }
        }

        public override VisualElement contentContainer => contentRoot;

        public SurfacePanel()
        {
            AddToClassList("surface-panel");

            titleLabel = new Label { name = "panel-title", pickingMode = PickingMode.Ignore };
            titleLabel.AddToClassList("panel-title");

            subtitleLabel = new Label { name = "panel-subtitle", pickingMode = PickingMode.Ignore };
            subtitleLabel.AddToClassList("panel-subtitle");

            contentRoot = new VisualElement { name = "panel-content" };
            contentRoot.AddToClassList("panel-content");

            hierarchy.Add(titleLabel);
            hierarchy.Add(subtitleLabel);
            hierarchy.Add(contentRoot);

            ApplyStyle();
        }

        private void ApplyStyle()
        {
            Color background = PaletteSettings.FromRole(backgroundRole);
            background.a = backgroundOpacity;
            style.backgroundColor = background;

            style.paddingLeft = paddingX;
            style.paddingRight = paddingX;
            style.paddingTop = paddingY;
            style.paddingBottom = paddingY;

            Color border = PaletteSettings.FromRole(borderRole);
            style.borderTopColor = border;
            style.borderBottomColor = border;
            style.borderLeftColor = border;
            style.borderRightColor = border;

            style.borderTopWidth = borderSize;
            style.borderBottomWidth = borderSize;
            style.borderLeftWidth = borderSize;
            style.borderRightWidth = borderSize;

            style.borderTopLeftRadius = borderRadius;
            style.borderTopRightRadius = borderRadius;
            style.borderBottomLeftRadius = borderRadius;
            style.borderBottomRightRadius = borderRadius;
        }
    }
}
