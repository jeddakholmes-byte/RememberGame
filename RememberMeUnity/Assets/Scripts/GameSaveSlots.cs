using System;
using UnityEngine;

namespace RememberMe
{
    internal static class GameSaveSlots
    {
        internal const int Auto = 0;
        internal const int Count = 4;
        static readonly string LegacyPrefix = IsVerification() ? "RememberMe.SaveSlots.QA.v1." : "RememberMe.SaveSlots.v1.";

        static readonly string PreviousPrefix = LegacyPrefix + "cafe63.";
        static readonly string Prefix = LegacyPrefix + "v65.";

        internal static bool IsVerification()
        {
            var args = Environment.GetCommandLineArgs();
            return Array.IndexOf(args, "-remember-smoke") >= 0 || Array.IndexOf(args, "-kitchen-check") >= 0 ||
                (Uri.TryCreate(Application.absoluteURL, UriKind.Absolute, out var uri) &&
                 (uri.Query == "?remember-smoke=1" || uri.Query == "?kitchen-check=1"));
        }

        [Serializable]
        internal sealed class Entry
        {
            public bool kitchen;
            public string label, data;
            public SpokenLine[] history;
            public DialogueSave dialogue;
        }

        internal static Entry Read(int slot)
        {
            string value = PlayerPrefs.GetString(Prefix + slot, "");
            var current = Decode(value);
            if (current != null) return current;
            var previous = Decode(PlayerPrefs.GetString(PreviousPrefix + slot, "")) ??
                Decode(PlayerPrefs.GetString(LegacyPrefix + slot, ""));
            if (previous != null && value.Length > 0) previous.label = "Recovered earlier slot · " + previous.label;
            return previous;
        }

        static Entry Decode(string value)
        {
            if (string.IsNullOrEmpty(value)) return null;
            try
            {
                var entry = JsonUtility.FromJson<Entry>(value);
                if (entry == null || string.IsNullOrEmpty(entry.data)) return null;
                if (entry.dialogue != null && string.IsNullOrEmpty(entry.dialogue.action) &&
                    (entry.dialogue.pending == null || entry.dialogue.pending.Length == 0))
                    entry.dialogue = null;
                return entry;
            }
            catch (ArgumentException) { return null; }
        }

        internal static bool Write(int slot, bool kitchen, string label, string data, DialogueSave dialogue = null)
        {
            string key = Prefix + slot;
            string previous = PlayerPrefs.GetString(key, "");
            try
            {
                PlayerPrefs.SetString(key, JsonUtility.ToJson(new Entry { kitchen = kitchen, label = label, data = data,
                    history = DialogueJournal.Lines.ToArray(), dialogue = dialogue }));
                PlayerPrefs.Save();
                return true;
            }
            catch (PlayerPrefsException error)
            {
                try
                {
                    if (previous.Length == 0) PlayerPrefs.DeleteKey(key);
                    else PlayerPrefs.SetString(key, previous);
                    PlayerPrefs.Save();
                }
                catch (PlayerPrefsException rollback) { Debug.LogWarning("Save storage could not be restored: " + rollback.Message); }
                Debug.LogWarning("Could not write game save: " + error.Message);
                return false;
            }
        }

        internal static string[] Labels()
        {
            var labels = new string[Count + 1];
            for (int slot = 0; slot < Count; slot++)
            {
                string name = slot == Auto ? "1 · Autosave" : $"{slot + 1} · Manual";
                labels[slot] = name + " — " + (Read(slot)?.label ?? "Empty");
            }
            labels[Count] = "Back";
            return labels;
        }

        internal static bool CanChoose(int slot, bool saving) =>
            slot == Count || (saving ? slot != Auto : Read(slot) != null);

        internal static void ImportLegacy(string act1File, string kitchenKey)
        {
            if (PlayerPrefs.GetInt(Prefix + "imported") != 0) return;
            if (Read(1) == null && Act1Story.TryRead(act1File, out var act1) &&
                !Write(1, false, "Earlier Act I save", JsonUtility.ToJson(act1))) return;
            string kitchen = PlayerPrefs.GetString(kitchenKey, "");
            if (Read(2) == null && !string.IsNullOrEmpty(kitchen) &&
                !Write(2, true, "Earlier Act II save", kitchen)) return;
            PlayerPrefs.SetInt(Prefix + "imported", 1);
            PlayerPrefs.Save();
        }
    }
}
