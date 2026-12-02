using System;
using UnityEngine;
using UnityEngine.Serialization;

namespace Polymulator
{
    /// <summary>
    /// Central colour definition for POLYMULATOR. Materials, lighting and UI all
    /// read from this asset so the palette can be changed in one place.
    /// The serialized defaults below double as the runtime fallback when no
    /// PaletteSettings asset has been created yet.
    /// </summary>
    [CreateAssetMenu(fileName = "PaletteSettings", menuName = "POLYMULATOR/Palette Settings")]
    public sealed class PaletteSettings : ScriptableObject
    {
        public const string ResourceName = "PaletteSettings";

        private sealed class PaletteEntry
        {
            public readonly string Role;
            public readonly Color Default;
            public readonly Func<PaletteSettings, Color> Get;
            public readonly Action<PaletteSettings, Color> Set;

            public PaletteEntry(string role, Color @default,
                Func<PaletteSettings, Color> get, Action<PaletteSettings, Color> set)
            {
                Role = role;
                Default = @default;
                Get = get;
                Set = set;
            }
        }

        // The one comprehensive source for Catppuccin Mocha colours and their roles
        // Very soothingly pastel for my eyes, delighted
        private static readonly PaletteEntry[] Entries =
        {
            new("Rosewater", Hex(0xF5, 0xE0, 0xDC), p => p.rosewater, (p, c) => p.rosewater = c),
            new("Flamingo", Hex(0xF2, 0xCD, 0xCD), p => p.flamingo, (p, c) => p.flamingo = c),
            new("Pink", Hex(0xF5, 0xC2, 0xE7), p => p.pink, (p, c) => p.pink = c),
            new("Mauve", Hex(0xCB, 0xA6, 0xF7), p => p.mauve, (p, c) => p.mauve = c),
            new("Red", Hex(0xF3, 0x8B, 0xA8), p => p.red, (p, c) => p.red = c),
            new("Maroon", Hex(0xEB, 0xA0, 0xAC), p => p.maroon, (p, c) => p.maroon = c),
            new("Peach", Hex(0xFA, 0xB3, 0x87), p => p.peach, (p, c) => p.peach = c),
            new("Yellow", Hex(0xF9, 0xE2, 0xAF), p => p.yellow, (p, c) => p.yellow = c),
            new("Green", Hex(0xA6, 0xE3, 0xA1), p => p.green, (p, c) => p.green = c),
            new("Teal", Hex(0x94, 0xE2, 0xD5), p => p.teal, (p, c) => p.teal = c),
            new("Sky", Hex(0x89, 0xDC, 0xEB), p => p.sky, (p, c) => p.sky = c),
            new("Sapphire", Hex(0x74, 0xC7, 0xEC), p => p.sapphire, (p, c) => p.sapphire = c),
            new("Blue", Hex(0x89, 0xB4, 0xFA), p => p.blue, (p, c) => p.blue = c),
            new("Lavender", Hex(0xB4, 0xBE, 0xFE), p => p.lavender, (p, c) => p.lavender = c),
            new("Text", Hex(0xCD, 0xD6, 0xF4), p => p.textColor, (p, c) => p.textColor = c),
            new("Subtext1", Hex(0xBA, 0xC2, 0xDE), p => p.subtext1, (p, c) => p.subtext1 = c),
            new("Subtext0", Hex(0xA6, 0xAD, 0xC8), p => p.subtext0, (p, c) => p.subtext0 = c),
            new("Overlay2", Hex(0x93, 0x99, 0xB2), p => p.overlay2, (p, c) => p.overlay2 = c),
            new("Overlay1", Hex(0x7F, 0x84, 0x9C), p => p.overlay1, (p, c) => p.overlay1 = c),
            new("Overlay0", Hex(0x6C, 0x70, 0x86), p => p.overlay0, (p, c) => p.overlay0 = c),
            new("Surface2", Hex(0x58, 0x5B, 0x70), p => p.surface2, (p, c) => p.surface2 = c),
            new("Surface1", Hex(0x45, 0x47, 0x5A), p => p.surface1, (p, c) => p.surface1 = c),
            new("Surface0", Hex(0x31, 0x32, 0x44), p => p.surface0, (p, c) => p.surface0 = c),
            new("Base", Hex(0x1E, 0x1E, 0x2E), p => p.baseColor, (p, c) => p.baseColor = c),
            new("Mantle", Hex(0x18, 0x18, 0x25), p => p.mantle, (p, c) => p.mantle = c),
            new("Crust", Hex(0x11, 0x11, 0x1B), p => p.crust, (p, c) => p.crust = c)
        };

