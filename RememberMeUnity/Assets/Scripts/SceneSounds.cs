using UnityEngine;

namespace RememberMe
{
    internal static class SceneSounds
    {
        const string Foley = "Soundtrack/Foley/";
        static AudioClip[] wood, leaves;
        static AudioClip open, close, drink, pull;
        internal static event System.Action<AudioSource, AudioClip> DoorPlayed;

        internal static void PullDoor(AudioSource source, float volume)
        {
            if (!pull) pull = Resources.Load<AudioClip>(Foley + "PullDoor");
            if (pull) PlayDoor(source, pull, volume, 1);
            else Door(source, true, volume);
        }

        internal static void TickClock(ref AudioSource source, GameObject owner, float target)
        {
            if (!source)
            {
                if (target <= 0) return;
                var clip = Resources.Load<AudioClip>(Foley + "Clock");
                if (!clip) return;
                var clock = new GameObject("Quiet room clock");
                clock.transform.SetParent(owner.transform, false);
                source = clock.AddComponent<AudioSource>();
                clock.AddComponent<AudioLowPassFilter>().cutoffFrequency = 1650;
                source.playOnAwake = false;
                source.loop = true;
                source.clip = clip;
                source.volume = 0;
                AudioPreferences.Register(source);
            }
            float level = Mathf.MoveTowards(AudioPreferences.Level(source), target, .12f * Time.unscaledDeltaTime);
            AudioPreferences.SetVolume(source, level);
            if (level > 0 && !source.isPlaying) source.Play();
            if (level == 0 && source.isPlaying) source.Stop();
        }

        internal static AudioClip Drink
        {
            get
            {
                if (!drink) drink = Resources.Load<AudioClip>(Foley + "Drink");
                return drink;
            }
        }

        internal static void Door(AudioSource source, bool opening, float volume)
        {
            if (opening && !open) open = Resources.Load<AudioClip>(Foley + "DoorOpen");
            if (!opening && !close) close = Resources.Load<AudioClip>(Foley + "DoorClose");
            var clip = opening ? open : close;
            if (clip) PlayDoor(source, clip, volume, Random.Range(.98f, 1.02f));
        }

        static void PlayDoor(AudioSource source, AudioClip clip, float volume, float pitch)
        {
            source.pitch = pitch;
            source.PlayOneShot(clip, volume);
            DoorPlayed?.Invoke(source, clip);
        }

        internal static void Step(AudioSource source, bool outdoors, ref int last, float volume)
        {
            var clips = outdoors ? leaves ??= Resources.LoadAll<AudioClip>(Foley + "leaves") :
                wood ??= Resources.LoadAll<AudioClip>(Foley + "wooden");
            if (clips.Length == 0) return;
            bool skipLast = clips.Length > 1 && last >= 0 && last < clips.Length;
            int index = Random.Range(0, skipLast ? clips.Length - 1 : clips.Length);
            if (skipLast && index >= last) index++;
            last = index;
            source.pitch=Random.Range(.97f,1.03f);
            source.PlayOneShot(clips[index], volume);
        }
    }
}
