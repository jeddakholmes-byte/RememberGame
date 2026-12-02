using UnityEngine;

namespace RememberMe
{
    sealed class CrossfadeAudio
    {
        readonly AudioSource[] voices;
        readonly AudioLowPassFilter[] filters;
        int active;
        AudioClip requested, following, pendingRepeat;
        float loopFade, elapsed, duration, outgoing, gain, handoffAt;
        float repeatFrom, repeatAt, introFade;
        float breathingGap, gapRemaining, gapFade, focusVolume = 1;
        float filterCutoff = 22000, targetCutoff = 22000;
        bool aligned;
        bool waitingForData;
        bool completeIntro;
        float startPosition;

        internal float Volume { get; set; }
        internal float AudibleLevel => voices[0].volume + voices[1].volume;
        internal AudioClip Current
        {
            get { return voices[active].clip; }
        }

        internal bool IsPlaying => voices[active].isPlaying;

        internal float PositionSeconds
        {
            get { return Current ? Position(voices[active]) : 0; }
        }

        internal bool Awaiting(AudioClip clip) => following == clip;

        internal void QueueAfterCurrent(AudioClip clip)
        {
            following = clip;
            completeIntro = true;
            if (clip && clip.loadState == AudioDataLoadState.Unloaded) clip.LoadAudioData();
        }

        internal void CancelFollowing() => following = null;

        internal CrossfadeAudio(GameObject owner, float volume, bool soundEffects = false)
        {
            Volume = gain = volume;
            voices = new AudioSource[2];
            filters = new AudioLowPassFilter[2];
            for (int i = 0; i < voices.Length; i++)
            {
                // Filters belong to these voices, not other audio on the owner.
                var voice = new GameObject("Crossfade voice " + i);
                voice.transform.SetParent(owner.transform, false);
                voices[i] = voice.AddComponent<AudioSource>();
                voices[i].playOnAwake = false;
                voices[i].volume = 0;
                AudioPreferences.Register(voices[i],!soundEffects);
                filters[i] = voice.AddComponent<AudioLowPassFilter>();
                filters[i].cutoffFrequency = filterCutoff;
                filters[i].enabled = false;
            }
        }

        internal void Play(AudioClip clip, float fade = 1, float repeatFade = 0, AudioClip next = null,
            float handoffAt = 0, float repeatFrom = 0, float repeatAt = 0, float introFade = 0,
            float breathingGap = 0, bool completeIntro = false, bool oneShot = false, bool force = false)
        {
            if (!force && requested == clip && (clip == null || voices[active].isPlaying || pendingRepeat || waitingForData || loopFade > 0)) return;
            requested = clip;
            following = next;
            this.completeIntro = completeIntro;
            if (next && next.loadState == AudioDataLoadState.Unloaded) next.LoadAudioData();
            pendingRepeat = null;
            loopFade = oneShot ? 0 : repeatFade > 0 ? repeatFade : 2;
            this.handoffAt = handoffAt;
            this.repeatFrom = repeatFrom;
            this.repeatAt = repeatAt;
            this.introFade = introFade;
            this.breathingGap = breathingGap > 0 ? Mathf.Clamp(breathingGap, 4, 7.5f) : 0;
            Switch(clip, fade);
        }

        internal void SetFocus(bool focused, float duckVolume = .58f)
        {
            focusVolume = focused ? Mathf.Clamp01(duckVolume) : 1;
        }

        internal void SetFilter(float cutoffHz)
        {
            targetCutoff = Mathf.Clamp(cutoffHz, 10, 22000);
        }

        void Switch(AudioClip clip, float fade, bool matchingPassage = false, float position = 0)
        {
            // If another cue interrupts a fade, leave the louder source to finish fading out.
            if (AudioPreferences.Level(voices[1 - active]) > AudioPreferences.Level(voices[active])) active = 1 - active;
            outgoing = gain > 0 ? AudioPreferences.Level(voices[active]) / gain : 0;
            active = 1 - active;
            AudioSource incoming = voices[active];
            incoming.Stop();
            incoming.clip = clip;
            AudioPreferences.SetVolume(incoming,0);
            incoming.loop = false;
            startPosition=position;
            if(clip && clip.loadState==AudioDataLoadState.Unloaded)clip.LoadAudioData();
            waitingForData=clip && clip.loadState!=AudioDataLoadState.Loaded;
            if(clip && !waitingForData) StartVoice(incoming);
            aligned = matchingPassage;
            elapsed = 0;
            duration = Mathf.Max(.01f, fade);
        }

