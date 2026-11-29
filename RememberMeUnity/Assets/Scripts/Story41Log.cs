using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using UnityEngine;

namespace RememberMe
{
    internal static class MemoryPhotos
    {
        internal static readonly string[] Names={"Boy41","Bench41","Baking41"};
    }

    internal static class Story41Art
    {
        static readonly Dictionary<string,Texture2D> textures=new Dictionary<string,Texture2D>();
        internal static Texture2D Load(string name)
        {
            if(textures.TryGetValue(name,out var tex) && tex)return tex;
            var encoded=Resources.Load<TextAsset>("KitchenChapter/Art/"+name);
            tex=new Texture2D(2,2,TextureFormat.RGB24,false);
            if(!tex.LoadImage(encoded.bytes,true))throw new IOException("Could not open "+name);
            tex.wrapMode=TextureWrapMode.Clamp;tex.filterMode=FilterMode.Bilinear;
            textures[name]=tex;
            return tex;
        }
    }
    internal static class Story41Link
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        [DllImport("__Internal")] static extern void RememberHideReviewMap(int hidden);
#endif
        internal static void HideReviewMap(bool hidden)
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            RememberHideReviewMap(hidden ? 1 : 0);
#endif
        }
        internal static bool Passages => Uri.TryCreate(Application.absoluteURL,UriKind.Absolute,out var page) && page.Query=="?scene=passages";
        internal static bool Pantry => Uri.TryCreate(Application.absoluteURL,UriKind.Absolute,out var page) && page.Query=="?scene=pantry";
        internal static bool Reunion => Uri.TryCreate(Application.absoluteURL,UriKind.Absolute,out var page) && page.Query=="?scene=reunion";
        internal static bool Choices => Uri.TryCreate(Application.absoluteURL,UriKind.Absolute,out var page) && page.Query=="?scene=choices";
        internal static bool Bake => Uri.TryCreate(Application.absoluteURL,UriKind.Absolute,out var page) && page.Query=="?scene=bake";
        internal static bool Maze => Uri.TryCreate(Application.absoluteURL,UriKind.Absolute,out var page) && page.Query=="?scene=maze";
        internal static bool Chase => Uri.TryCreate(Application.absoluteURL,UriKind.Absolute,out var page) && page.Query=="?scene=chase";
        internal static bool Garden => Uri.TryCreate(Application.absoluteURL,UriKind.Absolute,out var page) && page.Query=="?scene=garden";
    }

    internal static class Story41Log
    {
        [Serializable] internal class Behaviors
        {
            public string kitchen_coop_first_choice;
            public string[] kitchen_care_clues_inspected;
            public int maze_total_wrong_doors,chase_caught_count;
            public bool maze_adaptivity_triggered,dad_notes_inspected,chase_adaptivity_triggered,garden_looked_back;
        }
        [Serializable] internal class Durations
        {
            public float cemetery,bedroom,kitchen,maze,dad_interlude,chase,garden,epilogue;
            public void Add(string stage,float seconds)
            {
                switch(stage){
                    case "cemetery":cemetery+=seconds;break;
                    case "01c_Bedroom":bedroom+=seconds;break;
                    case "kitchen":kitchen+=seconds;break;
                    case "maze":maze+=seconds;break;
                    case "dad_interlude":dad_interlude+=seconds;break;
                    case "chase":chase+=seconds;break;
                    case "garden":garden+=seconds;break;
                    case "epilogue":epilogue+=seconds;break;
                }
            }
        }
        [Serializable] internal class Session
        {
            public string participant_id=Guid.NewGuid().ToString("N").Substring(0,12),build_version="v4.1";
            public float total_duration_sec;
            public Durations scene_durations_sec=new Durations();
            public Behaviors key_behaviors=new Behaviors();
            public bool act1_inspected_flowers,act1_inspected_grave,act1_flashback_done,act1_received_box;
        }
        static Session data;
        internal static Session Data=>data??(data=new Session());
        static string active;
        static float entered;
        static bool finished;
        internal static void Begin(){data=new Session();active=null;finished=false;Phase("cemetery");}
        static void Accumulate()
        {
            float now=Time.realtimeSinceStartup;
            if(!finished && active!=null){float delta=Mathf.Max(0,now-entered);Data.scene_durations_sec.Add(active,delta);Data.total_duration_sec+=delta;}
            entered=now;
        }
        internal static void Phase(string phase)
        {
            if(finished || active==phase)return;
            Accumulate();active=phase;
        }
        public static Session Snapshot(){Accumulate();return Data;}
        public static void Restore(Session session){if(session==null)return;data=session;finished=false;active=null;entered=Time.realtimeSinceStartup;}
        public static void Finish(string choice,bool ribbon,bool cards,int errors,bool mazeHelp,bool notes,int catches,bool looked)
        {
            if(finished)return;
            Accumulate();finished=true;
            var keys=Data.key_behaviors;
            keys.kitchen_coop_first_choice=choice;
            var clues=new List<string>();if(ribbon)clues.Add("ribbon");if(cards)clues.Add("cards");
            keys.kitchen_care_clues_inspected=clues.ToArray();
            keys.maze_total_wrong_doors=errors;keys.maze_adaptivity_triggered=mazeHelp;keys.dad_notes_inspected=notes;
            keys.chase_caught_count=catches;keys.chase_adaptivity_triggered=catches>=2;keys.garden_looked_back=looked;
        }
#if UNITY_WEBGL && !UNITY_EDITOR
        [DllImport("__Internal")] static extern void RememberSaveSession(string filename,string json);
#endif
        public static string Export()
        {
            string name="RememberMe-"+Data.participant_id+".json", json=JsonUtility.ToJson(Data,true);
#if UNITY_WEBGL && !UNITY_EDITOR
            RememberSaveSession(name,json);return name;
#else
            string path=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory),name);
            File.WriteAllText(path,json);return path;
#endif
        }
    }
}
