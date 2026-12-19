#if !UNITY_WEBGL || UNITY_EDITOR
using System;
using System.Collections;
using UnityEngine;

namespace RememberMe
{
    public sealed partial class KitchenPrototype
    {
        internal static int StorageArgument63(string flag)
        {
            var args = Environment.GetCommandLineArgs();
            int index = Array.IndexOf(args, flag);
            return index >= 0 && index + 1 < args.Length && int.TryParse(args[index + 1], out int result) ? result : -1;
        }

        bool BeginSlotCheck63()
        {
            if (!GameSaveSlots.IsVerification()) return false;
            int group = StorageArgument63("-cafe-write-slots"), slot = StorageArgument63("-cafe-read-slot");
            if (group < 0 && slot < 0) return false;
            StartCoroutine(CheckPlayerSlots63(group, slot));
            return true;
        }

        IEnumerator CheckPlayerSlots63(int group, int slot)
        {
            yield return null;
            const string oldKey = "RememberMe.SaveSlots.QA.v1.3";
            try
            {
                if (group >= 0)
                {
                    PlayerPrefs.SetInt("RememberMe.QA.SlotGroup63", group);
                    for (int i = 0; i < 4; i++)
                    {
                        var save = SlotFixture63(group, i);
                        string json = JsonUtility.ToJson(save);
                        if (i < 3)
                        {
                            if (!GameSaveSlots.Write(i, true, "Storage check " + i, json)) throw new InvalidOperationException("Slot write failed");
                        }
                        else
                        {
                            PlayerPrefs.DeleteKey("RememberMe.SaveSlots.QA.v1.v65.3");
                            PlayerPrefs.DeleteKey("RememberMe.SaveSlots.QA.v1.cafe63.3");
                            PlayerPrefs.SetString(oldKey, JsonUtility.ToJson(new GameSaveSlots.Entry {kitchen=true,label="Earlier chapter",data=json}));
                        }
                    }
                    AudioPreferences.SetMusic(.38f);
                    AudioPreferences.SetEffects(.21f);
                    AudioPreferences.Save();
                    Debug.Log("CAFE63_STORAGE_WRITTEN: group " + group);
                }
                else
                {
                    group = PlayerPrefs.GetInt("RememberMe.QA.SlotGroup63", -1);
                    if (group < 0 || slot >= GameSaveSlots.Count || GameSaveSlots.CanChoose(0, true) ||
                        !GameSaveSlots.CanChoose(1, true) || Mathf.Abs(AudioPreferences.Music-.38f) > .001f ||
                        Mathf.Abs(AudioPreferences.Effects-.21f) > .001f)
                        throw new InvalidOperationException("Session gains or slot isolation changed");
                    var expected = SlotFixture63(group, slot);
                    string original = PlayerPrefs.GetString(oldKey, "");
                    UpgradeChapter63(expected);
                    UpgradeChapter65(expected);
                    if (expected.room != currentRoom || expected.story.step != storyDemo.step ||
                        expected.story.endingChoice != storyDemo.endingChoice ||
                        JsonUtility.ToJson(expected.story.cafe) != JsonUtility.ToJson(storyDemo.cafe))
                        throw new InvalidOperationException("Restored facts differ: " + currentRoom + " / " + storyDemo.step);
                    if (group == 0 && slot == 3 && BakeryOpen)
                        throw new InvalidOperationException("An empty legacy checkpoint unexpectedly opened the bakery.");
                    if (slot == 3 && (!StoreChapterSlot(slot) || original != PlayerPrefs.GetString(oldKey, "")))
                        throw new InvalidOperationException("Saving the migrated slot modified its original");
                    if (storyDemo.step == Beat.End && (choices == null || choices[0] != "Return to title"))
                        throw new InvalidOperationException("Epilogue menu missing");
                    if (InCafe63 && (targets == null || targets.Length == 0)) throw new InvalidOperationException("No interactions after loading");
                    Debug.Log("CAFE63_STORAGE_REOPEN_PASS: title Load Game / group " + group + " slot " + slot +
                        " / " + currentRoom + " / " + storyDemo.step + " / " + storyDemo.cafe?.stage + " / " + storyDemo.endingChoice);
                }
                Application.Quit(0);
            }
            catch (Exception error)
            {
                Debug.LogException(error);
                Application.Quit(11);
            }
        }

        static ChapterSave SlotFixture63(int group, int slot)
        {
            var cafe = new CafeState63();
            cafe.RestoreDeliveredOrder63();
            var save = new ChapterSave {layoutVersion=63,chapter=Chapter.Ingredients,room=Room.Dining,feet=new Vector2(575,560),
                story=new StoryProgress {step=Beat.Cafe,cakeDelivered=true,cafe=cafe}};
            if (slot == 3)
            {
                save.layoutVersion=0; save.story.cafe=null;
                save.story.step=group==0?Beat.Lids:Beat.Chase;
                save.story.cakeDelivered=group!=0;
            }
            else if (group == 0)
            {
                if (slot==0)
                {
                    cafe.stage=CafeStage63.CafeSeparate; cafe.biscuitDelivered=false;
                    cafe.pickedDadPlate=false; cafe.chairLocked=false; save.story.cakeDelivered=false;
                }
                if (slot==1)
                {
                    cafe.stage=CafeStage63.FoldReturn; cafe.provedFold=true; cafe.doorOpen=true;
                    cafe.doorToDining=true; save.room=Room.Parlor; save.feet=new Vector2(420,510);
                }
                if (slot==2)
                {
                    cafe.RestoreSearch63(); cafe.dadCoordinated=true; cafe.momAsked=true; cafe.chairChoice=2;
                }
            }
            else
            {
                cafe.RestoreSearch63();
                cafe.grandmaFound=true; cafe.doorFrozen=true; cafe.understoodRain=true; cafe.satBeside=true;
                if (slot == 0) {save.room=Room.Porch; save.feet=new Vector2(575,540);}
                else
                {
                    cafe.plateReturned=cafe.teaCovered=cafe.shopOpen=true; cafe.stage=CafeStage63.PearWalk;
                    save.room=slot==1?Room.Garden:Room.Parlor; save.story.step=slot==1?Beat.Goodbye:Beat.End;
                    save.story.songPlayed=true; save.story.copied=true;
                    if (slot==2) save.story.endingChoice="quiet_sit";
                }
            }
            return save;
        }
    }
}
#endif
