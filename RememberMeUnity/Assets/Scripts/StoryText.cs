using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.UI;

namespace RememberMe
{
    internal static class StoryText
    {
        const string Key = "RememberMe.Chinese";
        [Serializable] sealed class Table { public Row[] rows; }
        [Serializable] sealed class Row { public string source, en, zh; public bool thought; }
        static Dictionary<string, Row> rows;
        static Font chineseFont;
        static readonly TextGenerator dialogueLayout = new();
        const string NoLineStart = "、。，．！？：；％…—～·）】〕〉》」』”’";
        const string NoLineEnd = "（【〔〈《「『“‘";

        internal static bool Chinese => PlayerPrefs.GetInt(Key, 1) == 1;
        internal static string Language => Chinese ? "English" : "简体中文";
        internal static string Countdown(int seconds) => Chinese ? "还剩 " + seconds + " 秒" : seconds + " seconds left";
        internal static string Format(string source, params object[] values) => string.Format(Display(source), values);

        internal static void Toggle()
        {
            PlayerPrefs.SetInt(Key, Chinese ? 0 : 1);
            PlayerPrefs.Save();
        }

        internal static Font Typeface(Font english, bool forceChinese = false)
        {
            if (!Chinese && !forceChinese) return english;
            if (!chineseFont) chineseFont = Resources.Load<Font>("Story/NotoSansSC");
            return chineseFont ? chineseFont : english;
        }

        internal static void LayoutDialogue(Text label, string text, int min, int max)
        {
            label.horizontalOverflow = HorizontalWrapMode.Wrap;
            label.resizeTextForBestFit = true;
            label.resizeTextMinSize = min;
            label.resizeTextMaxSize = max;
            var size = label.rectTransform.rect.size;
            if (!Chinese || size.x <= 0 || size.y <= 0)
            {
                label.text = text;
                return;
            }

            label.resizeTextForBestFit = false;
            var settings = label.GetGenerationSettings(size);
            settings.verticalOverflow = VerticalWrapMode.Overflow;
            string wrapped = text;
            for (int fontSize = max; fontSize >= min; fontSize--)
            {
                settings.fontSize = fontSize;
                settings.horizontalOverflow = HorizontalWrapMode.Wrap;
                var output = new StringBuilder(text.Length + 8);
                foreach (var paragraph in text.Split('\n'))
                {
                    if (output.Length > 0) output.Append('\n');
                    int start = 0;
                    while (start < paragraph.Length)
                    {
                        dialogueLayout.Populate(paragraph.Substring(start), settings);
                        int end = dialogueLayout.lineCount > 1
                            ? start + dialogueLayout.lines[1].startCharIdx : paragraph.Length;
                        int naturalEnd = end;
                        while (end > start + 1 && end < paragraph.Length &&
                            (NoLineStart.IndexOf(paragraph[end]) >= 0 || NoLineEnd.IndexOf(paragraph[end - 1]) >= 0))
                            end--;
                        if (end <= start) end = Mathf.Max(start + 1, naturalEnd);
                        output.Append(paragraph, start, end - start);
                        start = end;
                        if (start < paragraph.Length) output.Append('\n');
                    }
                }
                wrapped = output.ToString();
                settings.horizontalOverflow = HorizontalWrapMode.Overflow;
                if (dialogueLayout.GetPreferredHeight(wrapped, settings) <= size.y * label.pixelsPerUnit || fontSize == min)
                {
                    label.fontSize = fontSize;
                    break;
                }
            }
            label.horizontalOverflow = HorizontalWrapMode.Overflow;
            label.text = wrapped;
        }

        static Row Find(string value)
        {
            if (rows == null)
            {
                rows = new Dictionary<string, Row>(StringComparer.Ordinal);
                var asset = Resources.Load<TextAsset>("Story/Dialogue72");
                if (asset)
                    foreach (var row in JsonUtility.FromJson<Table>(asset.text).rows) rows[row.source] = row;
            }
            rows.TryGetValue(value, out var result);
            return result;
        }

