using UnityEngine;

namespace RememberMe
{
    // Indoor air and rain are independent beds: changing rooms never restarts the weather.
    internal sealed class AmbientBridge57 : MonoBehaviour
    {
        static AmbientBridge57 instance;
        CrossfadeAudio player, room;
        static AudioClip roomClip;
        internal static float RainCutoff { get; private set; }
        internal static float RainLevel { get; private set; }
        internal static CrossfadeAudio Player
        {
            get
            {
                if(!instance)
                {
                    instance=new GameObject("Remember Me · continuous ambience").AddComponent<AmbientBridge57>();
                    DontDestroyOnLoad(instance.gameObject);
                    instance.player=new CrossfadeAudio(instance.gameObject,.18f,true);
                    instance.room=new CrossfadeAudio(instance.gameObject,0,true);
                }
                return instance.player;
            }
        }
        internal static void Set(AudioClip rain, float rainLevel, float cutoff, float roomLevel,
            float loopFade = 3f)
        {
            var bed=Player;
            rain=RainForRoom(rain,cutoff);
            RainLevel=rainLevel; RainCutoff=cutoff;
            bed.Volume=rainLevel;
            bed.SetFilter(cutoff);
            // A longer tail overlap hides the edit inside the supplied rain recording.
            bed.Play(rain,fade:Mathf.Max(3f,loopFade),repeatFade:loopFade);
            if(!roomClip)roomClip=Act1Game.LoadSoundtrack("RoomTone");
            instance.room.Volume=roomLevel;
            instance.room.Play(roomClip,fade:2.5f,repeatFade:2.5f);
        }
        internal static AudioClip RainForRoom(AudioClip rain, float cutoff)
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            // Web audio does not implement native DSP filters. These copies carry the same indoor EQ.
            if(rain && cutoff<2000)
            {
                if(rain.name=="HouseRain") return Act1Game.LoadSoundtrack("HouseRainIndoor");
                if(rain.name=="thunder&rain") return Act1Game.LoadSoundtrack("NightRainIndoor");
            }
#endif
            return rain;
        }
        void Update()
        {
            player?.Tick(Time.unscaledDeltaTime);
            room?.Tick(Time.unscaledDeltaTime);
        }
    }

    public sealed partial class KitchenPrototype
    {
        float worryClock57;
        float clockTick57;
        AudioSource hallClock;
        bool clockEchoPending;
        void TickStoryAudio57()
        {
            float storm=StoryStorm57;
            bool outside=currentRoom==Room.Porch || currentRoom==Room.Court || currentRoom==Room.Garden;
            bool garden=currentRoom==Room.Garden;
            bool ending=storyDemo.step==Beat.Photograph || storyDemo.step==Beat.Sit || storyDemo.step==Beat.End;
            // rainfall.ogg includes the cemetery's open-air soundscape. Never bring it into the house.
            AmbientBridge57.Set(storm>.001f?Act1Game.LoadSoundtrack("HouseRain"):null,
                storm*(outside?.22f:ending?.055f:.10f),outside?22000:ending?1600:1400,
                garden?.035f:outside?.025f:.12f);
            bool closeup=insert || hud.HasIllustration;
            // Keepsake and directional music-box voices play above the continuing score.
            bool singing = familyVoice && familyVoice.isPlaying;
            bool careMemory = InPassages && storyDemo.memoryMaze65 && hud.HasIllustration;
            music.SetFocus(careMemory || singing || closeup, careMemory ? 0 : singing ? .70f : .82f);
            float cutoff=storyDemo.step==Beat.Chase?Mathf.Lerp(2400,18000,storyDemo.dadCalmed?1:storyDemo.photos/3f):
                storyDemo.step==Beat.Maze || storyDemo.step==Beat.Lamp?2400:22000;
            music.SetFilter(cutoff);
            TickHallClock();
            if(storyDemo.step==Beat.Chase && !storyDemo.dadCalmed && CanExplore && shadowDad.enabled)
            {
                worryClock57+=Time.deltaTime;
                if(worryClock57>9 && toastLeft<=0)
                {
                    worryClock57=0;
                    Notice(null,storyDemo.photos==0?"Dad: Mom? Take my hand. It’s slippery out there.":"Dad: Mom, please just stay inside...",2.8f);
                }
            }
        }
        void SoundRememberedClock()
        {
            clockTick57 = 0;
            clockEchoPending = true;
            clockTick57 = 1.35f;
        }

        void TickHallClock()
        {
            bool chase = storyDemo.step == Beat.Chase;
            bool byRecoveredPrint = chase && storyDemo.photos > 0 && (currentRoom == Room.Parlor || currentRoom == Room.Hall);
            bool atPorchReunion = currentRoom == Room.Porch && storyDemo.step == Beat.Exit && storyDemo.leftThroughPorch;
            if (!byRecoveredPrint && !atPorchReunion)
                clockEchoPending = false;
            clockTick57 = Mathf.Max(0, clockTick57 - Time.deltaTime);
            if (clockTick57 == 0) clockEchoPending = false;
            float level = 0;
            if (!hud.IsModal && Time.deltaTime > 0 && !hud.HasIllustration && !insert)
            {
                if (currentRoom == Room.Hall)
                {
                    float distance = Vector2.Distance(grace.Feet, new Vector2(575,320));
                    level = Mathf.Lerp(.065f, .018f, Mathf.Clamp01(distance / 650));
                }
                if (clockEchoPending) level = Mathf.Max(level, .045f);
            }
            SceneSounds.TickClock(ref hallClock, gameObject, level);
        }

        void CalmDadAtSong()
        {
            storyDemo.dadCalmed=true;
            PlayRelaxMusic();
            Notice(null,"He stops at the familiar song. His hands are shaking.",2.8f);
        }
    }
}
