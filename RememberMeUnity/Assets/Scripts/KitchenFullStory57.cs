using System;
using UnityEngine;
using UnityEngine.UI;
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
                    storyDemo.step=Beat.End;
                    ConfigureStoryRoom();
                    SaveChapter();
                    BeginCredits66();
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

        RectTransform creditsScreen66, creditsText66;
        static readonly string[] EndingShots68 = { "SofaPhotoView67", "Boy41", "Bench41", "KeepsakeTable68" };
        const float EndingShotSeconds68 = 4.4f;
        Image[] endingGallery68;
        AudioClip creditsCue66;
        float creditsTextHeight66, creditsTime66, creditsOpened66;
        bool creditsMusicStarted66;

        void BeginCredits66()
        {
            hud.HideDialogue();
            hud.ShowHUD(false);
            hud.Picture(null);
            creditsCue66 = Act1Game.LoadSoundtrack("Light in the Dark - Philip Glass&Paul Leonard-Morgan");
            var credits = Resources.Load<TextAsset>("KitchenChapter/Data/EndingCredits");
            creditsScreen66 = KitchenFill(hud.OverlayRoot, "End credits", new Rect(), new Color(.035f, .038f, .033f)).rectTransform;
            creditsScreen66.anchorMin = Vector2.zero;
            creditsScreen66.anchorMax = Vector2.one;
            creditsScreen66.offsetMin = creditsScreen66.offsetMax = Vector2.zero;
            endingGallery68 = new Image[EndingShots68.Length];
            for (int i = 0; i < EndingShots68.Length; i++)
            {
                var shot = KitchenFill(creditsScreen66, EndingShots68[i], new Rect(), Color.white);
                shot.rectTransform.anchorMin = new Vector2(.055f, .075f);
                shot.rectTransform.anchorMax = new Vector2(.945f, .925f);
                shot.rectTransform.pivot = new Vector2(.5f, .5f);
                shot.rectTransform.offsetMin = shot.rectTransform.offsetMax = Vector2.zero;
                shot.sprite = Plate41(EndingShots68[i]);
                shot.preserveAspect = true;
                shot.enabled = i == 0;
                endingGallery68[i] = shot;
            }
            var roll = KitchenText(creditsScreen66, "Credits roll", new Rect(0, 0, 620, 1), credits.text, 28,
                new Color(.96f, .91f, .80f), TextAnchor.UpperCenter);
            creditsText66 = roll.rectTransform;
            creditsText66.anchorMin = creditsText66.anchorMax = new Vector2(.5f, 0);
            creditsText66.pivot = new Vector2(.5f, 1);
            creditsTextHeight66 = Mathf.Ceil(roll.preferredHeight);
            creditsText66.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, creditsTextHeight66 + 2);
            creditsText66.gameObject.SetActive(false);
            var skip = KitchenButton(creditsScreen66, "Skip ending", new Rect(0, 0, 170, 42), () => FinishCredits68(true));
            var skipRect = (RectTransform)skip.transform;
            skipRect.anchorMin = skipRect.anchorMax = skipRect.pivot = Vector2.one;
            skipRect.anchoredPosition = new Vector2(-20, -18);
            skip.image.color = new Color(.13f, .14f, .12f, .92f);
            KitchenText(skipRect, "Skip label", new Rect(0, 0, 170, 42), "Esc  ·  Skip ending", 19, BakeryCream);
            creditsTime66 = 0;
            creditsOpened66 = Time.unscaledTime;
            creditsMusicStarted66 = false;
            music.Volume = .38f;
            music.Play(creditsCue66, fade: .25f, oneShot: true);
        }

        bool TickCredits66(bool cancel)
        {
            if (!creditsScreen66) return false;
            if (StoryInput.Consume(cancel))
            {
                FinishCredits68(true);
                return true;
            }
            motor.CanMove = false;
            motor.SetInput(Vector2.zero, false, false);
            hud.TakeContinue();
            float duration = creditsCue66 ? creditsCue66.length : 131f;
            bool followingCue = music.Current == creditsCue66 && music.IsPlaying;
            if (followingCue)
            {
                creditsMusicStarted66 = true;
                creditsTime66 = Mathf.Max(creditsTime66, music.PositionSeconds);
            }
            else if (creditsMusicStarted66) creditsTime66 = duration;
            else if (!creditsCue66 || Time.unscaledTime - creditsOpened66 > 5)
                creditsTime66 += Time.unscaledDeltaTime;
            float galleryTime = EndingShots68.Length * EndingShotSeconds68;
            const float overlap = .62f;
            for (int i = 0; i < endingGallery68.Length; i++)
            {
                float local = creditsTime66 - i * EndingShotSeconds68;
                var shot = endingGallery68[i];
                shot.enabled = local >= 0 && local < EndingShotSeconds68 + overlap;
                float opacity = i == 0 ? 1 : Mathf.SmoothStep(0, 1, local / overlap);
                if (i == endingGallery68.Length - 1)
                    opacity *= 1 - Mathf.SmoothStep(0, 1, (local - EndingShotSeconds68 + overlap) / overlap);
                shot.color = new Color(1, 1, 1, opacity);
            }
            creditsText66.gameObject.SetActive(creditsTime66 >= galleryTime);
            float progress = Mathf.Clamp01((creditsTime66 - galleryTime) / Mathf.Max(1, duration - galleryTime));
            float travel = creditsScreen66.rect.height + creditsTextHeight66;
            creditsText66.anchoredPosition = Vector2.up * (-28 + (travel + 32) * progress);
            if (progress >= 1)
            {
                Debug.Log("V66_CREDITS_COMPLETE: " + duration.ToString("F2") + " seconds");
                FinishCredits68(false);
            }
            return true;
        }

        void FinishCredits68(bool skipped)
        {
            if (!creditsScreen66) return;
            creditsScreen66.gameObject.SetActive(false);
            Destroy(creditsScreen66.gameObject);
            creditsScreen66 = creditsText66 = null;
            endingGallery68 = null;
            if (skipped)
            {
                music.Play(null, fade: .55f);
                Debug.Log("V68_ENDING_SKIP_PASS");
            }
            ShowEnding();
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
