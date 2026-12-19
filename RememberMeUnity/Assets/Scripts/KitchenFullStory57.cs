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
            Required("The last thunder rolls away.",new[]{"Say ‘one’ and wait for Dad","Just sit quietly with Dad"},choice=>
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
                    Say("Grace", Expression.Quiet, new[]{"One."}, () =>
                        Say("Dad", Expression.Warm, new[]{"Two."}, () => PauseBeat(1.2f, close)));
                }
                else PauseBeat(2.8f,close);
            });
        }

        RectTransform creditsScreen66, creditsText66;
        static readonly string[] EndingShots68 = { "SofaPhotoView67", "Boy41", "Bench41", "KeepsakeTable68" };
        static readonly string[] CreditMemories69 =
        {
            "SofaTogether67", "BakingPhoto57", "BiscuitBake41", "Boy41", "Bench41", "PorchReunion57",
            "MomRibbon67", "BedsideDetail67", "CareNight68", "CareWater68", "CareLamp68", "CareBell68",
            "PantryLinen41", "KeepsakeTable68", "NamedParcel41", "RecipeFold41"
        };
        const float EndingShotSeconds68 = 4.4f;
        const float CreditStickerSeconds69 = 7.4f;
        Image[] endingGallery68;
        CreditSticker69[] creditStickers69;
        string[] creditMemoryOrder69;
        AudioClip creditsCue66;
        float creditsTextHeight66, creditsTime66, creditsOpened66;

        sealed class CreditSticker69
        {
            public RectTransform frame;
            public CanvasGroup fade;
            public RawImage art;
            public int shown = -1;
        }

        void BeginCredits66()
        {
            hud.HideDialogue();
            hud.ShowHUD(false);
            hud.Picture(null);
            creditsCue66 = Act1Game.LoadSoundtrack("Light in the Dark - Philip Glass&Paul Leonard-Morgan");
            var credits = Resources.Load<TextAsset>(StoryText.Chinese ? "KitchenChapter/Data/EndingCredits.zh-CN" : "KitchenChapter/Data/EndingCredits");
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
            creditMemoryOrder69 = (string[])CreditMemories69.Clone();
            var random = new System.Random();
            for (int i = creditMemoryOrder69.Length - 1; i > 0; i--)
            {
                int other = random.Next(i + 1);
                (creditMemoryOrder69[i], creditMemoryOrder69[other]) = (creditMemoryOrder69[other], creditMemoryOrder69[i]);
            }
            creditStickers69 = new[] { CreateCreditSticker69(), CreateCreditSticker69() };
            const float headingHeight = 82;
            var ink = new Color(.96f, .91f, .80f);
            creditsText66 = KitchenRect(creditsScreen66, "Credits roll", new Rect(0, 0, 620, 1));
            var heading = KitchenText(creditsText66, "Credits heading", new Rect(0, 0, 620, headingHeight), "Remember Me", 64, ink);
            var script = Resources.Load<Font>("Story/GreatVibes-Regular");
            if (script) heading.font = script;
            heading.resizeTextForBestFit = false;
            var roll = KitchenText(creditsText66, "Credits copy", new Rect(0, headingHeight, 620, 1), credits.text, 28,
                ink, TextAnchor.UpperCenter);
            roll.resizeTextForBestFit = false;
            roll.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, Mathf.Ceil(roll.preferredHeight) + 2);
            creditsText66.anchorMin = creditsText66.anchorMax = new Vector2(.5f, 0);
            creditsText66.pivot = new Vector2(.5f, 1);
            creditsTextHeight66 = headingHeight + roll.rectTransform.rect.height;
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
            music.Volume = .38f;
            music.Play(creditsCue66, fade: .25f, oneShot: true);
        }

        CreditSticker69 CreateCreditSticker69()
        {
            var frame = KitchenRect(creditsScreen66, "Credit memory print", new Rect());
            frame.anchorMin = frame.anchorMax = new Vector2(.5f, .5f);
            frame.pivot = new Vector2(.5f, .5f);
            var fade = frame.gameObject.AddComponent<CanvasGroup>();
            fade.alpha = 0;
            fade.blocksRaycasts = fade.interactable = false;
            var shadow = KitchenFill(frame, "Print shadow", new Rect(), new Color(.01f, .01f, .01f, .72f)).rectTransform;
            shadow.anchorMin = Vector2.zero;
            shadow.anchorMax = Vector2.one;
            shadow.offsetMin = shadow.offsetMax = new Vector2(3, -5);
            var paper = KitchenFill(frame, "Paper border", new Rect(), new Color(.88f, .80f, .66f)).rectTransform;
            paper.anchorMin = Vector2.zero;
            paper.anchorMax = Vector2.one;
            paper.offsetMin = paper.offsetMax = Vector2.zero;
            var window = KitchenRect(paper, "Memory painting", new Rect());
            window.anchorMin = new Vector2(.06f, .08f);
            window.anchorMax = new Vector2(.94f, .96f);
            window.offsetMin = window.offsetMax = Vector2.zero;
            var artwork = window.gameObject.AddComponent<RawImage>();
            artwork.raycastTarget = false;
            return new CreditSticker69 { frame = frame, fade = fade, art = artwork };
        }

        void TickCreditStickers69(float rollTime, float remaining)
        {
            if (rollTime < 0) return;
            int current = Mathf.FloorToInt(rollTime / CreditStickerSeconds69);
            float gutter = (creditsScreen66.rect.width - creditsText66.rect.width) * .5f;
            float height = creditsScreen66.rect.height;
            float width = Mathf.Max(0, Mathf.Min(222, Mathf.Min(gutter - 48, height * .27f)));
            for (int side = 0; side < creditStickers69.Length; side++)
            {
                var sticker = creditStickers69[side];
                int index = (current & 1) == side ? current : current - 1;
                float elapsed = rollTime - index * CreditStickerSeconds69;
                const float transition = 1.45f;
                if (index < 0 || elapsed >= CreditStickerSeconds69 + transition || width < 32)
                {
                    sticker.fade.alpha = 0;
                    continue;
                }
                if (sticker.shown != index)
                {
                    var texture = Plate41(creditMemoryOrder69[index % creditMemoryOrder69.Length]).texture;
                    float aspect = (float)texture.width / texture.height;
                    const float printAspect = 4f / 3f;
                    float u = Mathf.Min(1, printAspect / aspect);
                    float v = Mathf.Min(1, aspect / printAspect);
                    sticker.art.uvRect = new Rect((1 - u) * .5f, (1 - v) * .5f, u, v);
                    sticker.art.texture = texture;
                    sticker.shown = index;
                }
                float arrive = elapsed / transition;
                float depart = (elapsed - CreditStickerSeconds69) / transition;
                float direction = side == 0 ? -1 : 1;
                float drift = elapsed / (CreditStickerSeconds69 + transition);
                sticker.fade.alpha = Mathf.SmoothStep(0, .96f, arrive) * Mathf.SmoothStep(1, 0, depart)
                    * Mathf.SmoothStep(0, 1, remaining / transition);
                sticker.frame.sizeDelta = new Vector2(width, width * .75f);
                sticker.frame.anchoredPosition = new Vector2(
                    direction * ((creditsText66.rect.width + gutter) * .5f + Mathf.SmoothStep(6, 0, arrive)),
                    -direction * height * .075f + Mathf.SmoothStep(-12, 14, drift));
                sticker.frame.localRotation = Quaternion.Euler(0, 0, direction * Mathf.SmoothStep(5, 2, drift));
                sticker.frame.localScale = Vector3.one * Mathf.SmoothStep(.94f, 1, arrive);
            }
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
            // A browser may have the clip but still be decoding it. Its length is
            // zero until Web Audio finishes. Keep the gallery usable on silent devices.
            bool decoded = creditsCue66 && creditsCue66.loadState == AudioDataLoadState.Loaded;
            float duration = decoded && creditsCue66.length > 0 ? creditsCue66.length : 131f;
            float galleryTime = EndingShots68.Length * EndingShotSeconds68;
            // Leave each photograph time onscreen when an expensive WebGL frame arrives.
            // Once the credits roll, follow elapsed time at every frame rate.
            if (creditsTime66 > 0)
            {
                float elapsed = Time.unscaledDeltaTime;
                creditsTime66 += creditsTime66 < galleryTime
                    ? Mathf.Min(elapsed, EndingShotSeconds68 * .25f)
                    : elapsed;
            }
            else if (!creditsCue66 || music.Current == creditsCue66 && music.IsPlaying ||
                Time.unscaledTime - creditsOpened66 > 5)
            {
                creditsTime66 = Mathf.Min(Time.unscaledDeltaTime, .1f);
            }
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
            float rollTime = creditsTime66 - galleryTime;
            creditsText66.gameObject.SetActive(rollTime >= 0);
            TickCreditStickers69(rollTime, duration - creditsTime66);
            float progress = Mathf.Clamp01(rollTime / Mathf.Max(1, duration - galleryTime));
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
            creditStickers69 = null;
            creditMemoryOrder69 = null;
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
