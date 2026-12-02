using UnityEngine;

namespace RememberMe
{
    // User gains are applied after authored cue levels. Fades and playheads keep
    // their own unscaled levels, including while either user control is muted.
    internal static class AudioPreferences
    {
        internal static string MusicKey=>"RememberMe.Audio.Music.v1"+(GameSaveSlots.IsVerification()?".QA":"");
        internal static string EffectsKey=>"RememberMe.Audio.Effects.v1"+(GameSaveSlots.IsVerification()?".QA":"");
        sealed class Voice { internal bool Music; internal float Level; }
        static readonly System.Collections.Generic.Dictionary<AudioSource,Voice> voices=new();
        internal static float Music { get; private set; }=Mathf.Clamp01(PlayerPrefs.GetFloat(MusicKey,1));
        internal static float Effects { get; private set; }=Mathf.Clamp01(PlayerPrefs.GetFloat(EffectsKey,1));

        internal static void Register(AudioSource source,bool music=false)
        {
            var dead=new System.Collections.Generic.List<AudioSource>();
            foreach(var item in voices)if(!item.Key)dead.Add(item.Key);
            foreach(var key in dead)voices.Remove(key);
            voices[source]=new Voice { Music=music,Level=source.volume };
            Apply(source,voices[source]);
        }
        internal static float Level(AudioSource source)=>voices.TryGetValue(source,out var voice)?voice.Level:source.volume;
        internal static void SetVolume(AudioSource source,float level)
        {
            if(!voices.TryGetValue(source,out var voice)){Register(source);voice=voices[source];}
            voice.Level=Mathf.Clamp01(level);
            Apply(source,voice);
        }
        static void Apply(AudioSource source,Voice voice)=>source.volume=voice.Level*(voice.Music?Music:Effects);
        internal static void SetMusic(float level){Music=Mathf.Clamp01(level);PlayerPrefs.SetFloat(MusicKey,Music);Refresh();}
        internal static void SetEffects(float level){Effects=Mathf.Clamp01(level);PlayerPrefs.SetFloat(EffectsKey,Effects);Refresh();}
        internal static void Save()=>PlayerPrefs.Save();
        static void Refresh(){foreach(var item in voices)if(item.Key)Apply(item.Key,item.Value);}
    }
}
