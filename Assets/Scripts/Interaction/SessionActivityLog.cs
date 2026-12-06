using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

namespace Polymulator
{
    public enum SessionLogTag
    {
        Sys = 0,
        Act = 1,
        Set = 2,
        Obj = 3,
        War = 4
    }

    /// <summary>
    /// Transient, read-only, in-memory per-chamber activity log per MECHANICS.md section 8.7.
    /// Records actual local wall-clock timestamps, keeps at most the newest 200 entries,
    /// and is discarded when the chamber scene unloads.
    /// </summary>
    public sealed class SessionActivityLog
    {
        public const int MaxEntries = 200;
        public const string TimestampFormat = "yyyy-MM-dd HH:mm:ss.fff";

        public readonly struct Entry
        {
            public readonly DateTime TimestampLocal;
            public readonly SessionLogTag Tag;
            public readonly string MessageKey;
            public readonly object[] Args;

            public Entry(DateTime timestampLocal, SessionLogTag tag, string messageKey, object[] args)
            {
                TimestampLocal = timestampLocal;
                Tag = tag;
                MessageKey = messageKey;
                Args = args;
            }

            public string FormattedTimestamp => TimestampLocal.ToString(TimestampFormat, CultureInfo.InvariantCulture);

            public string FormatMessage()
            {
                return Args == null || Args.Length == 0
                    ? L.T(MessageKey)
                    : L.T(MessageKey, Args);
            }
        }

        private readonly List<Entry> entries = new List<Entry>(64);

        public DateTime SessionStartedLocal { get; private set; }
        public string FormattedSessionStart => SessionStartedLocal.ToString(TimestampFormat, CultureInfo.InvariantCulture);
        public IReadOnlyList<Entry> Entries => entries;
        public int Count => entries.Count;

        public event Action<Entry> OnEntryAdded;
        public event Action OnCleared;

        public SessionActivityLog()
        {
            ResetSession();
        }

        public void ResetSession()
        {
            SessionStartedLocal = DateTime.Now;
            entries.Clear();
            OnCleared?.Invoke();
        }

        public void Append(SessionLogTag tag, string messageKey, params object[] args)
        {
            if (string.IsNullOrEmpty(messageKey)) return;

            if (entries.Count >= MaxEntries)
                entries.RemoveAt(0);

            Entry entry = new Entry(DateTime.Now, tag, messageKey, args);
            entries.Add(entry);
            OnEntryAdded?.Invoke(entry);
        }

        public static string TagToken(SessionLogTag tag)
        {
            switch (tag)
            {
                case SessionLogTag.Sys: return "[SYS]";
                case SessionLogTag.Act: return "[ACT]";
                case SessionLogTag.Set: return "[SET]";
                case SessionLogTag.Obj: return "[OBJ]";
                case SessionLogTag.War: return "[WAR]";
                default: return "[SYS]";
            }
        }

        public static Color TagColor(SessionLogTag tag)
        {
            switch (tag)
            {
                case SessionLogTag.Sys: return PaletteSettings.Sapphire;
                case SessionLogTag.Act: return PaletteSettings.Green;
                case SessionLogTag.Set: return PaletteSettings.Teal;
                case SessionLogTag.Obj: return PaletteSettings.Mauve;
                case SessionLogTag.War: return PaletteSettings.Yellow;
                default: return PaletteSettings.Text;
            }
        }
    }
}
