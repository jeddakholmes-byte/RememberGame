using System;
using System.IO;
using UnityEngine;

namespace RememberMe
{
    // Saves store numeric stages. Stage 5 was Reunion before the empty-house memory.
    public enum StoryStage { Farewell = 0, FindDad = 1, FindMom = 2, OpenParcel = 3, FindStudy = 4, ExploreMemory = 5, Complete = 6, BeforeArgument = 7 }

    [Serializable]
    public sealed class Act1Story
    {
        public StoryStage Stage;
        public RoomId Room;
        public PrologueStep Prologue;
        public PrologueRoom NightRoom;
        public bool NightHeardParents;
        public Vector2 Feet;
        public int Graves;
        public bool Ribbon;
        public bool Photo;
        public bool Book;
        public bool Shelved;
        public bool ParcelOpened;
        public bool MomCalled;
        public bool SharedKeepsake; // Retained for saves from the original reunion scene.
        public int CemeteryLayout;

        public bool VisitOldGrave(int index)
        {
            if (index < 0 || index > 3) return false;
            Graves |= 1 << index;
            if (Graves != 15 || MomCalled) return false;
            MomCalled = true;
            return true;
        }

        public void Save(string file)
        {
            PlayerPrefs.SetString(file, JsonUtility.ToJson(this));
            PlayerPrefs.Save();
        }

        public static bool TryRead(string file, out Act1Story story)
        {
            story = null;
            try
            {
                string json = PlayerPrefs.GetString(file, "");
#if !UNITY_WEBGL || UNITY_EDITOR
                if (string.IsNullOrEmpty(json) && File.Exists(file)) json = File.ReadAllText(file);
#endif
                return TryDecode(json, out story);
            }
            catch (Exception error) when (error is IOException || error is UnauthorizedAccessException)
            {
                return false;
            }
        }

        internal static bool TryDecode(string json, out Act1Story story)
        {
            story = null;
            if (string.IsNullOrEmpty(json) || !json.Contains("\"Stage\"") || !json.Contains("\"Room\"") || !json.Contains("\"Feet\""))
                return false;
            try
            {
                story = JsonUtility.FromJson<Act1Story>(json);
                bool prologue = story != null && story.Prologue != PrologueStep.None;
                Vector2 size = !prologue && story?.Room == RoomId.Cemetery ? Act1Room.CemeterySize : Act1Room.HouseSize;
                return story != null && Enum.IsDefined(typeof(RoomId), story.Room) &&
                    Enum.IsDefined(typeof(StoryStage), story.Stage) && (story.Room == RoomId.Flashback) == (story.Stage == StoryStage.BeforeArgument) &&
                    Enum.IsDefined(typeof(PrologueStep), story.Prologue) &&
                    Enum.IsDefined(typeof(PrologueRoom), story.NightRoom) &&
                    (!prologue || story.Stage == StoryStage.Farewell && story.Room == RoomId.Cemetery) &&
                    float.IsFinite(story.Feet.x) && float.IsFinite(story.Feet.y) &&
                    story.Feet.x >= 0 && story.Feet.x <= size.x && story.Feet.y >= 0 && story.Feet.y <= size.y;
            }
            catch (ArgumentException)
            {
                return false;
            }
        }
    }
}