        private static readonly string[] InteractiveRoles =
        {
            "Rosewater", "Flamingo", "Pink", "Mauve", "Red", "Maroon", "Peach",
            "Yellow", "Green", "Teal", "Sky", "Sapphire", "Blue", "Lavender"
        };

        private static Color[] interactivePalette;

        [Header("Base & Surfaces (Catppuccin Mocha)")]
        [SerializeField] private Color crust = Default("Crust");
        [SerializeField] private Color mantle = Default("Mantle");
        [SerializeField, FormerlySerializedAs("baseSurface")] private Color baseColor = Default("Base");
        [SerializeField] private Color surface0 = Default("Surface0");
        [SerializeField] private Color surface1 = Default("Surface1");
        [SerializeField] private Color surface2 = Default("Surface2");

        [Header("Typography")]
        [SerializeField, FormerlySerializedAs("textPrimary")] private Color textColor = Default("Text");
        [SerializeField, FormerlySerializedAs("textSecondary")] private Color subtext1 = Default("Subtext1");
        [SerializeField, FormerlySerializedAs("subtext2")] private Color subtext0 = Default("Subtext0");

        [Header("Accents & Semantic Roles")]
        [SerializeField] private Color sapphire = Default("Sapphire");
        [SerializeField] private Color green = Default("Green");
        [SerializeField] private Color red = Default("Red");
        [SerializeField] private Color peach = Default("Peach");
        [SerializeField] private Color lavender = Default("Lavender");

        [Header("Interactive Object Palette")]
        [SerializeField] private Color rosewater = Default("Rosewater");
        [SerializeField] private Color flamingo = Default("Flamingo");
        [SerializeField] private Color pink = Default("Pink");
        [SerializeField] private Color mauve = Default("Mauve");
        [SerializeField] private Color maroon = Default("Maroon");
        [SerializeField] private Color yellow = Default("Yellow");
        [SerializeField] private Color teal = Default("Teal");
        [SerializeField] private Color sky = Default("Sky");
        [SerializeField] private Color blue = Default("Blue");

        [Header("Overlays")]
        [SerializeField] private Color overlay0 = Default("Overlay0");
        [SerializeField] private Color overlay1 = Default("Overlay1");
        [SerializeField] private Color overlay2 = Default("Overlay2");

        private static PaletteSettings cachedInstance;
        private static PaletteSettings fallbackInstance;

        /// <summary>The project palette asset, or an in-memory default if none exists.</summary>
        public static PaletteSettings Instance
        {
            get
            {
                if (cachedInstance == null)
                    cachedInstance = Resources.Load<PaletteSettings>(ResourceName);
                if (cachedInstance != null) return cachedInstance;

                if (fallbackInstance == null)
                    fallbackInstance = CreateInstance<PaletteSettings>();
                return fallbackInstance;
            }
        }

        // Canonical colour properties.
        public static Color Rosewater => Instance.rosewater;
        public static Color Flamingo => Instance.flamingo;
        public static Color Pink => Instance.pink;
        public static Color Mauve => Instance.mauve;
        public static Color Red => Instance.red;
        public static Color Maroon => Instance.maroon;
        public static Color Peach => Instance.peach;
        public static Color Yellow => Instance.yellow;
        public static Color Green => Instance.green;
        public static Color Teal => Instance.teal;
        public static Color Sky => Instance.sky;
        public static Color Sapphire => Instance.sapphire;
        public static Color Blue => Instance.blue;
        public static Color Lavender => Instance.lavender;