        internal static string Display(string value, bool thought = false)
        {
            if (string.IsNullOrEmpty(value)) return value ?? "";
            var row = Find(value);
            string text = row == null ? value : Chinese ? row.zh : row.en;
            if (row == null && value.Contains("\n"))
            {
                var lines = value.Split('\n');
                for (int i = 0; i < lines.Length; i++) lines[i] = Display(lines[i]);
                text = string.Join("\n", lines);
            }
            if (row == null && !Chinese && text == value)
            {
                int speakerEnd = value.IndexOf(": ", StringComparison.Ordinal);
                if (speakerEnd > 0 && Find(value.Substring(speakerEnd + 2)) is Row speech)
                    text = value.Substring(0, speakerEnd + 2) + speech.en;
            }
            if (text == value && Chinese)
            {
                foreach (string divider in new[] { " — ", "  ·  ", " · ", ": " })
                {
                    int index = value.IndexOf(divider, StringComparison.Ordinal);
                    if (index > 0)
                    {
                        string left = value.Substring(0, index);
                        string right = value.Substring(index + divider.Length);
                        if (Find(left) != null || Find(right) != null)
                            text = Display(left) + (divider == ": " ? "：" : divider) + Display(right);
                        break;
                    }
                }
                if (text == value && value.StartsWith("Find the ", StringComparison.Ordinal))
                {
                    var item = Find(value.Substring(9).TrimEnd('.'));
                    if (item != null) return "寻找" + item.zh;
                }
                if (text == value && value.StartsWith("At the ", StringComparison.Ordinal))
                {
                    var item = Find(value.Substring(7));
                    if (item != null) return "在" + item.zh + "旁";
                }
                if (text == value && value.StartsWith("Music box: go ", StringComparison.Ordinal))
                    foreach (var key in new[] { "right", "left", "up", "down" })
                    {
                        string prefix = "Music box: go " + key + " here for the ";
                        if (value.StartsWith(prefix, StringComparison.Ordinal))
                            return "八音盒 · 在这里向" + Display(key) + "走，寻找" +
                                Display(value.Substring(prefix.Length).TrimEnd('.')) + "。";
                    }
            }
            return thought || (row?.thought ?? false) ? (Chinese ? "（" + text + "）" : "(" + text + ")") : text;
        }
    }

    [Serializable]
    internal sealed class SpokenLine
    {
        public string speaker, text;
        public bool thought;
    }

    internal static class DialogueJournal
    {
        internal static readonly List<SpokenLine> Lines = new();

        internal static void Restore(SpokenLine[] entries)
        {
            Lines.Clear();
            if (entries != null) Lines.AddRange(entries);
        }

        internal static void Add(string speaker, string text, bool thought = false)
        {
            if (string.IsNullOrEmpty(text)) return;
            if (Lines.Count > 0)
            {
                var last = Lines[Lines.Count - 1];
                if (last.speaker == speaker && last.text == text && last.thought == thought) return;
            }
            Lines.Add(new SpokenLine { speaker=speaker, text=text, thought=thought });
        }

        internal static void AddCaption(string caption)
        {
            if (string.IsNullOrEmpty(caption)) return;
            foreach (string line in caption.Split('\n'))
            {
                int separator = line.IndexOf(": ", StringComparison.Ordinal);
                if (separator > 0)
                    Add(line.Substring(0, separator), line.Substring(separator + 2));
            }
        }
    }

    [Serializable]
    internal sealed class DialogueSave
    {
        public string action, state;
        public int line = -1;
        public int[] answers;
        public SpokenLine[] pending;
    }

    internal sealed class DialogueReplay
    {
        string action, state;
        readonly List<int> answers = new();
        int currentLine, choiceIndex, destination;
        internal bool Replaying => destination >= 0;
        internal string Action => action;

        internal DialogueReplay() => Reset();

        internal void Reset(string entry = null, string snapshot = null)
        {
            action = entry;
            state = snapshot;
            currentLine = destination = -1;
            choiceIndex = 0;
            answers.Clear();
        }

        internal void Resume(DialogueSave save)
        {
            Reset(save.action, save.state);
            if (save.answers != null) answers.AddRange(save.answers);
            destination = save.line;
        }

        internal bool SkipLine(out bool restored)
        {
            currentLine++;
            restored = Replaying && currentLine == destination;
            if (restored) destination = -1;
            return Replaying;
        }

        internal int RecordedAnswer() => Replaying && choiceIndex < answers.Count ? answers[choiceIndex++] : -1;
        internal void RecordAnswer(int answer)
        {
            if (!Replaying) answers.Add(answer);
        }

        internal DialogueSave Capture(SpokenLine[] pending)
        {
            if (pending == null || pending.Length == 0) return null;
            return new DialogueSave
            {
                action = action, state = state, line = currentLine, answers = answers.ToArray(), pending = pending
            };
        }
    }
}
