using UnityEngine;

namespace RememberMe
{
    internal static class SceneSounds
    {
        const string Foley = "Soundtrack/Foley/";
        static AudioClip[] wood, leaves;
        static AudioClip open, close, drink;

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
            source.pitch=Random.Range(.98f,1.02f);
            if (clip) source.PlayOneShot(clip, volume);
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
