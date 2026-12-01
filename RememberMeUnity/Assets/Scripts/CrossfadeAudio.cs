using UnityEngine;

namespace RememberMe
{
    sealed class CrossfadeAudio
    {
        readonly AudioSource[] voices;
        int active;
        AudioClip requested, following;
        float loopFade, elapsed, duration, outgoing, gain, handoffAt;
        float repeatFrom, repeatAt, introFade;
        bool aligned;

        internal float Volume { get; set; }
        internal AudioClip Current => voices[active].clip;
        internal float PositionSeconds => Current ? Position(voices[active]) : 0;

        internal CrossfadeAudio(GameObject owner, float volume)
        {
            Volume = gain = volume;
            voices = new AudioSource[2];
            for (int i = 0; i < voices.Length; i++)
            {
                voices[i] = owner.AddComponent<AudioSource>();
                voices[i].playOnAwake = false;
                voices[i].volume = 0;
            }
        }

        internal void Play(AudioClip clip, float fade = 1, float repeatFade = 0, AudioClip next = null,
            float handoffAt = 0, float repeatFrom = 0, float repeatAt = 0, float introFade = 0)
        {
            if (requested == clip && (clip == null || voices[active].isPlaying)) return;
            requested = clip;
            following = next;
            loopFade = repeatFade;
            this.handoffAt = handoffAt;
            this.repeatFrom = repeatFrom;
            this.repeatAt = repeatAt;
            this.introFade = introFade;
            Switch(clip, fade);
        }

        void Switch(AudioClip clip, float fade, bool matchingPassage = false, float position = 0)
        {
            // If another cue interrupts a fade, leave the louder source to finish fading out.
            if (voices[1 - active].volume > voices[active].volume) active = 1 - active;
            outgoing = voices[active].volume;
            active = 1 - active;
            AudioSource incoming = voices[active];
            incoming.Stop();
            incoming.clip = clip;
            incoming.volume = 0;
            incoming.loop = following == null && loopFade <= 0;
            if (clip)
            {
                incoming.timeSamples = Mathf.Clamp(Mathf.RoundToInt(position * clip.frequency), 0, clip.samples - 1);
                incoming.Play();
            }
            aligned = matchingPassage;
            elapsed = 0;
            duration = Mathf.Max(.01f, fade);
        }

        internal void Tick(float dt)
        {
            gain = Mathf.MoveTowards(gain, Volume, dt * .55f);
            AudioSource source = voices[active];
            if (source.clip && loopFade > 0)
            {
                float position = Position(source);
                float naturalEnd = source.clip.length - loopFade;
                float transitionAt = following ? (handoffAt > 0 ? handoffAt : naturalEnd) :
                    (repeatAt > 0 ? Mathf.Min(repeatAt, naturalEnd) : naturalEnd);
                if (!source.isPlaying || position >= transitionAt)
                {
                    bool handoff = following != null;
                    AudioClip next = handoff ? following : source.clip;
                    bool matchingPassage = handoff && handoffAt > 0 && source.isPlaying;
                    float fade = handoff && introFade > 0 ? introFade : loopFade;
                    float start = handoff ? 0 : repeatFrom;
                    if (source.isPlaying) start += Mathf.Max(0, position - transitionAt);
                    following = null;
                    Switch(next, fade, matchingPassage, start);
                    source = voices[active];
                }
            }

            elapsed = Mathf.Min(duration, elapsed + dt);
            float blend = duration > 0 ? elapsed / duration : 1;
            AudioSource previous = voices[1 - active];
            source.volume = source.clip ? gain * (aligned ? blend : Mathf.Sin(blend * Mathf.PI / 2)) : 0;
            previous.volume = outgoing * (aligned ? 1 - blend : Mathf.Cos(blend * Mathf.PI / 2));
            if (blend >= 1 && previous.clip)
            {
                previous.Stop();
                previous.clip = null;
                previous.volume = 0;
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
                    envelope = Mathf.Max(envelope, pulse * Mathf.Clamp01(voice.volume / .12f));
                }
            }
            return envelope;
        }

        static float Position(AudioSource source) => (float)source.timeSamples / source.clip.frequency;
    }
}
