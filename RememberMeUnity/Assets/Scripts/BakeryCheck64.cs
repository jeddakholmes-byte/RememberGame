using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace RememberMe
{
    public sealed partial class KitchenPrototype
    {
        IEnumerator VerifyBakeryPreview64()
        {
            yield return null;
            if (!BakeryOpen || !chapterPreview || !bakeryPreview || bakeryDeck.Length != 4)
                throw new InvalidOperationException("The title preview did not open the first 2x2 tray.");
            yield return BakeryQaClick("Lift the first lids");
            yield return BakeryQaClick("Tin A1");
            if (bakeryFirstLid != 0) throw new InvalidOperationException("The title preview was not interactive.");
            Debug.Log("V66_BAKERY_PREVIEW_PASS: diagnostic entry opens playable 2x2 pairing");
            Application.Quit();
        }

        IEnumerator BakeryQaClick(string label)
        {
            yield return null;
            var button = bakeryButtons.Find(b => b && b.interactable && b.name == label);
            if (!button) throw new InvalidOperationException("Missing bakery control " + label);
            Canvas.ForceUpdateCanvases();
            var rect = (RectTransform)button.transform;
            var pointer = new PointerEventData(EventSystem.current)
            {
                position = RectTransformUtility.WorldToScreenPoint(null, rect.TransformPoint(rect.rect.center)),
                button = PointerEventData.InputButton.Left
            };
            var hits = new List<RaycastResult>();
            EventSystem.current.RaycastAll(pointer, hits);
            if (hits.Count == 0 || ExecuteEvents.GetEventHandler<IPointerClickHandler>(hits[0].gameObject) != button.gameObject)
                throw new InvalidOperationException("The bakery artwork or UI covers " + label);
            ExecuteEvents.Execute(button.gameObject, pointer, ExecuteEvents.pointerClickHandler);
            yield return null;
        }

        IEnumerator VerifyBakery64()
        {
            if (!BakeryOpen || bakeryDeck.Length != 4) throw new InvalidOperationException("Pairing must open before orders.");
            yield return Capture("v67-bakery-setup");
            yield return BakeryQaClick("Lift the first lids");
            yield return Capture("v65-01-pairing");
            if (bakeryTimeLimit != 9) throw new InvalidOperationException("The 2 × 2 tray clock was not shortened.");
            yield return BakeryQaClick("Tin " + BakeryCoordinate(0));
            bakeryMemoryTime = .001f;
            yield return null;
            yield return null;
            yield return BakeryQaClick("Retry with more time");
            if (bakeryTimeLimit <= 9 || bakeryClockStarted)
                throw new InvalidOperationException("The retry did not extend and reset the tray clock.");
            for (int round = 0; round < BakeryRounds.Length; round++)
            {
                if (round == 3)
                {
                    if (bakeryDeck[bakeryHintFirst] == bakeryDeck[bakeryHintSecond])
                        throw new InvalidOperationException("The automatic hint did not exercise the false branch.");
                    yield return BakeryQaClick("Tin " + BakeryCoordinate(bakeryHintFirst));
                    yield return BakeryQaClick("Tin " + BakeryCoordinate(bakeryHintSecond));
                    while (bakerySecondLid >= 0) yield return null;
                    if (!bakeryMemoryApology) throw new InvalidOperationException("No response to Grandma’s incorrect hint.");
                    float frozen = bakeryMemoryTime;
                    yield return Capture("v65-02-pairing-apology");
                    if (bakeryMemoryTime != frozen) throw new InvalidOperationException("Pairing timer continued during the apology.");
                    yield return BakeryQaClick("Try another pair");
                }
                if (round == 4)
                {
                    yield return BakeryQaClick("Skip this tray");
                    if (Bakery.bakeryRound != round + 1) throw new InvalidOperationException("Skip did not advance the tray.");
                    continue;
                }
                for (int token = 0; token < bakeryDeck.Length / 2; token++)
                {
                    yield return BakeryQaClick("Tin " + BakeryCoordinate(Array.IndexOf(bakeryDeck, token)));
                    yield return BakeryQaClick("Tin " + BakeryCoordinate(Array.LastIndexOf(bakeryDeck, token)));
                    while (bakerySecondLid >= 0) yield return null;
                }
                yield return BakeryQaClick(round == BakeryRounds.Length - 1 ? "Put the tins away" : "Next tray");
            }
            if (!BakeryBetweenGames || bakeryOrderClockLabel)
                throw new InvalidOperationException("Orders started before the player opened the counter.");
            yield return Capture("v66-bakery-interlude");
            yield return BakeryQaClick("Open the family bakery");
            if (CafeQaFlag("skip-family-orders"))
            {
                yield return BakeryQaClick("Skip family orders");
                if (!BakeryBowlPending || Bakery.bakerySelected65 != 0 || bakeryApology)
                    throw new InvalidOperationException("Skipping orders did not reach the bowl transition.");
                Debug.Log("V67_BAKERY_SKIP_PASS");
            }
            for (int order = Bakery.bakeryOrder65; order < BakeryOrderCount; order++)
            {
                int count = order < 4 ? 3 : order < 7 ? 4 : 5;
                if (BakeryCount(RecipeMask65(false)) != count || OrderTimed65 != (order >= 2))
                    throw new InvalidOperationException("Wrong order progression at order " + order);
                if (order == 0) yield return Capture("v65-03-first-order");
                if (order == 2)
                {
                    bakeryOrderSeconds = .001f;
                    yield return null;
                    yield return null;
                    if (!bakeryApology || OrderTimed65)
                        throw new InvalidOperationException("Expired clock did not give the player time to continue.");
                    yield return BakeryQaClick("Try the corrected card");
                }
                if (order == 3)
                {
                    Bakery.bakeryWrongCard66 = MistakenCard65(RecipeMask65(false), count);
                    PaintBakery();
                    int wrong = RecipeMask65(true);
                    if (wrong == RecipeMask65(false)) throw new InvalidOperationException("No incorrect order card.");
                    for (int i = 0; i < BakeryFoods.Length; i++)
                        if (BakeryHas(wrong, i)) yield return BakeryQaClick(BakeryFoods[i]);
                    yield return BakeryQaClick("Check and serve");
                    if (!bakeryApology || Bakery.bakeryServed65 || RecipeMask65(true) != RecipeMask65(false))
                        throw new InvalidOperationException("Incorrect card did not reveal the correct pictures.");
                    float frozen = bakeryOrderSeconds;
                    yield return Capture("v65-04-order-apology");
                    if (bakeryOrderSeconds != frozen) throw new InvalidOperationException("Order clock continued during the apology.");
                    yield return BakeryQaClick("Try the corrected card");
                }
                int recipe = RecipeMask65(false);
                for (int i = 0; i < BakeryFoods.Length; i++)
                    if (BakeryHas(recipe, i) != BakeryHas(Bakery.bakerySelected65, i))
                        yield return BakeryQaClick(BakeryFoods[i]);
                if (order == 7) yield return Capture("v65-05-five-ingredients");
                yield return BakeryQaClick("Check and serve");
                if (!Bakery.bakeryServed65 || !bakeryHappyArt)
                    throw new InvalidOperationException("The family order did not display the happy painting.");
                if (order == 1) yield return Capture("v65-06-served-dad");
                var pantry = (int[])Bakery.bakeryPantry66.Clone();
                yield return BakeryQaClick(order == BakeryOrderCount - 1 ? "Go to the mixing bowl" : "Next order");
                if (order < BakeryOrderCount - 1)
                    for (int slot = 0; slot < pantry.Length; slot++)
                        if (pantry[slot] == Bakery.bakeryPantry66[slot])
                            throw new InvalidOperationException("A pantry slot stayed fixed after serving.");
            }
            yield return Capture("v67-bakery-bowl-handoff");
            yield return BakeryQaClick("Take the spoon");
            yield return Capture("v65-07-mixing");
            yield return BakeryQaClick("Start  ·  E");
            bakeryStirTime = 0;
            routeConfirm = true;
            yield return null;
            if (Bakery.bakeryFolds != 0) throw new InvalidOperationException("An off-zone interaction folded the dough.");
            for (int fold = 0; fold < BakeryFoldCount; fold++)
            {
                float expires = Time.unscaledTime + 8;
                while ((Mathf.Abs(BakeryMarkerPosition - BakeryBeatCenter) > .04f ||
                    Time.unscaledTime - bakeryLastFoldAt < .37f) && Time.unscaledTime < expires) yield return null;
                yield return BakeryQaClick("Stir  ·  E");
                if (Bakery.bakeryFolds != fold + 1) throw new InvalidOperationException("An in-zone interaction missed.");
                if (fold == 0)
                {
                    bakeryStirRemaining = .001f;
                    yield return null;
                    yield return null;
                    if (bakeryStirRunning || Bakery.bakeryFolds != 1)
                        throw new InvalidOperationException("Stirring expired without retaining completed folds.");
                    yield return Capture("v68-stir-timeout");
                    yield return BakeryQaClick("Continue with more time");
                    if (!bakeryStirRunning || bakeryStirRemaining < 19)
                        throw new InvalidOperationException("Stirring did not offer elastic retry time.");
                    Debug.Log("V68_BAKERY_TIMERS_PASS");
                }
            }
            yield return BakeryQaClick("Set the bowl down");
            if (storyDemo.step == Beat.Displaced65 || lines == null)
                throw new InvalidOperationException("The bakery skipped the room handoff.");
            yield return CafeQaRead();
            if (storyDemo.step != Beat.Displaced65 || BakeryOpen ||
                music.Current != Act1Game.LoadSoundtrack("Maze-Part1"))
                throw new InvalidOperationException("The bakery handoff did not reach the displaced house.");
            Debug.Log("V66_BAKERY_PASS: spoken hints, interlude, shuffled pantry, order recovery and room handoff");
        }

        IEnumerator VerifyGame65()
        {
            yield return CafeQaRead();
            yield return CafeQaVisit("Open the keepsake box", new Vector2(450,497));
            yield return CafeQaSelect(0);
            yield return CafeQaVisit("Put up the café sign");
            yield return CafeQaSelect(0);
            yield return CafeQaVisit(SugarRibbon63);
            yield return CafeQaVisit(PictureCard63);
            if (!Bakery.sawSugar || !Bakery.sawCard)
                throw new InvalidOperationException("The kitchen clues did not activate from their painted cupboards.");
            Debug.Log("V69_BAKERY_FIXTURES_PASS: sugar crock and picture card reached from the kitchen floor");
            yield return CafeQaVisit(Counter63);
            yield return VerifyBakery64();
            if (CafeQaFlag("bakery-only")) yield break;

            yield return CafeQaVisit("Look at the wrapped glass", readDialogue: false);
            if (!BakeryHas(storyDemo.displacedCare68, 0) || !hud.HasIllustration)
                throw new InvalidOperationException("The first maze missed the illustrated water-glass memory.");
            yield return Capture("v68-first-maze-water");
            yield return CafeQaRead();
            for (int i = 0; i < 6; i++)
            {
                if (storyDemo.displacedPasses65 != i || storyDemo.step != Beat.Displaced65)
                    throw new InvalidOperationException("The displaced route started a chapter early.");
                var previous = currentRoom;
                var doors = Array.FindAll(targets, item => item.Label.StartsWith("Try the door to ", StringComparison.Ordinal));
                int target = CafeQaFlag("cafe-report") ? doors.Length - 1 : 0;
                yield return CafeQaVisit(doors[target].Label);
                if (i < 5 && previous == currentRoom) throw new InvalidOperationException("A displaced door repeated its room.");
                if (i == 2) yield return Capture("v65-08-displaced-room");
            }
            if (!InPassages || passages[0].Length * PassageTile / Ppu < Act1Room.CemeterySize.x ||
                passages.Length * PassageTile / Ppu < Act1Room.CemeterySize.y)
                throw new InvalidOperationException("The maze did not open or is not larger than the cemetery.");

            if (!passagePaint || !passagePaint.shader.isSupported)
                throw new InvalidOperationException("The maze material is unsupported on this player.");
            yield return Capture("v66-maze-entrance");
            ListenInMaze66();
            if (mazeListenUntil66 <= Time.unscaledTime)
                throw new InvalidOperationException("The navigation hint did not light the next turn.");

            IEnumerator WalkMarker65(char marker)
            {
                var start = Vector2Int.FloorToInt(grace.Feet / PassageTile);
                var end = Vector2Int.FloorToInt(PassagePoint(marker) / PassageTile);
                var queue = new Queue<Vector2Int>();
                var parent = new Dictionary<Vector2Int, Vector2Int> {{start,start}};
                var steps = new[]{Vector2Int.left, Vector2Int.right, Vector2Int.up, Vector2Int.down};
                queue.Enqueue(start);
                while (queue.Count > 0 && !parent.ContainsKey(end))
                {
                    var cell = queue.Dequeue();
                    foreach (var step in steps)
                    {
                        var next = cell + step;
                        if (parent.ContainsKey(next) || PassageSolid(PassageAt(next.x,next.y))) continue;
                        parent.Add(next,cell);
                        queue.Enqueue(next);
                    }
                }
                if (!parent.ContainsKey(end)) throw new InvalidOperationException("Unreachable maze landmark " + marker);
                var path = new Stack<Vector2Int>();
                for (var cell = end; cell != start; cell = parent[cell]) path.Push(cell);
                while (path.Count > 0)
                {
                    var cell = path.Pop();
                    yield return WalkTo(new Vector2(cell.x+.5f,cell.y+.5f)*PassageTile);
                    yield return CafeQaRead();
                }
                yield return null;
            }

            yield return WalkMarker65('1');
            if (!BakeryHas(storyDemo.mazeMemories, 0)) throw new InvalidOperationException("The first note was missed.");
            string save = CaptureChapter();
            var feet = grace.Feet;
            LoadChapter(save);
            if (!InPassages || !BakeryHas(storyDemo.mazeMemories, 0) || mazeSeen65.Count < 2 ||
                Vector2.Distance(feet, grace.Feet) > 2)
                throw new InvalidOperationException("The maze checkpoint did not restore.");
            showMazeMap65 = true;
            yield return new WaitForSecondsRealtime(1.2f);
            if (!mazeMapCard65 || !mazeMapCard65.gameObject.activeSelf)
                throw new InvalidOperationException("The explored maze map did not open.");
            yield return Capture("v65-09-maze");
            HideMazeMap65();
            yield return WalkMarker65('4');
            if (!BakeryHas(storyDemo.mazeMemories, 3)) throw new InvalidOperationException("The caregiver note was missed.");
            yield return Capture("v66-care-trace");
            yield return WalkMarker65('5');
            yield return WalkMarker65('6');
            if ((storyDemo.mazeMemories & 56) != 56)
                throw new InvalidOperationException("One of the caregiver traces was missed.");
            yield return WalkMarker65('2');
            yield return WalkMarker65('3');
            yield return Capture("v66-maze-all-notes");
            yield return WalkMarker65('L');
            if ((storyDemo.mazeMemories & 7) != 7) throw new InvalidOperationException("The song is incomplete.");
            yield return WalkTo(passageExit);
            yield return null;
            if (nearby?.Label != "Open the glasshouse door")
                throw new InvalidOperationException("The final doorway is not reachable.");
            routeConfirm = true;
            yield return null;
            float deadline = Time.realtimeSinceStartup + 10;
            while (storyDemo.step != Beat.Glasshouse65 && Time.realtimeSinceStartup < deadline) yield return null;
            if (storyDemo.step != Beat.Glasshouse65) throw new InvalidOperationException("The maze did not collapse.");
            while (WaitingForBeat && Time.realtimeSinceStartup < deadline) yield return null;
            yield return Capture("v65-10-farewell");
            yield return CafeQaRead();
            if (currentRoom != Room.Bedroom || storyDemo.step != Beat.Photograph)
                throw new InvalidOperationException("Grace did not return to the real bedroom.");
            yield return CafeQaVisit("Take the kitchen photograph", new Vector2(450,497));
            yield return CafeQaVisit("Take the photograph to the hall");
            yield return CafeQaVisit("Go to Dad’s lamp");
            yield return CafeQaVisit("Sit beside Dad");
            if (!hud.ShowsPicture(Plate41("SofaTogether67")))
                throw new InvalidOperationException("The sofa dialogue did not show the shared photograph.");
            yield return Capture("v69-sofa-dialogue");
            yield return CafeQaSelect(CafeQaFlag("cafe-report") ? 1 : 0);
            if (storyDemo.step != Beat.End) throw new InvalidOperationException("The real-world epilogue did not end.");
            if (!creditsScreen66 || !creditsCue66 || creditsCue66.length < 125 || creditsCue66.length > 140)
                throw new InvalidOperationException("The film credits or soundtrack did not start.");
            if (!endingGallery68[0].enabled || !endingGallery68[0].sprite)
                throw new InvalidOperationException("The sofa photograph did not open the ending montage.");
            yield return Capture("v69-ending-sofa-photo", sparse: true);
            if (CafeQaFlag("cafe-report"))
            {
                if (CafeQaFlag("skip-ending-button-check"))
                    creditsScreen66.Find("Skip ending").GetComponent<UnityEngine.UI.Button>().onClick.Invoke();
                else routeCancel = true;
                yield return null;
                yield return null;
            }
            else
            {
                float galleryTime = EndingShots68.Length * EndingShotSeconds68;
                float creditDeadline = Time.unscaledTime + creditsCue66.length + 55f;
                while (creditsScreen66 && creditsTime66 < galleryTime - EndingShotSeconds68 + .9f &&
                    Time.unscaledTime < creditDeadline) yield return null;
                if (!endingGallery68[3].enabled || !endingGallery68[3].sprite)
                    throw new InvalidOperationException("The keepsakes did not close the ending montage.");
                yield return Capture("v68-ending-keepsakes", sparse: true);
                while (creditsScreen66 && creditsTime66 < galleryTime + 2 &&
                    Time.unscaledTime < creditDeadline) yield return null;
                if (!creditsText66.gameObject.activeSelf || hud.IsModal)
                    throw new InvalidOperationException("The rolling credits did not follow the photo montage.");
                var firstSticker = VisibleCreditSticker69();
                yield return Capture("v69-credits-opening", sparse: true);
                while (creditsScreen66 && creditsTime66 < creditsCue66.length * .86f && Time.unscaledTime < creditDeadline)
                    yield return null;
                if (!creditsScreen66 || VisibleCreditSticker69() == firstSticker)
                    throw new InvalidOperationException("The late credits did not rotate to another illustration.");
                yield return Capture("v69-credits-late", sparse: true);
                Debug.Log("V69_CREDITS_STICKERS_PASS: early and late artwork stays clear of the text");
                while (creditsScreen66 && Time.unscaledTime < creditDeadline) yield return null;
            }
            if (creditsScreen66 || !hud.IsModal)
                throw new InvalidOperationException("Care menu did not open when the credits finished.");
            yield return Capture("v66-ending-card");
            Debug.Log("V65_COMPLETE_PASS: six shifted doors, maze, goodbye, reality, ending " + storyDemo.endingChoice);
        }

        Texture VisibleCreditSticker69()
        {
            var textCorners = new Vector3[4];
            var artCorners = new Vector3[4];
            creditsText66.GetWorldCorners(textCorners);
            Texture visible = null;
            foreach (var art in creditsScreen66.GetComponentsInChildren<UnityEngine.UI.RawImage>())
            {
                var group = art.GetComponentInParent<CanvasGroup>();
                if (!group || group.alpha < .15f || !art.texture) continue;
                art.rectTransform.GetWorldCorners(artCorners);
                float left = Mathf.Min(artCorners[0].x, artCorners[1].x, artCorners[2].x, artCorners[3].x);
                float right = Mathf.Max(artCorners[0].x, artCorners[1].x, artCorners[2].x, artCorners[3].x);
                if (left < textCorners[2].x && right > textCorners[0].x)
                    throw new InvalidOperationException("A rolling-credit illustration overlaps the text column.");
                if (Mathf.Abs(art.rectTransform.rect.width / art.rectTransform.rect.height - 4f / 3f) > .01f)
                    throw new InvalidOperationException("A rolling-credit illustration changed the print aspect ratio.");
                visible = art.texture;
            }
            if (!visible) throw new InvalidOperationException("The rolling credits had no visible memory illustration.");
            return visible;
        }
    }
}