        public static Color Text => Instance.textColor;
        public static Color Subtext1 => Instance.subtext1;
        public static Color Subtext0 => Instance.subtext0;
        public static Color Overlay2 => Instance.overlay2;
        public static Color Overlay1 => Instance.overlay1;
        public static Color Overlay0 => Instance.overlay0;
        public static Color Surface2 => Instance.surface2;
        public static Color Surface1 => Instance.surface1;
        public static Color Surface0 => Instance.surface0;
        public static Color Base => Instance.baseColor;
        public static Color Mantle => Instance.mantle;
        public static Color Crust => Instance.crust;

        // Compatibility aliases kept so existing callers don't break.
        public static Color BaseSurface => Base;
        public static Color TextPrimary => Text;
        public static Color TextSecondary => Subtext1;
        public static Color Subtext2 => Subtext0;
        public static Color ModeLimited => Sapphire;
        public static Color ModeFlexible => Mauve;
        public static Color BeamTelekinesis => Teal;

        /// <summary>Names matching <see cref="InteractivePalette"/>, used for asset and material naming.</summary>
        public static readonly string[] InteractiveColorNames = (string[])InteractiveRoles.Clone();

        /// <summary>The 14-colour interactive palette, built from the single role table and cached.</summary>
        public static Color[] InteractivePalette
        {
            get
            {
                if (interactivePalette == null)
                {
                    interactivePalette = new Color[InteractiveRoles.Length];
                    for (int i = 0; i < InteractiveRoles.Length; i++)
                        interactivePalette[i] = FromRole(InteractiveRoles[i]);
                }
                return interactivePalette;
            }
        }

        /// <summary>Resolves a palette role name used by UI components to its colour.</summary>
        public static Color FromRole(string role)
        {
            if (string.IsNullOrEmpty(role)) return Base;

            for (int i = 0; i < Entries.Length; i++)
            {
                if (string.Equals(Entries[i].Role, role, StringComparison.OrdinalIgnoreCase))
                    return Entries[i].Get(Instance);
            }

            WarnUnknownRole(role);
            return Base;
        }

        [System.Diagnostics.Conditional("UNITY_EDITOR")]
        private static void WarnUnknownRole(string role)
        {
            Debug.LogWarning($"[PaletteSettings] Unknown colour role '{role}'. Falling back to Base.");
        }

        public static void ClearCache()
        {
            cachedInstance = null;
            fallbackInstance = null;
            interactivePalette = null;
        }

        /// <summary>Returns the closest official Catppuccin Mocha interactive color to preserve palette purity.</summary>
        public static Color NearestInteractiveAccent(Color candidate)
        {
            Color[] palette = InteractivePalette;
            Color best = Teal;
            float bestDist = float.MaxValue;
            for (int i = 0; i < palette.Length; i++)
            {
                float dr = palette[i].r - candidate.r;
                float dg = palette[i].g - candidate.g;
                float db = palette[i].b - candidate.b;
                float d = dr * dr + dg * dg + db * db;
                if (d < bestDist)
                {
                    bestDist = d;
                    best = palette[i];
                }
            }
            return best;
        }

        /// <summary>Applies all 26 official Catppuccin Mocha sRGB values to this asset.</summary>
        [ContextMenu("Reset to Official Catppuccin Mocha")]
        public void ApplyCatppuccinMochaDefaults()
        {
            for (int i = 0; i < Entries.Length; i++)
                Entries[i].Set(this, Entries[i].Default);
            ClearCache();
        }

        private void OnValidate()
        {
            ClearCache();
        }

        private static Color Default(string role)
        {
            for (int i = 0; i < Entries.Length; i++)
            {
                if (Entries[i].Role == role) return Entries[i].Default;
            }
            return Color.magenta;
        }

        private static Color Hex(byte r, byte g, byte b)
        {
            return new Color32(r, g, b, 255);
        }
    }
}
