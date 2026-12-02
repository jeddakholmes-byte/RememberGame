using System;
using UnityEngine;
using Expression = RememberMe.Act1Game.Expression;

namespace RememberMe
{
    public sealed partial class KitchenPrototype
    {
        void StoryPainting57(string name, float seconds, Action after)
        {
            hud.Picture(null);
            BeginInsert(name);
            var painting=PlacePainting(name);
            PauseBeat(seconds,()=>{EndInsert();after();},t=>
            {
                insert.alpha=Ease(0,.16f,t)*(1-Ease(.84f,1,t));
                float zoom=Mathf.Lerp(1,1.04f,t);
                painting.rectTransform.localScale=Vector3.one*zoom;
            });
        }

        void ComfortGrandma57(int choice, Action after)
        {
            storyDemo.comfortChoice=choice==0?"hold_hand":"lean_against";
            SaveChapter();
            var origin=graceAtBench.transform.position;
            PauseBeat(2.1f,()=>
                Say("Grace",Expression.Warm,new[]{choice==0?"Your hands are so warm, Grandma.":"You still smell like warm butter, Grandma."},after),t=>
            {
                // Stay anchored to the seat; two tiny squeezes echo their familiar count.
                float touch=choice==0?.012f*(Mathf.Sin(t*Mathf.PI*4)*Mathf.Sin(t*Mathf.PI)):-.055f*Ease(0,.6f,t);
                graceAtBench.transform.position=origin+new Vector3(touch,0,0);
            });
        }

        void FinalChoice57()
        {
            var thunder=Resources.Load<AudioClip>("KitchenChapter/Audio/RM_Swell");
            if(thunder)sound.PlayOneShot(thunder,.12f);
            Required("The last thunder rolls away.",new[]{"Whisper \"One...\"","Just sit quietly with Dad"},choice=>
            {
                storyDemo.endingChoice=choice==0?"count_to_two":"quiet_sit";
                Action close=()=>
                {
                    StoryPainting57("SofaEnding57",3.5f,()=>
                    {
                        storyDemo.step=Beat.End;
                        ConfigureStoryRoom();
                        SaveChapter();
                        Play("RM_Chime",.14f);
                        ShowEnding();
                    });
                };
                if(choice==0)
                {
                    hud.Dialogue("Grace","...One.",graceFaces[(int)Expression.Quiet]);
                    PauseBeat(.65f,()=>{
                        hud.HideDialogue();
                        Say("Dad",Expression.Warm,new[]{"Two."},close);
                    });
                }
                else PauseBeat(2.8f,close);
            });
        }

        void RecordEnding57()
        {
            var session=Story41Log.Data;
            session.act2_route=storyDemo.leftThroughPorch?"B":"A";
            var keys=session.key_behaviors;
            keys.storm_bump_count=storyDemo.touches;
            keys.storm_adaptivity_triggered=storyDemo.touches>=2;
            keys.photos_collected_count=storyDemo.leftThroughPorch && storyDemo.photos<2?storyDemo.photos+1:storyDemo.photos;
            if(storyDemo.leftThroughPorch)session.photo_2_collected=true;
            keys.act3_comfort_choice=storyDemo.comfortChoice;
            keys.act3_looked_back=storyDemo.lookedBack;
            keys.act3_stayed_a_little=storyDemo.stayedLittle;
            keys.epilogue_ending_choice=storyDemo.endingChoice;
            var cafe = storyDemo.cafe;
            if (cafe != null)
            {
                keys.cafe_sign = cafe.signName;
                keys.cafe_package = cafe.packingMethod;
                keys.cafe_family_job = cafe.helperRole;
                keys.cafe_shelter = cafe.chairChoice == 1 ? "porch" : "glasshouse";
                keys.cafe_buttons = cafe.buttons;
                keys.cafe_clues_seen = (cafe.cupboardSeen ? 1 : 0) + (cafe.windowSeen ? 1 : 0) + (cafe.coatSeen ? 1 : 0);
                keys.cafe_door_wedged = cafe.doorWedged;
                session.act2_route = keys.cafe_shelter;
                session.act2_biscuit_delivered = cafe.biscuitDelivered;
            }
        }
    }
}
