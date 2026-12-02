# Run with PowerShell 7 (pwsh) to compile the controller's current C# syntax.
$ErrorActionPreference = 'Stop'
# Compile the actual controller against a deterministic audio clock, without opening Unity.
$source = Get-Content -Raw (Join-Path $PSScriptRoot '../Assets/Scripts/CrossfadeAudio.cs')
$preferences=(Get-Content -Raw (Join-Path $PSScriptRoot '../Assets/Scripts/AudioPreferences.cs')) -replace 'using UnityEngine;',''
$harness = @'
namespace UnityEngine
{
    public static class PlayerPrefs
    {
        static System.Collections.Generic.Dictionary<string,float> values=new System.Collections.Generic.Dictionary<string,float>();
        public static float GetFloat(string key,float fallback){float value;return values.TryGetValue(key,out value)?value:fallback;}
        public static void SetFloat(string key,float value){values[key]=value;}
        public static void Save(){}
    }
    public enum AudioDataLoadState { Unloaded, Loading, Loaded, Failed }
    public class Object { public static implicit operator bool(Object value) { return value != null; } }
    public class Transform { public void SetParent(Transform parent, bool worldPositionStays) {} }
    public class GameObject : Object
    {
        public Transform transform = new Transform();
        public string name;
        public GameObject(string name = "test") { this.name = name; }
        public T AddComponent<T>() where T : new() { return new T(); }
    }
    public class AudioClip : Object
    {
        public AudioDataLoadState loadState=AudioDataLoadState.Loaded;
        public bool LoadAudioData() { loadState=AudioDataLoadState.Loading; return true; }
        public int frequency = 1000, samples;
        public float length { get { return (float)samples / frequency; } }
        public AudioClip(float seconds, int sampleRate = 1000) { frequency = sampleRate; samples = (int)(seconds * frequency); }
    }
    public class AudioSource : Object
    {
        public static System.Collections.Generic.List<AudioSource> All = new System.Collections.Generic.List<AudioSource>();
        public bool playOnAwake, loop, isPlaying;
        public float volume;
        public int timeSamples;
        public AudioClip clip;
        public AudioSource() { All.Add(this); }
        public void Play() { isPlaying = true; }
        public void Stop() { isPlaying = false; timeSamples = 0; }
        public static void Advance(float seconds)
        {
            foreach (var voice in All)
            {
                if (!voice.isPlaying || !voice.clip) continue;
                voice.timeSamples += (int)(seconds * voice.clip.frequency);
                if (voice.timeSamples < voice.clip.samples) continue;
                if (voice.loop) voice.timeSamples %= voice.clip.samples;
                else { voice.timeSamples = 0; voice.isPlaying = false; }
            }
        }
    }
    public class AudioLowPassFilter
    {
        public static System.Collections.Generic.List<AudioLowPassFilter> All = new System.Collections.Generic.List<AudioLowPassFilter>();
        public float cutoffFrequency = 22000;
        public bool enabled = true;
        public AudioLowPassFilter() { All.Add(this); }
    }
    public static class Mathf
    {
        public const float PI = (float)System.Math.PI;
        public static float Max(float a, float b) { return System.Math.Max(a, b); }
        public static float Min(float a, float b) { return System.Math.Min(a, b); }
        public static float Abs(float a) { return System.Math.Abs(a); }
        public static float Clamp(float a, float low, float high) { return Max(low, Min(high, a)); }
        public static int Clamp(int a, int low, int high) { return System.Math.Max(low, System.Math.Min(high, a)); }
        public static float Clamp01(float a) { return Clamp(a, 0, 1); }
        public static int RoundToInt(float a) { return (int)System.Math.Round(a); }
        public static float Sin(float a) { return (float)System.Math.Sin(a); }
        public static float Cos(float a) { return (float)System.Math.Cos(a); }
        public static float Exp(float a) { return (float)System.Math.Exp(a); }
        public static float Lerp(float a, float b, float t) { return a + (b - a) * Clamp01(t); }
        public static float SmoothStep(float a, float b, float t) { t = Clamp01(t); return Lerp(a,b,t*t*(3-2*t)); }
        public static float MoveTowards(float a, float b, float step) { return Abs(b-a) <= step ? b : a + System.Math.Sign(b-a)*step; }
    }
}
namespace RememberMe
{
    internal static class GameSaveSlots { internal static bool IsVerification(){return true;} }
    public static class CrossfadeAudioTests
    {
        static void Check(bool ok, string message) { if (!ok) throw new System.Exception(message); }
        static void Near(float actual, float expected, string message) { Check(System.Math.Abs(actual-expected) < .011f, message + ": " + actual); }
        static CrossfadeAudio Create()
        {
            UnityEngine.AudioSource.All.Clear();
            UnityEngine.AudioLowPassFilter.All.Clear();
            return new CrossfadeAudio(new UnityEngine.GameObject(), 1);
        }
        static void Step(CrossfadeAudio audio, float dt) { UnityEngine.AudioSource.Advance(dt); audio.Tick(dt); }
        static void Call(CrossfadeAudio audio, string method, params object[] args)
        {
            var info = typeof(CrossfadeAudio).GetMethod(method, System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
            Check(info != null, method + " API missing");
            var values = new object[info.GetParameters().Length];
            for (int i=0; i<values.Length; i++) values[i] = i < args.Length ? args[i] : info.GetParameters()[i].DefaultValue;
            info.Invoke(audio, values);
        }
        public static void Run()
        {
            int failures = 0;
            Test("two-part cues finish the whole intro and keep Part 2 across repeated requests", delegate {
                var audio=Create(); var intro=new UnityEngine.AudioClip(63.36f); var loop=new UnityEngine.AudioClip(75.336f);
                audio.Play(intro,.1f,2.4f,loop,completeIntro:true,repeatFrom:5.55238f);
                Step(audio,.1f); Step(audio,61);
                Check(audio.Current==intro,"intro switched at the old middle passage or repeat fade");
                Step(audio,2); Check(audio.Current==intro,"last intro notes were omitted");
                Step(audio,.3f); Check(audio.Current==loop,"whole intro did not advance to Part 2");
                audio.Play(intro,.1f,2.4f,loop,completeIntro:true,repeatFrom:5.55238f);
                Check(audio.Current==loop,"opening a station restarted Part 1");
                Step(audio,73); Check(audio.Current==loop,"Part 2 repeat changed cue");
                Check(audio.PositionSeconds>5.5f && audio.PositionSeconds<6,"Part 2 lost its aligned repeat phrase");
            }, ref failures);
            Test("a separate one-shot music box preserves the advancing background", delegate {
                var background=Create(); var score=new UnityEngine.AudioClip(100);
                background.Play(score,.1f); Step(background,3);
                var box=new CrossfadeAudio(new UnityEngine.GameObject(),.42f); var phrase=new UnityEngine.AudioClip(6);
                box.Play(phrase,.1f,oneShot:true);
                UnityEngine.AudioSource.Advance(7); background.Tick(.1f); box.Tick(.1f);
                Check(background.Current==score && background.PositionSeconds>=10,"music box displaced or stopped BGM");
                Check(!UnityEngine.AudioSource.All[3].isPlaying,"one-shot box restarted itself");
            }, ref failures);
            Test("browser decoding never seeks to a negative or end sample", delegate {
                var audio=Create();
                var loading=new UnityEngine.AudioClip(0) { loadState=UnityEngine.AudioDataLoadState.Unloaded };
                audio.Play(loading);
                Check(loading.loadState==UnityEngine.AudioDataLoadState.Loading,"on-demand clip was never requested");
                Check(UnityEngine.AudioSource.All[1].timeSamples>=0,"unloaded sample count produced negative seek");
                Check(!UnityEngine.AudioSource.All[1].isPlaying,"playback started before browser decoding completed");
                audio.Tick(.5f);
                loading.samples=20000;loading.loadState=UnityEngine.AudioDataLoadState.Loaded;
                audio.Tick(.1f);
                Check(UnityEngine.AudioSource.All[1].isPlaying,"decoded clip did not start");
                Near(audio.PositionSeconds,0,"decoded clip did not start at opening");
            }, ref failures);
            Test("default repeats crossfade rather than hard loop", delegate {
                var audio = Create(); var clip = new UnityEngine.AudioClip(20);
                audio.Play(clip, fade: .1f); Step(audio, .1f);
                Check(!UnityEngine.AudioSource.All[1].loop, "default enabled hard loop");
                UnityEngine.AudioSource.Advance(18); audio.Tick(.1f);
                Check(UnityEngine.AudioSource.All[0].isPlaying && UnityEngine.AudioSource.All[1].isPlaying, "repeat must overlap both voices");
            }, ref failures);
            Test("aligned passage remains linear with sample overrun", delegate {
                var audio = Create(); var first = new UnityEngine.AudioClip(100); var next = new UnityEngine.AudioClip(100);
                audio.Play(first, .1f, 2, next, 30); Step(audio, .1f);
                UnityEngine.AudioSource.Advance(30.15f); audio.Tick(.5f);
                Check(audio.Current == next, "handoff clip"); Near(audio.PositionSeconds, .25f, "handoff sample overrun");
                Near(UnityEngine.AudioSource.All[0].volume, .25f, "aligned incoming gain");
                Near(UnityEngine.AudioSource.All[1].volume, .75f, "aligned outgoing gain");
            }, ref failures);
            Test("repeat retains configured passage and offset", delegate {
                var audio = Create(); var clip = new UnityEngine.AudioClip(100);
                audio.Play(clip, .1f, 2, repeatFrom:12, repeatAt:40); Step(audio,.1f); Step(audio,40.15f);
                Near(audio.PositionSeconds,12.25f,"repeat offset");
            }, ref failures);
            Test("relax cue keeps its measured handoff and repeat passage", delegate {
                var audio = Create(); var intro = new UnityEngine.AudioClip(60,48000); var loop = new UnityEngine.AudioClip(120,48000);
                audio.Play(intro,2.2f,2,loop,57.03683f,13.050f,107.606f);
                Step(audio,2.2f); UnityEngine.AudioSource.Advance(57.03683f-2.2f+.023f); audio.Tick(.5f);
                Check(audio.Current == loop,"relax loop handoff"); Near(audio.PositionSeconds,.023f,"relax handoff offset");
                Near(UnityEngine.AudioSource.All[0].volume,.25f,"relax linear fade");
                audio.Tick(1.5f);
                UnityEngine.AudioSource.Advance(107.606f-audio.PositionSeconds+.031f); audio.Tick(.1f);
                Near(audio.PositionSeconds,13.081f,"relax repeating passage");
            }, ref failures);
            Test("intro fade override preserves linear handoff and normal repeat fade", delegate {
                var audio = Create(); var intro = new UnityEngine.AudioClip(60,48000); var loop = new UnityEngine.AudioClip(40,48000);
                audio.Play(intro,.1f,1.15f,loop,36.7558f,2.76f,24.32f,.8f);
                Step(audio,.1f); UnityEngine.AudioSource.Advance(36.7558f-.1f+.02f); audio.Tick(.2f);
                Near(UnityEngine.AudioSource.All[0].volume,.25f,"intro fade override");
                audio.Tick(.6f);
                UnityEngine.AudioSource.Advance(24.32f-audio.PositionSeconds+.03f); audio.Tick(.1f);
                Near(audio.PositionSeconds,2.79f,"post-intro repeat position");
                Near(UnityEngine.AudioSource.All[1].volume,UnityEngine.Mathf.Sin(.1f/1.15f*UnityEngine.Mathf.PI/2),"normal repeat fade");
            }, ref failures);
            Test("breathing gap follows fade and cancels on a new cue", delegate {
                var audio = Create(); var clip = new UnityEngine.AudioClip(20);
                var play = typeof(CrossfadeAudio).GetMethod("Play", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
                var parameters = play.GetParameters(); var args = new object[parameters.Length]; bool gap = false;
                for (int i=0; i<args.Length; i++) { args[i] = parameters[i].DefaultValue; if (parameters[i].Name == "breathingGap") { args[i] = .01f; gap = true; } }
                Check(gap,"breathingGap parameter missing"); args[0] = clip; args[1] = .1f; play.Invoke(audio,args);
                Step(audio,.1f); UnityEngine.AudioSource.Advance(17.9f); audio.Tick(0);
                Step(audio,2); Check(audio.Current == null,"gap must fade to silence");
                audio.Play(clip); // Repeated requests must not reset the breathing gap.
                Step(audio,3.99f); Check(audio.Current == null,"gap shorter than four seconds");
                Step(audio,.02f); Check(audio.Current == clip,"gap did not resume");
                UnityEngine.AudioSource.Advance(18); audio.Tick(0); Step(audio,2);
                var replacement = new UnityEngine.AudioClip(40); audio.Play(replacement); Step(audio,8);
                Check(audio.Current == replacement,"stale repeat interrupted a new cue");
            }, ref failures);
            Test("focus smoothly ducks both voices and restores user gain", delegate {
                var audio = Create(); audio.Play(new UnityEngine.AudioClip(100), .1f); Step(audio,.1f);
                Call(audio,"SetFocus",true); audio.Tick(.1f);
                Check(UnityEngine.AudioSource.All[1].volume < 1 && UnityEngine.AudioSource.All[1].volume > .58f,"duck must interpolate");
                audio.Tick(1); Near(UnityEngine.AudioSource.All[1].volume,.58f,"focused gain"); Near(audio.Volume,1,"user gain changed");
                Call(audio,"SetFocus",false); audio.Tick(1); Near(UnityEngine.AudioSource.All[1].volume,1,"restored gain");
                audio.Play(new UnityEngine.AudioClip(100),2); Call(audio,"SetFocus",true); audio.Tick(.1f);
                Near(UnityEngine.AudioSource.All[1].volume, .945f * UnityEngine.Mathf.Cos(.05f * UnityEngine.Mathf.PI / 2), "outgoing voice duck");
            }, ref failures);
            Test("filter cutoff interpolates across both voices", delegate {
                var audio = Create(); Check(UnityEngine.AudioLowPassFilter.All.Count == 2,"per-voice filters missing");
                Call(audio,"SetFilter",800f); audio.Tick(.1f);
                float cutoff = UnityEngine.AudioLowPassFilter.All[0].cutoffFrequency;
                Check(cutoff > 800 && cutoff < 22000,"filter jumped or did not move");
                Near(UnityEngine.AudioLowPassFilter.All[1].cutoffFrequency,cutoff,"voice filter mismatch");
                audio.Tick(10); Near(UnityEngine.AudioLowPassFilter.All[0].cutoffFrequency,800,"filter target");
            }, ref failures);
            Test("user music and effects controls are independent and persistent", delegate {
                var musicVoice=new UnityEngine.AudioSource();var effectVoice=new UnityEngine.AudioSource();
                AudioPreferences.Register(musicVoice,true);AudioPreferences.Register(effectVoice);
                AudioPreferences.SetVolume(musicVoice,.6f);AudioPreferences.SetVolume(effectVoice,.8f);
                try {
                    AudioPreferences.SetMusic(0);Near(musicVoice.volume,0,"music mute");Near(effectVoice.volume,.8f,"music changed effects");
                    AudioPreferences.SetEffects(.25f);Near(effectVoice.volume,.2f,"effects gain");
                    Near(AudioPreferences.Level(musicVoice),.6f,"muting lost authored gain");
                    Near(UnityEngine.PlayerPrefs.GetFloat(AudioPreferences.EffectsKey,-1),.25f,"effects were not stored");
                    AudioPreferences.SetMusic(.5f);Near(musicVoice.volume,.3f,"music restore");
                } finally { AudioPreferences.SetMusic(1);AudioPreferences.SetEffects(1); }
            }, ref failures);
            Test("muted crossfades keep advancing and restore the authored level", delegate {
                var audio=Create();var clip=new UnityEngine.AudioClip(100);
                audio.Play(clip,.1f);audio.Tick(.1f);
                AudioPreferences.SetMusic(0);
                try {
                    UnityEngine.AudioSource.Advance(3);audio.Tick(1);
                    Near(audio.AudibleLevel,0,"muted score remains audible");
                    Check(audio.Current==clip && audio.PositionSeconds>=3,"muting restarted score");
                    Check(audio.PeakEnvelope(clip,new float[]{2.8f})>.1f,"muting disabled visual thunder timing");
                    AudioPreferences.SetMusic(1);Near(audio.AudibleLevel,1,"unmuting lost the cue level");
                } finally { AudioPreferences.SetMusic(1);AudioPreferences.SetEffects(1); }
            }, ref failures);
            if (failures > 0) throw new System.Exception(failures + " audio regression checks failed");
        }
        static void Test(string name, System.Action body, ref int failures)
        {
            try { body(); System.Console.WriteLine("PASS " + name); }
            catch (System.Exception error) { failures++; System.Console.WriteLine("FAIL " + name + ": " + error.Message); }
        }
    }
}
'@
Add-Type -TypeDefinition ($source + "`n" + $preferences + "`n" + $harness)
[RememberMe.CrossfadeAudioTests]::Run()
