using UnityEngine;

namespace RememberMe
{
    // One rain/room bed survives chapter loads and continues through painted transitions.
    internal sealed class AmbientBridge57 : MonoBehaviour
    {
        static AmbientBridge57 instance;
        CrossfadeAudio player;
        internal static CrossfadeAudio Player
        {
            get
            {
                if(!instance)
                {
                    instance=new GameObject("Remember Me · continuous ambience").AddComponent<AmbientBridge57>();
                    DontDestroyOnLoad(instance.gameObject);
                    instance.player=new CrossfadeAudio(instance.gameObject,.18f);
                }
                return instance.player;
            }
        }
        void Update()=>player?.Tick(Time.unscaledDeltaTime);
    }

    public sealed partial class KitchenPrototype
    {
        Room? lastAudioRoom57;
        bool? wasKitchen57;
        CrossfadeAudio warmth57;
        float worryClock57;
        void TickStoryAudio57()
        {
            bool kitchen=currentRoom==Room.Kitchen && !IsHouseMaze && storyDemo.step!=Beat.Chase;
            bool warm=kitchen || currentRoom==Room.Garden;
            if(lastAudioRoom57!=currentRoom || wasKitchen57!=warm)
            {
                lastAudioRoom57=currentRoom;wasKitchen57=warm;
                var ambient=AmbientBridge57.Player;
                ambient.Volume=warm?.07f:.18f;
                var roomTone=Resources.Load<AudioClip>("Soundtrack/RoomTone");
                ambient.Play(warm?roomTone:Act1Game.LoadSoundtrack("rainfall"),fade:2.2f,repeatFade:2.5f);
                ambient.SetFilter(warm || currentRoom==Room.Porch?22000:1800);
            }
            bool closeup=insert || hud.HasIllustration || musicBoxVoice && musicBoxVoice.isPlaying;
            music.SetFocus(closeup);
            float cutoff=storyDemo.step==Beat.Chase?Mathf.Lerp(2400,18000,storyDemo.dadCalmed?1:storyDemo.photos/3f):
                storyDemo.step==Beat.Maze || storyDemo.step==Beat.Lamp?2400:22000;
            music.SetFilter(closeup?Mathf.Min(cutoff,3800):cutoff);
            if(warmth57==null)warmth57=new CrossfadeAudio(gameObject,0);
            bool remembering=storyDemo.step==Beat.Chase && storyDemo.photos>0 && !storyDemo.dadCalmed;
            warmth57.Volume=remembering?.035f*storyDemo.photos:0;
            warmth57.Play(remembering?Resources.Load<AudioClip>("KitchenChapter/Audio/RM_StoryKeepsake"):null,fade:2);
            warmth57.Tick(Time.unscaledDeltaTime);
            if(storyDemo.step==Beat.Chase && !storyDemo.dadCalmed && CanExplore && shadowDad.enabled)
            {
                worryClock57+=Time.deltaTime;
                if(worryClock57>9 && toastLeft<=0)
                {
                    worryClock57=0;
                    Notice(null,storyDemo.photos==0?"Dad: Where did she go? The steps are too wet...":"Dad: Mom, please just stay inside...",2.8f);
                }
            }
        }
        void CalmDadAtCount57()
        {
            storyDemo.dadCalmed=true;
            PlayRelaxMusic();
            Notice(null,"He stops at the familiar count. His hands are shaking.",2.8f);
        }
    }
}