        void StartVoice(AudioSource source)
        {
            // Web audio decodes asynchronously: samples can be zero until loadState is Loaded.
            // Seeking to samples-1 at that point starts at the end of the browser's buffer.
            if(startPosition>0 && source.clip.samples>0)
                source.timeSamples=Mathf.Clamp(Mathf.RoundToInt(startPosition*source.clip.frequency),0,source.clip.samples-1);
            source.Play();
        }

        internal void Tick(float dt)
        {
            dt = Mathf.Max(0, dt);
            filterCutoff = Mathf.Lerp(filterCutoff, targetCutoff, 1 - Mathf.Exp(-dt * 4));
            foreach (AudioLowPassFilter filter in filters)
            {
                filter.cutoffFrequency = filterCutoff;
                filter.enabled = filterCutoff < 21990;
            }
            AudioSource source = voices[active];
            if(waitingForData)
            {
                if(source.clip.loadState!=AudioDataLoadState.Loaded) return;
                StartVoice(source);
                waitingForData=false;
            }
            if (source.clip && loopFade > 0)
            {
                float position = Position(source);
                // Short clips and short repeat passages must have time to finish each fade.
                float passage = following ? source.clip.length :
                    (repeatAt > repeatFrom ? Mathf.Min(repeatAt, source.clip.length) : source.clip.length) - repeatFrom;
                float repeatFade = Mathf.Min(loopFade, Mathf.Max(.01f, passage * .25f));
                float naturalEnd = source.clip.length - repeatFade;
                float transitionAt = following ? (completeIntro ? source.clip.length : handoffAt > 0 ? handoffAt : naturalEnd) :
                    (repeatAt > 0 ? Mathf.Min(repeatAt, naturalEnd) : naturalEnd);
                if (!source.isPlaying || position >= transitionAt)
                {
                    bool handoff = following != null;
                    AudioClip next = handoff ? following : source.clip;
                    bool matchingPassage = handoff && !completeIntro && handoffAt > 0 && source.isPlaying;
                    float fade = handoff && completeIntro ? .08f : handoff && introFade > 0 ? introFade : repeatFade;
                    float start = handoff ? 0 : repeatFrom;
                    if (source.isPlaying) start += Mathf.Max(0, position - transitionAt);
                    following = null;
                    if (!handoff && breathingGap > 0)
                    {
                        Switch(null, fade);
                        pendingRepeat = next;
                        gapRemaining = breathingGap;
                        gapFade = fade;
                    }
                    else Switch(next, fade, matchingPassage, start);
                    source = voices[active];
                }
            }

            gain = Mathf.MoveTowards(gain, Volume * focusVolume, dt * .55f);
            float previousElapsed = elapsed;
            elapsed = Mathf.Min(duration, elapsed + dt);
            float blend = duration > 0 ? elapsed / duration : 1;
            AudioSource previous = voices[1 - active];
            AudioPreferences.SetVolume(source,source.clip ? gain * (aligned ? blend : Mathf.Sin(blend * Mathf.PI / 2)) : 0);
            AudioPreferences.SetVolume(previous,gain * outgoing * (aligned ? 1 - blend : Mathf.Cos(blend * Mathf.PI / 2)));
            if (blend >= 1 && previous.clip)
            {
                previous.Stop();
                previous.clip = null;
                AudioPreferences.SetVolume(previous,0);
            }
            if (pendingRepeat && blend >= 1)
            {
                // Count only silence after the outgoing fade, including frame overrun.
                gapRemaining -= Mathf.Max(0, dt - Mathf.Max(0, duration - previousElapsed));
                if (gapRemaining <= 0)
                {
                    AudioClip repeat = pendingRepeat;
                    pendingRepeat = null;
                    Switch(repeat, gapFade, position: repeatFrom);
                }
            }
        }

        internal float PeakEnvelope(AudioClip clip, float[] onsets)
        {
            float envelope = 0;
            foreach (AudioSource voice in voices)
            {
                if (voice.clip != clip || !voice.isPlaying) continue;
                float position = Position(voice);
                foreach (float onset in onsets)
                {
                    float age = position - onset;
                    if (age < 0 || age > .8f) continue;
                    float pulse = Mathf.SmoothStep(0, 1, age / .12f) * (1 - Mathf.SmoothStep(0, 1, age / .8f));
                    envelope = Mathf.Max(envelope, pulse * Mathf.Clamp01(AudioPreferences.Level(voice) / .12f));
                }
            }
            return envelope;
        }

        static float Position(AudioSource source)
        {
            return source.clip.frequency > 0
                ? (float)source.timeSamples / source.clip.frequency
                : 0;
        }
    }
}
