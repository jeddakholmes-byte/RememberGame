using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering;


namespace RememberMe
{
    public sealed partial class Act1Game : MonoBehaviour
    {
        internal enum Expression { Neutral, Warm, Surprise, Concern, Reflective, Tense, Grief, Quiet }

        Sprite[] graceExpressions, grandmaExpressions, momExpressions, dadExpressions;

        public GraceMotor Grace;
        public Camera WorldCamera;
        public Act1HUD HUD;
        public Act1Room[] Rooms;
        public Sprite Cover, Gravestone, ClosedParcel, OpenParcel, Mechanism, WindowView, WalkHomeInRain;
        public Sprite PuddleReflection;
        public Sprite GracePortrait, MomPortrait, DadPortrait, DadSadPortrait, GrandmaPortrait, GrandpaPortrait, UnclePortrait, AuntPortrait;
        public AudioClip TitleMusic, BoxMusic, Hinge, Latch, Gravel, Board, Cloth;
        CrossfadeAudio music, ambience, rememberedSong;
        AudioSource nightClock;
        bool dawnClock;
        AudioSource effects, footsteps;
        AudioClip prologueRain, cemeteryRain, funeralMusic, argumentMusic;
        // Onsets of thunder rolls measured in 50 ms RMS windows of thunder&rain.wav.
        static readonly float[] ThunderOnsets = { 1.90f, 3.90f, 6.80f, 10.90f, 15.70f, 24.50f, 27.85f,
            68.85f, 93.80f, 95.75f, 115.15f, 117.55f, 123.05f };
        AudioClip windingClick;
        Act1Room room;
        Act1Story story = new();
        Act1Target nearby;
        bool atTitle, busy, read, menuSave, qa;
        bool gateCallLatched;
        bool butterflyGuiding, cemeteryPan;
        Vector2 butterflyPosition;
        float butterflyArrivedAt;
        int gateCalls, qaMomPans;
        bool qaWideView, qaCloseParcelOverview;
        Vector2 qaDirection;
        bool qaSprint;
        int lastGravelStep = -1, lastWoodStep = -1;
        int lastGrandmaStep = -1, lastDadStep = -1, lastMomStep = -1;
        string saveFile;
        StoryStage? lastAutosave;
        (PrologueStep progress, PrologueRoom room, bool heardParents) lastPrologueAutosave;
        Act1Prologue prologue;
        bool InPrologue => story.Prologue != PrologueStep.None;
        internal static Act1Story RestoreOnStart;
        internal static GameSaveSlots.Entry TransferSlot;
        readonly DialogueReplay dialogueReplay = new();
        SpokenLine activeLine;
        AudioSource familyVoice;

        static bool openedChapterLink;

        static bool openingShown;
        IEnumerator Start()
        {
            Grace.WalkSpeed = GraceMotor.HomeWalk;
            Grace.RunSpeed = GraceMotor.HomeRun;
            Grace.CrouchSpeed = GraceMotor.HomeCrouch;
            if (Application.isMobilePlatform)
            {
                int refreshRate = Mathf.RoundToInt((float)Screen.currentResolution.refreshRateRatio.value);
                Application.targetFrameRate = Mathf.Clamp(refreshRate, 30, 120);
            }
            else
            {
                // Render on each display refresh, including 120 Hz when available.
                QualitySettings.vSyncCount = 1;
                Application.targetFrameRate = -1;
            }
#if UNITY_WEBGL && !UNITY_EDITOR
            qa = Uri.TryCreate(Application.absoluteURL, UriKind.Absolute, out var page) && page.Query == "?remember-smoke=1";
            if (!openedChapterLink && page != null &&
                (Story41Link.QueuePreview(page.Query) ||
                 page.Query == "?kitchen=1" || page.Query == "?kitchen-check=1"))
            {
                openedChapterLink = true;
                enabled = false;
                UnityEngine.SceneManagement.SceneManager.LoadScene("Kitchen");
                yield break;
            }
            saveFile = qa ? "remember-me-qa" : "remember-me-act-one";
            // Keep Unity's default keyboard capture: this player has no HTML text fields.
            // Some editor versions omit WebGLModule from the generated player references.
            if (qa && Act1Story.TryRead(saveFile, out var prior) && prior.Stage == StoryStage.OpenParcel)
                Debug.Log("REMEMBER_WEB_SAVE_RELOADED");
#else
            string[] args = Environment.GetCommandLineArgs();
            if (!openedChapterLink && Array.IndexOf(args, "-kitchen-check") >= 0)
            {
                openedChapterLink = true;
                enabled = false;
                UnityEngine.SceneManagement.SceneManager.LoadScene("Kitchen");
                yield break;
            }
            qa = Array.IndexOf(args, "-remember-smoke") >= 0;
            saveFile = Path.Combine(Application.persistentDataPath, qa ? "qa-act1.json" : "act1.json");
#endif
            if (qa) Debug.Log("REMEMBER_SMOKE_STARTED");
            if (qa){QualitySettings.vSyncCount=0;Application.targetFrameRate=60;}
            HUD.Initialize();
            graceExpressions = LoadGraceExpressions();
            grandmaExpressions = LoadGrandmaExpressions();
            momExpressions = LoadMomExpressions();
            dadExpressions = LoadDadExpressions();
            music = new CrossfadeAudio(gameObject, .42f);
            rememberedSong = new CrossfadeAudio(gameObject, .085f);
            familyVoice = gameObject.AddComponent<AudioSource>();
            AudioPreferences.Register(familyVoice,false);
            ambience = AmbientBridge57.Player;
            prologueRain = AmbientBridge57.RainForRoom(LoadSoundtrack("thunder&rain"),1400);
            cemeteryRain = LoadSoundtrack("rainfall");
            funeralMusic = LoadSoundtrack(AudioTiming57.CemeteryScore);
            argumentMusic = LoadSoundtrack(AudioTiming57.FlashbackScore);
            effects = Audio(false, .42f);
            footsteps = Audio(false, .55f);
            Grace.Footfall += PlayFootfall;
            windingClick = Resources.Load<AudioClip>("MusicBox/Winding");
            HUD.Fade(0);
            if (!qa) GameSaveSlots.ImportLegacy(saveFile, KitchenPrototype.ChapterSaveKey);
            bool albumLink = !openedChapterLink && Uri.TryCreate(Application.absoluteURL, UriKind.Absolute, out var link) && link.Query == "?scene=album";
            if (!openingShown && RestoreOnStart == null && !albumLink && !openedChapterLink)
            {
                openingShown = true;
                atTitle = true;
                Grace.CanMove = false;
                yield return OpeningWords();
                music.Volume = .32f;
                music.Play(TitleMusic, fade: 1.2f, repeatFade: 2f);
                yield return TeamCredit();
            }
            Title();
            if (qa)
            {
                if (!TitleMusic || TitleMusic.name != "Title" || music.Current != TitleMusic)
                    throw new InvalidOperationException("The title soundtrack did not start.");
                Debug.Log("REMEMBER_TITLE_AUDIO_PASS");
            }
            if (RestoreOnStart != null)
            {
                var saved = RestoreOnStart;
                RestoreOnStart = null;
                var transfer = TransferSlot;
                TransferSlot = null;
                if (transfer != null) DialogueJournal.Restore(transfer.history);
                Restore(saved);
                ContinueSavedDialogue(transfer?.dialogue);
                yield break;
            }
#if !UNITY_WEBGL || UNITY_EDITOR
            if (qa && Array.IndexOf(Environment.GetCommandLineArgs(), "-verify-score-handoff") >= 0)
            {
                yield return VerifyScoreHandoff65();
                yield break;
            }
            if (qa && Array.IndexOf(Environment.GetCommandLineArgs(), "-bakery-menu-check") >= 0)
            {
                yield return null;
                HUD.ChooseForVerification(2);
                if (!HUD.SoundSettingsOpen) throw new InvalidOperationException("The title settings did not open.");
                HUD.CloseSoundSettings();
                if (!HUD.IsModal) throw new InvalidOperationException("Settings did not return to the title.");
                Debug.Log("V66_TITLE_SETTINGS_PASS");
                Story41Link.QueuePreview("?scene=bakery");
                UnityEngine.SceneManagement.SceneManager.LoadScene("Kitchen");
                yield break;
            }
            if (qa && KitchenPrototype.StorageArgument63("-cafe-read-slot") >= 0)
            {
                yield return null;
                HUD.ChooseForVerification(1);
                yield return null;
                HUD.ChooseForVerification(KitchenPrototype.StorageArgument63("-cafe-read-slot"));
                yield break;
            }
#endif
#if UNITY_WEBGL && !UNITY_EDITOR
            if (qa && page.Fragment == "#reopen")
            {
                yield return null;
                HUD.ChooseForVerification(1);
                yield return null;
                HUD.ChooseForVerification(GameSaveSlots.Auto);
            }
            else if (qa) StartCoroutine(CafeWalkCheck63());
#else
            if (qa) StartCoroutine(Array.IndexOf(Environment.GetCommandLineArgs(), "-cafe-walk") >= 0 ? CafeWalkCheck63() : Smoke());
#endif
            else if (albumLink)
            {
                openedChapterLink=true;
                atTitle=false;busy=true;HUD.HideTitleKeepsakes();HUD.HideMenu();
                Story41Log.Begin();
                story=new Act1Story {Stage=StoryStage.FindDad};
                StartCoroutine(Flashback(true));
            }
        }

        internal static AudioClip LoadSoundtrack(string name) => Resources.Load<AudioClip>("Soundtrack/" + name);

        AudioSource Audio(bool loop, float volume)
        {
            var source = gameObject.AddComponent<AudioSource>();
            source.loop = loop; source.volume = volume;
            AudioPreferences.Register(source);
            source.playOnAwake = false;
            return source;
        }

        void OnDestroy()
        {
            if (memoryCoat63) Destroy(memoryCoat63);
            if (memoryCoatSheet63) Destroy(memoryCoatSheet63);
            prologue?.Release();
            foreach (var pose in momSteps) if (pose) Destroy(pose);
            foreach (var pose in doorActions) if (pose) Destroy(pose);
            foreach (var pose in reactionFaces) if (pose) Destroy(pose);
            foreach (var pose in reactionBodies) if (pose) Destroy(pose);
        }

        static bool Press(KeyCode key) => Input.GetKeyDown(key);
        static float Axis(KeyCode plus, KeyCode altPlus, KeyCode minus, KeyCode altMinus) =>
            (Input.GetKey(plus) || Input.GetKey(altPlus) ? 1 : 0) -
            (Input.GetKey(minus) || Input.GetKey(altMinus) ? 1 : 0);

        void Update()
        {
            music.Tick(Time.unscaledDeltaTime);
            rememberedSong.Tick(Time.unscaledDeltaTime);
            music.SetFocus(familyVoice.isPlaying || HUD.HasIllustration,familyVoice.isPlaying ? .70f : .82f);
            music.SetFilter(22000);
            float tickLevel = dawnClock ? .033f :
                InPrologue && !atTitle && !HUD.IsModal && story.NightRoom == PrologueRoom.Hall ?
                    prologue.HallClockLevel : 0f;
            SceneSounds.TickClock(ref nightClock, gameObject, tickLevel);
            if (atTitle) HUD.TickTitleCover();
            if (HUD.TickDialogueTools(StoreSlot, LoadSlot)) return;
            if (HUD.IsModal)
            {
                if (HUD.BagIsOpen) { HUD.HandleBagInput(); return; }
                HUD.HandleMenuInput();
                if (Press(KeyCode.Escape) && !busy && (!atTitle || menuSave))
                {
                    if(HUD.SoundSettingsOpen)HUD.CloseSoundSettings();else CloseMenu();
                }
                return;
            }
            if (atTitle) return;
            if (busy)
            {
                if (HUD.TakeContinue()) read = true;
                return;
            }
            MaybeAutosave();
            if (Press(KeyCode.Escape)) { Pause(); return; }
            if (HUD.TakeBag()) { Inventory(false); return; }
            Vector2 direction = new(Axis(KeyCode.D, KeyCode.RightArrow, KeyCode.A, KeyCode.LeftArrow),
                Axis(KeyCode.W, KeyCode.UpArrow, KeyCode.S, KeyCode.DownArrow));
            Grace.SetInput(qa ? qaDirection : direction,
                qa ? qaSprint : Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift), Press(KeyCode.C) || HUD.TakeCrouchClick());
            if (InPrologue) { UpdatePrologue(); return; }
            if (room.Id == RoomId.Cemetery)
            {
                var feet = Grace.Body.position;
                bool atGate = Mathf.Abs(feet.x - room.Size.x / 2) < .78f && feet.y < .92f;
                if (!atGate) gateCallLatched = false;
                else if (!gateCallLatched)
                {
                    gateCallLatched = true;
                    Trigger(TargetId.Gate);
                    return;
                }
            }
            nearby = Closest(Grace.Body.position, Grace.View.Forward);
            bool needsCrouch = nearby && NeedsCrouch(nearby.Id);
            string action = !nearby ? "" : needsCrouch ?
                (nearby.Id == TargetId.Puddle ? "Crouch to look into the puddle" : "Crouch to inspect") :
                nearby.Id == TargetId.Dad && story.Stage == StoryStage.OpenParcel ? "Take Grandma’s box" :
                nearby.Id == TargetId.Dad && story.Stage == StoryStage.FindDad ? "Stand beside Dad" :
                nearby.Id == TargetId.Dad && story.Stage == StoryStage.Farewell ? "Stand quietly by Dad" : nearby.Label;
            HUD.Guide(Objective(), needsCrouch ? "C" : "E / Enter", action);
            if (nearby && HUD.TakeInteraction()) Trigger(nearby.Id);
        }

        void PlayFootfall()
        {
            if (busy || atTitle || HUD.IsModal) return;
            bool outdoors = !InPrologue && room && room.Id == RoomId.Cemetery;
            float strength = Grace.Crouched ? .19f : Grace.Running ? .56f : .44f;
            if (outdoors) SceneSounds.Step(footsteps, true, ref lastGravelStep, strength);
            else SceneSounds.Step(footsteps, false, ref lastWoodStep, strength);
        }

        void PlayDadFootfall(bool sprint) => SceneSounds.Step(footsteps, room && room.Id == RoomId.Cemetery,
            ref lastDadStep, sprint ? .72f : .50f);

        void LateUpdate()
        {
            if (!atTitle && InPrologue)
            {
                prologue.Draw(PrologueFlash);
                HUD.Locate(WorldCamera, !busy && !HUD.IsModal ? prologue.ObjectiveFeet(story) : (Vector2?)null, prologue.ObjectiveArt(story));
                return;
            }
            if (atTitle || room == null || (room.Id == RoomId.Flashback && busy) || qaWideView || cemeteryPan) return;
            // The Rigidbody interpolates the rendered position. Read that same position
            // for the camera, so it stops with Grace and does not ease past her.
            WorldCamera.transform.position = CameraPosition(Grace.transform.position);
            var objective = !busy && !HUD.IsModal ? ObjectiveTarget() : null;
            bool guidedByButterfly = UpdateButterflyGuide(objective);
            var highlight = objective && objective.FocusArt ? objective.FocusArt : null;
            HUD.Locate(WorldCamera, objective && !guidedByButterfly ? objective.Approach : (Vector2?)null,
                highlight ? highlight.bounds : (Bounds?)null);
        }

        bool UpdateButterflyGuide(Act1Target target)
        {
            if (!target || room.Id != RoomId.Hall || story.Stage != StoryStage.FindStudy)
            {
                butterflyGuiding = false;
                HUD.ShowButterfly(WorldCamera, null);
                return false;
            }

            // Lead along the open path from the front-room entrance to the back-room door.
            Vector2 destination = target.Approach;
            destination.x += .27f;
            destination.y = Mathf.Clamp(Grace.transform.position.y + 1.1f, room.Entry.y + 1, target.Approach.y + .27f);
            if (!butterflyGuiding)
            {
                butterflyGuiding = true;
                butterflyArrivedAt = Time.time;
                butterflyPosition = destination - new Vector2(.57f, .34f);
            }
            butterflyPosition = Vector2.MoveTowards(butterflyPosition, destination, Time.deltaTime * 4.8f);
            float opacity = Mathf.Lerp(.12f, 1, Mathf.Clamp01((Time.time - butterflyArrivedAt) * 3));
            return HUD.ShowButterfly(WorldCamera, FlutterAt(butterflyPosition), opacity);
        }

        static Vector2 FlutterAt(Vector2 center) =>
            center + new Vector2(Mathf.Sin(Time.time * 2.6f) * .11f, Mathf.Sin(Time.time * 3.1f) * .09f);

        Vector3 CameraPosition(Vector2 feet)
        {
            Vector2 size = room.Size;
            float ext = Mathf.Min(size.x / 2, WorldCamera.orthographicSize * WorldCamera.aspect);
            return new Vector3(Mathf.Clamp(feet.x, ext, size.x - ext),
                Mathf.Clamp(feet.y + .28f, WorldCamera.orthographicSize, size.y - WorldCamera.orthographicSize), -10);
        }

        Act1Target Closest(Vector2 feet, Vector2 forward)
        {
            Act1Target best = null;
            float score = float.MaxValue;
            foreach (var target in room.Targets)
            {
                if (target.Id == TargetId.Gate || target.Id == TargetId.LeaveMemory && story.Stage != StoryStage.Complete) continue;
                if (target.Id == TargetId.Ribbon && story.Ribbon || target.Id == TargetId.Book && (story.Book || story.Shelved)) continue;
                if (!target.CanReach(feet, out float space)) continue;
                Vector2 toTarget = target.ReachPoint(feet) - feet;
                float facingBonus = .24f * Mathf.Max(0, Vector2.Dot(forward, toTarget.normalized));
                float priority = space - facingBonus;
                if (priority >= score) continue;
                score = priority;
                best = target;
            }
            return best;
        }

        string Objective() => InPrologue ? Act1Prologue.Objective(story.Prologue) : story.Stage switch
        {
            StoryStage.Farewell => "Find Grandma’s headstone",
            StoryStage.FindDad => "Go to Dad by the headstone",
            StoryStage.BeforeArgument => "The memory is unfolding.",
            StoryStage.FindMom => "Return to Mom by the path",
            StoryStage.OpenParcel => "Receive Grandma’s box from Dad",
            StoryStage.FindStudy => "Look through the back room for Grandma",
            StoryStage.ExploreMemory => room.Id == RoomId.Hall ? "Return to the back room" : "Look through the bay window",
            StoryStage.Complete => room.Id == RoomId.Hall ? "Return to the back room" : "Leave the memory",
            _ => ""
        };

        Act1Target TargetInRoom(TargetId id) => Array.Find(room.Targets, item => item.Id == id);

        Act1Target ObjectiveTarget() => story.Stage switch
        {
            StoryStage.Farewell => TargetInRoom(TargetId.Grave),
            StoryStage.FindDad => TargetInRoom(TargetId.Dad),
            StoryStage.BeforeArgument => TargetInRoom(TargetId.MemoryDoor63),
            StoryStage.FindMom => TargetInRoom(TargetId.Mom),
            StoryStage.OpenParcel => TargetInRoom(TargetId.Dad),
            StoryStage.FindStudy => TargetInRoom(TargetId.ToStudy),
            StoryStage.ExploreMemory => TargetInRoom(room.Id == RoomId.Hall ? TargetId.ToStudy : TargetId.Window),
            StoryStage.Complete => TargetInRoom(room.Id == RoomId.Hall ? TargetId.ToStudy : TargetId.LeaveMemory),
            _ => null
        };

        void FaceSpeaker(Act1Target contact)
        {
            if (!contact || !contact.Speaker || !Grace.gameObject.activeSelf) return;
            contact.Speaker.Look(Grace.Body.position - (Vector2)contact.Speaker.transform.position);
            Grace.LookAt(contact.Speaker.transform.position);
        }

        float PrologueFlash => ambience.PeakEnvelope(prologueRain, ThunderOnsets);

        IEnumerator OpeningWords()
        {
            HUD.ShowHUD(false);
            HUD.OpeningWords(0);
            yield return null;
            float elapsed = 0;
            while (elapsed < 4.3f)
            {
                float opacity = Mathf.SmoothStep(0, 1, elapsed / .8f) *
                    Mathf.SmoothStep(0, 1, (4.3f - elapsed) / .7f);
                HUD.OpeningWords(opacity);
                yield return null;
                elapsed += Mathf.Min(Time.unscaledDeltaTime, .1f);
                if (elapsed > .8f && elapsed < 3.6f &&
                    (StoryInput.ConfirmPressed || Input.GetMouseButtonDown(0))) elapsed = 3.6f;
            }
            HUD.EndOpeningWords();
            HUD.Fade(0);
        }

        IEnumerator TeamCredit()
        {
            float elapsed = 0;
            const float duration = 3.4f;
            while (elapsed < duration)
            {
                float opacity = Mathf.SmoothStep(0, 1, elapsed / .65f) *
                    Mathf.SmoothStep(0, 1, (duration - elapsed) / .65f);
                HUD.TeamCredit(opacity);
                yield return null;
                elapsed += Mathf.Min(Time.unscaledDeltaTime, .1f);
            }
            HUD.EndOpeningWords();
            HUD.Fade(0);
        }

        void Title()
        {
            atTitle = true; busy = false; menuSave = false; Grace.CanMove = false;
            prologue?.Hide();
            HUD.ShowButterfly(WorldCamera, null);
            foreach (var entry in Rooms) entry.gameObject.SetActive(false);
            Grace.gameObject.SetActive(false);
            dialogueReplay.Reset();
            HUD.HideDialogue(); HUD.ShowHUD(false); HUD.Picture(null);
            HUD.TitleKeepsakes(Mechanism);
            music.Volume = .32f;
            music.Play(TitleMusic, fade: 1.2f, repeatFade: 2f);
            rememberedSong.Play(null,fade:1.5f);
            AmbientBridge57.Set(null,0,22000,.08f);
            HUD.Menu("Remember Me", "A story about love, memory and goodbye.",
#if UNITY_WEBGL && !UNITY_EDITOR
                new[] {"New Game", "Load Game", "Settings", StoryText.Language}, choice =>
#else
                new[] {"New Game", "Load Game", "Settings", StoryText.Language, "Quit"}, choice =>
#endif
                {
                    if (choice == 0) { dialogueReplay.Reset("begin"); StartCoroutine(Begin()); }
                    if (choice == 1) SaveMenu(false);
                    if (choice == 2) HUD.SoundSettings(Title);
                    if (choice == 3) { StoryText.Toggle(); HUD.RefreshTitleLanguage(); }
                    if (choice == 4) Application.Quit();
                }, coverMenu: true);
            Debug.Log("REMEMBER_TITLE_READY");
        }

        IEnumerator Begin()
        {
            atTitle = false; busy = true; HUD.HideMenu();
            HUD.HideTitleKeepsakes();
            HUD.ShowHUD(false);
            if (!dialogueReplay.Replaying) DialogueJournal.Restore(null);
            Story41Log.Begin();
            story = new Act1Story { Prologue = PrologueStep.LeaveBedroom, NightRoom = PrologueRoom.Bedroom };
            lastAutosave = null;
            lastPrologueAutosave = default;
            Grace.CanMove = false;
            HUD.Fade(1);
            EnterPrologue();
            prologue.ShowSleeping();
            yield return Fade(1, 0);
            float wakeDeadline = Time.realtimeSinceStartup + 4;
            while (PrologueFlash < .25f && Time.realtimeSinceStartup < wakeDeadline) yield return null;
            if (qa)
            {
                if (PrologueFlash < .25f || music.Current != LoadSoundtrack("The Teacher - Philip Glass&Paul Leonard-Morgan_[cut_115sec]") ||
                    AmbientBridge57.RainCutoff>1800)
                    throw new InvalidOperationException("The first thunder onset did not illuminate the prologue: flash="+
                        PrologueFlash+", music="+music.Current?.name+", rain="+ambience.Current?.name+", cutoff="+AmbientBridge57.RainCutoff);
                yield return Capture("00a-prologue-lightning");
                Debug.Log("REMEMBER_PROLOGUE_AUDIO_PASS");
            }
            yield return prologue.GetOutOfBed(footsteps, qa ? frame => Capture("00a-prologue-getting-up-"+frame) : null);
            yield return Say("Grace", "...Grandma?", expression: Expression.Surprise);
            yield return Delay(1.2f);
            yield return Say("Grace", "I usually hear Grandma from the hall when it thunders. Maybe she’s still awake.", expression: Expression.Concern);
            Enable();
        }

        void EnterPrologue(Vector2? savedFeet = null)
        {
            foreach (var entry in Rooms) entry.gameObject.SetActive(false);
            room = null;
            HUD.Picture(null);
            HUD.ShowButterfly(WorldCamera, null);
            EnsurePrologue();
            prologue.Enter(story, savedFeet);
            music.Volume = AudioTiming57.NightScoreVolume;
            music.Play(LoadSoundtrack(AudioTiming57.NightScore),
                fade:2.2f, repeatFade:AudioTiming57.TeacherLoopFade);
            AmbientBridge57.Set(prologueRain, AudioTiming57.NightRainVolume, 1400, .12f,
                loopFade:AudioTiming57.NightStormLoopFade);
        }

        void EnsurePrologue()
        {
            if (prologue != null) return;
            var cemetery = Array.Find(Rooms, entry => entry.Id == RoomId.Cemetery);
            var mother = Array.Find(cemetery.Targets, target => target.Id == TargetId.Mom).Speaker;
            prologue = new Act1Prologue(transform, Grace, WorldCamera, effects, mother, cemetery.Dad);
        }

        void UpdatePrologue()
        {
            var nearbySpot = prologue.Nearby(story);
            HUD.Guide(Objective(), "E / Enter", nearbySpot?.Action ?? "");
            Act1Prologue.Spot selected = null;
            if (nearbySpot?.Kind == Act1Prologue.Interaction.RememberGrandma || nearbySpot != null && HUD.TakeInteraction()) selected = nearbySpot;
            else if (Input.GetMouseButtonUp(0) && (!EventSystem.current || !EventSystem.current.IsPointerOverGameObject()))
            {
                var clicked = prologue.Nearby(story, Input.mousePosition);
                if (StoryInput.Consume(clicked != null)) selected = clicked;
            }
            if (selected == null) return;
            MarkDialogueStart("night:" + selected.Action);
            Lock();
            StartCoroutine(UsePrologueSpot(selected));
        }

        IEnumerator UsePrologueSpot(Act1Prologue.Spot spot)
        {
            prologue.Face(spot);
            switch (spot.Kind)
            {
                case Act1Prologue.Interaction.RememberGrandma:
                    yield return CountAtGrandmasDoor();
                    break;
                case Act1Prologue.Interaction.Peek:
                    yield return prologue.OpenGrandmaDoor(fullyOpen: false);
                    yield return Delay(.55f);
                    yield return Say("Dad", "Should I take Grandma’s wooden box to the funeral tomorrow?", expression: Expression.Quiet);
                    yield return Say("Dad", "Near the end, Mum would ask if Grace had been by, even while Grace was sitting beside her.", expression: Expression.Quiet);
                    yield return Say("Mom", "The doctor said Alzheimer’s was making it harder for her to recognize people and remember what had just happened.", expression: Expression.Quiet);
                    yield return Say("Dad", "And yet she held on to this box. Even before she opened it, she’d hum the tune inside.", expression: Expression.Quiet);
                    yield return Say("Mom", "She put the music box in there for Grace. Keep it dry tomorrow. Give it to her yourself when you’re ready.", expression: Expression.Quiet);
                    story.NightHeardParents = true;
                    break;
                case Act1Prologue.Interaction.EnterGrandma:
                    yield return prologue.OpenGrandmaDoor(fullyOpen: true);
                    yield return Fade(0, 1);
                    prologue.EnterGrandmaRoom(story);
                    yield return Fade(1, 0);
                    yield return Say("Dad", "Gracie? Did the thunder wake you up?", expression: Expression.Warm);
                    yield return Say("Grace", "I sang our song outside your door. For a second I thought Grandma would sing back.", expression: Expression.Quiet);
                    yield return Say("Mom", "Come on, sweetheart. Let’s tuck you back in.", expression: Expression.Warm);
                    yield return Delay(.6f);
                    yield return Fade(0, 1);
                    yield return BedsideToMorning();
                    break;
                case Act1Prologue.Interaction.Drink:
                    yield return prologue.DrinkWater(qa ? () => Capture("00a-prologue-drinking") : null);
                    break;
                case Act1Prologue.Interaction.Rest:
                    yield return Fade(0, 1);
                    yield return BedsideToMorning();
                    break;
                case Act1Prologue.Interaction.Funeral:
                    SceneSounds.Door(effects, true, .30f);
                    ambience.Volume = .30f;
                    yield return Fade(0, 1);
                    prologue.Hide();
                    story.Prologue = PrologueStep.None;
                    story.NightRoom = PrologueRoom.None;
                    yield return Delay(.62f);
                    yield return BeginFuneral();
                    yield break;
                case Act1Prologue.Interaction.Door:
                    SceneSounds.Door(effects, true, .23f);
                    yield return Fade(0, 1);
                    bool firstNightDoor = story.Prologue == PrologueStep.LeaveBedroom;
                    prologue.Travel(story, spot);
                    yield return Fade(1, 0);
                    SceneSounds.Door(effects, false, .35f);
                    if (firstNightDoor)
                        yield return Say("Grace", "Through the right-hand door, then straight to Grandma’s bedroom.", expression: Expression.Quiet);
                    break;
                case Act1Prologue.Interaction.Inspect:
                    yield return Say("Grace", spot.Line, expression: Expression.Reflective, thought:true);
                    break;
            }
            Enable();
        }

        IEnumerator CountAtGrandmasDoor()
        {
            ambience.Volume = .07f;
            prologue.FlashAtDoor();
            yield return Delay(.20f);
            var thunder = LoadSoundtrack("DoorThunder");
            if (thunder) effects.PlayOneShot(thunder, .62f);
            yield return Delay(.32f);
            if(qa && (music.Current != LoadSoundtrack(AudioTiming57.NightScore) || music.AudibleLevel < .1f))
                throw new InvalidOperationException("The night music box muted or replaced the background score.");
            if(qa)Debug.Log("V58_NIGHT_MUSICBOX_BGM_PASS");
            var memory = Resources.Load<Sprite>("Story/Night/CountingHands");
            HUD.Picture(memory);
            yield return SingAtNight("LullabyMemory");
            HUD.Picture(null);
            yield return Say("Grace", "I thought I heard her for a second.", expression:Expression.Quiet, thought:true);
            story.Prologue = PrologueStep.OpenGrandma;
            story.NightHeardParents = false;
            music.Volume = .35f;
            ambience.Volume = .11f;
        }

        IEnumerator SingAtNight(string cue)
        {
            var clip = LoadSoundtrack(cue);
            if (!clip || dialogueReplay.Replaying) yield break;
            familyVoice.PlayOneShot(clip, .36f);
            if (qa) Debug.Log("V72_LULLABY_PLAY: " + cue + " / " + clip.length.ToString("F2"));
            yield return new WaitForSecondsRealtime(qa ? .25f : clip.length);
            familyVoice.Stop();
        }

        IEnumerator BedsideToMorning()
        {
            prologue.PlaceAtBed(story);
            yield return Fade(1, 0);
            yield return prologue.GetIntoBed(footsteps, qa ? frame => Capture("00a-v61-getting-into-bed-"+frame) : null);
            yield return Say("Grace", "Will you wait until I’m asleep?", expression: Expression.Quiet);
            yield return Say("Mom", "Of course. We’re both here.", expression: Expression.Warm);
            yield return Delay(.75f);
            yield return prologue.SettleToSleep();
            yield return prologue.ApproachBedside(footsteps, qa ? name => Capture(name) : null);
            if (qa) yield return Capture("v67-dad-approach");
            yield return Fade(0, 1);
            HUD.Picture(Resources.Load<Sprite>("KitchenChapter/Art/BedsideDetail67"));
            yield return Fade(1, 0);
            if (qa) yield return Capture("v67-bedside-detail");
            yield return Say("Grace", "One...", expression:Expression.Quiet);
            yield return Say("Dad", "Two. I’ve got your hand, Gracie.", "00a-v61-dad-two-closeup", expression:Expression.Warm);
            Story41Log.Data.prologue_count_two_dad_done=true;
            yield return Delay(.9f);
            yield return Fade(0, 1);
            HUD.Picture(null);
            prologue.FinishSleeping();
            prologue.MoveToMorning(story);
            dawnClock = true;
            yield return HUD.PlayFamilyFilm("TwoCups", qa, qa ? name => Capture(name) : null);
            dawnClock = false;
            yield return Fade(1, 0);
            yield return Say("Dad", "All buttoned up, sweetheart. Can you open the front door for Dad?", expression: Expression.Quiet);
            if (qa) yield return Capture("v66-foyer-family");
        }

        IEnumerator BeginFuneral()
        {
            Story41Log.Phase("cemetery");
            Enter(RoomId.Cemetery);
            float explorationSize = WorldCamera.orthographicSize;
            cemeteryPan = true;
            var mother = TargetInRoom(TargetId.Mom);
            Vector2 gravePath = mother.Approach + new Vector2(-.32f, -.25f);
            if (!Grace.CanSweep(mother.Approach, gravePath)) gravePath = mother.Approach;
            Grace.Place(gravePath);
            Grace.LookAt(mother.Speaker.transform.position);
            mother.Speaker.Look(gravePath - (Vector2)mother.Speaker.transform.position);
            WorldCamera.orthographicSize = 1.85f;
            WorldCamera.transform.position = CameraPosition(gravePath);
            HUD.ChapterCard(true, funeral: true);
            yield return Fade(1, 0);
            if (qa) yield return Capture("00b-chapter", 200);
            yield return Delay(1.25f);
            const float duration = .86f;
            bool capturedDissolve = false;
            for (float elapsed = 0; elapsed < duration; elapsed += Time.deltaTime)
            {
                HUD.PresentationOpacity = Mathf.SmoothStep(1, 0, elapsed / duration);
                if (qa && !capturedDissolve && HUD.PresentationOpacity < .65f && HUD.PresentationOpacity > .12f)
                {
                    capturedDissolve = true;
                    yield return Capture("00c-chapter-dissolve");
                }
                yield return null;
            }
            if (qa && !capturedDissolve) throw new InvalidOperationException("Chapter presentation did not dissolve during gameplay.");
            HUD.PresentationOpacity = 0;
            HUD.ChapterCard(false);
            HUD.Picture(null);
            HUD.PresentationOpacity = 1;
            yield return Say("Grace", "The rain kept tapping on the umbrella. I heard someone say, ‘Thank you for coming.’", expression: Expression.Quiet);
            yield return Say("Mom", "See the white flowers on the right? That’s her stone. I’ll be here if you want company.", expression: Expression.Warm);
            yield return Say("Grace", "Okay. I want to go by myself.", expression: Expression.Quiet);
            for (float t = 0; t < .42f; t += Time.deltaTime)
            {
                WorldCamera.orthographicSize = Mathf.SmoothStep(1.85f, explorationSize, t / .42f);
                WorldCamera.transform.position = CameraPosition(gravePath);
                yield return null;
            }
            WorldCamera.orthographicSize = explorationSize;
            WorldCamera.transform.position = CameraPosition(gravePath);
            cemeteryPan = false;
            Enable();
        }

        void Enter(RoomId id, bool returnDoor = false, Vector2? savedFeet = null)
        {
            if (flashEscort && flashEscort.IsShowing)
            {
                flashEscort.Hide();
                Grace.View.Renderer.enabled = true;
                flashMom.Renderer.enabled = true;
            }
            HUD.ShowButterfly(WorldCamera, null);
            butterflyGuiding = false;
            room = Array.Find(Rooms, entry => entry.Id == id);
            // Set an absolute room scale; returning from the night or a memory must
            // never accumulate another resize or change the cemetery's reference size.
            float height = id == RoomId.Cemetery ? .88f : RoomLayout59.GraceHeight / 96f;
            Grace.transform.localScale = Vector3.one * (height / Grace.View.Idle[0].bounds.size.y);
            foreach (var entry in Rooms) entry.gameObject.SetActive(entry == room);
            story.Room = id;
            gateCallLatched = false;
            Grace.gameObject.SetActive(true);
            Grace.Feet.radius=(id==RoomId.Cemetery?.115f:RoomLayout59.FootRadius/96f)/Grace.transform.localScale.x;
            Grace.Place(savedFeet ?? (returnDoor ? room.ReturnEntry : room.Entry));
            if (id == RoomId.Flashback)
            {
                Grace.LookAt(new Vector2(6,6.5f));
                PrepareFlashbackMother();
                if (story.Stage == StoryStage.BeforeArgument) PrepareOpenMemory63();
                Physics2D.SyncTransforms();
            }
            // Older saves may contain feet inside furniture that subsequently gained
            // a full footprint. Recover onto the floor before enabling movement.
            if (savedFeet.HasValue)
            {
                float radius = Grace.Feet.radius * Grace.Feet.transform.lossyScale.x;
                int solid = (1 << 8) | (1 << 9);
                for (int step = 0; step < 64 && Physics2D.OverlapCircle(Grace.Body.position, radius, solid); step++)
                    Grace.Place(Grace.Body.position + Vector2.down * .12f);
                if (Physics2D.OverlapCircle(Grace.Body.position, radius, solid)) Grace.Place(room.Entry);
            }
            if (id == RoomId.Cemetery)
            {
                room.Dad.SetCrying(story.Stage == StoryStage.FindDad);
                room.Dad.Look(TargetInRoom(TargetId.Grave).FocusArt.transform.position - room.Dad.transform.position);
            }
            WorldCamera.orthographicSize = id == RoomId.Cemetery ? 2.9f : RoomLayout59.ViewHalfHeight / 96f;
            WorldCamera.transform.position = id == RoomId.Flashback ? new Vector3(6, 4.5f, -10) : CameraPosition(Grace.Body.position);
            foreach (var target in room.Targets)
            {
                if (!target.ConditionalArt) continue;
                target.ConditionalArt.enabled = target.Id switch
                {
                    TargetId.Ribbon => !story.Ribbon,
                    TargetId.Book => !story.Book && !story.Shelved, TargetId.Shelf => story.Shelved, _ => true
                };
            }
            bool inMemory = id == RoomId.Hall || id == RoomId.Study;
            bool cemetery = id == RoomId.Cemetery;
            bool album = id == RoomId.Flashback;
            music.Volume = cemetery || album ? .36f : .42f;
            music.Play(cemetery ? funeralMusic : album ? argumentMusic :
                inMemory && story.Stage == StoryStage.Complete ? null : room.Music,
                fade: 1.65f, repeatFade: cemetery || album ? AudioTiming57.CemeteryLoopFade : 0);
            AmbientBridge57.Set(cemetery?cemeteryRain:LoadSoundtrack("HouseRain"),
                cemetery?.17f:album?.12f:.07f,cemetery?22000:1400,cemetery?0:.12f,
                loopFade:AudioTiming57.CemeteryLoopFade);
            Physics2D.SyncTransforms();
        }

        void Enable()
        {
            busy = false;
            activeLine = null;
            dialogueReplay.Reset();
            HUD.HideDialogue(); HUD.Picture(null); HUD.ShowHUD(true);
            Grace.CanMove = true;
        }

        void Lock()
        {
            busy = true; Grace.CanMove = false;
            HUD.ShowHUD(false);
        }

        void Trigger(TargetId id)
        {
            if (busy || atTitle || NeedsCrouch(id) || id == TargetId.LeaveMemory && story.Stage != StoryStage.Complete) return;
            MarkDialogueStart("target:" + id);
            Lock();
            FaceSpeaker(TargetInRoom(id));
            StartCoroutine(Interact(id));
        }

        bool NeedsCrouch(TargetId id) => (id == TargetId.Ribbon || id == TargetId.Puddle) && !Grace.Crouched;

        internal static Sprite[] LoadDadExpressions() => LoadExpressions("Dad", new[] { 0, 1, 4, 3, 7, 6, 5, 2 });

        internal static Sprite[] LoadGraceExpressions() => LoadExpressions("Grace", new[] { 0, 1, 2, 3, 7, 5, 6, 7 });

        internal static Sprite[] LoadGrandmaExpressions() => LoadExpressions("Grandma", new[] { 0, 1, 4, 2, 3, 5, 6, 7 });

        internal static Sprite[] LoadMomExpressions() => LoadExpressions("MomBob", new[] { 0, 1, 5, 2, 3, 6, 7, 7 });

        static Sprite[] LoadExpressions(string person, int[] cells)
        {
            var sheet = Resources.Load<Texture2D>("ExpressionSheets/" + person);
            if (!sheet || sheet.width % 4 != 0 || sheet.height % 2 != 0) return null;
            int width = sheet.width / 4, height = sheet.height / 2;
            return Array.ConvertAll(cells, cell => Sprite.Create(sheet,
                new Rect(cell % 4 * width, (1 - cell / 4) * height, width, height),
                new Vector2(.5f, .5f), 100, 0, SpriteMeshType.FullRect));
        }

        static Sprite Face(Sprite[] expressions, Expression expression, Sprite fallback) =>
            expressions != null ? expressions[(int)expression] : fallback;

        IEnumerator Say(string speaker, string line, string qaPicture = null, Expression expression = Expression.Neutral, Sprite portraitOverride = null, bool thought = false)
        {
            if (dialogueReplay.SkipLine(out bool restored)) yield break;
            read = false;
            activeLine = new SpokenLine { speaker=speaker, text=line, thought=thought };
            if (expression == Expression.Neutral && room && room.Id == RoomId.Cemetery)
                expression = speaker == "Dad" && room.Dad.Crying ? Expression.Grief : Expression.Concern;
            Sprite face = speaker switch
            {
                "Grace" => Face(graceExpressions, expression, GracePortrait),
                "Mom" or "Mom  ·  From the path" or "Mom  ·  By the path" => Face(momExpressions, expression, MomPortrait),
                "Dad" when room && room.Id == RoomId.Cemetery && room.Dad.Crying => Face(dadExpressions,
                    expression == Expression.Neutral ? Expression.Grief : expression, DadSadPortrait),
                "Dad" => Face(dadExpressions, expression, DadPortrait),
                "Grandma" => Face(grandmaExpressions, expression, GrandmaPortrait),
                "Grandpa" => GrandpaPortrait,
                "Uncle James" => UnclePortrait,
                "Aunt" => AuntPortrait,
                _ => null
            };
            if (portraitOverride) face=portraitOverride;
            HUD.Dialogue(speaker, line, face, thought, record:!restored);
            if (qa && (face == null || !HUD.HasPortrait))
                throw new InvalidOperationException("Dialogue portrait missing for " + speaker);
            if (qa && qaPicture != null) yield return Capture(qaPicture);
            if (qa) yield return new WaitForSeconds(.10f);
            else yield return new WaitUntil(() => read);
            activeLine = null;
            HUD.HideDialogue();
        }

        WaitForSeconds Delay(float time) => new WaitForSeconds(qa ? Mathf.Min(.2f, time) : time);

        IEnumerator VerifyScoreHandoff65()
        {
            var intro = AudioClip.Create("QA score part one", 54000, 1, 24000, false);
            var second = AudioClip.Create("QA score part two", 54000, 1, 24000, false);
            music.Play(intro, fade: .04f, repeatFade: .3f);
            yield return new WaitForSecondsRealtime(.45f);
            float queuedAt = music.PositionSeconds;
            music.QueueAfterCurrent(second);
            float latest = 0;
            float deadline = Time.realtimeSinceStartup + 6;
            while (music.Current == intro && Time.realtimeSinceStartup < deadline)
            {
                latest = Mathf.Max(latest, music.PositionSeconds);
                yield return null;
            }
            if (queuedAt < .2f || music.Current != second || latest < intro.length - .09f)
                throw new InvalidOperationException("Queued score cut the current part short at " + latest);
            music.Play(intro, fade: .1f, force: true);
            if (music.Current != intro)
                throw new InvalidOperationException("Part 1 did not resume on return to the cemetery.");
            Debug.Log("V65_SCORE_COMPLETE_PASS: queued at " + queuedAt + ", Part 1 ran to " + latest + " / " + intro.length);
            Application.Quit();
        }

        IEnumerator Interact(TargetId target)
        {
            string visited = target switch {TargetId.Mom=>"Mom",TargetId.Uncle=>"Uncle",TargetId.Aunt=>"Aunt",TargetId.Grandfather=>"Grandpa",_=>null};
            if(visited!=null && room && room.Id==RoomId.Cemetery)
            {
                var names=new List<string>(Story41Log.Data.key_behaviors.act1_optional_npcs_talked ?? Array.Empty<string>());
                if(!names.Contains(visited))names.Add(visited);
                Story41Log.Data.key_behaviors.act1_optional_npcs_talked=names.ToArray();
            }
            if (target >= TargetId.WiltedGrave && target <= TargetId.PebbleGrave)
            {
                string[] descriptions = {"The petals are all curled up. Someone tied the stems together.", "I can only read half the name. The rest is under the moss.",
                    "It smells like the leaves Grandma rubbed between her fingers.", "Three stones in a row. One’s just a little crooked."};
                int index = target - TargetId.WiltedGrave;
                yield return Say("Grace", descriptions[index], thought:true);
                if (story.VisitOldGrave(index) && story.Stage == StoryStage.Farewell)
                    yield return MomHeadstoneReminder();
                Enable(); yield break;
            }
            switch (target)
            {
                case TargetId.MemoryGrandma63:
                    yield return Say("Grace", "Is that Dad?", expression: Expression.Warm);
                    yield return Say("Grandma", "His boot got stuck. Came right off his foot. He tried to hop home.", expression: Expression.Warm);
                    break;
                case TargetId.MemoryPhoto63:
                    yield return PhotoCloseup(MemoryPhotos.Names[0], "Grace", "The mud's on her skirt, too. She's laughing harder than he is.");
                    break;
                case TargetId.MemoryCoat63:
                    yield return Say("Grace", "There's a button missing. Grandpa paid for a cup of tea with one just like it.");
                    break;
                case TargetId.MemoryMom63:
                    yield return Say("Mom", "I'm putting the washing down. I'll stay with you. We can see the steps from here.", expression: Expression.Quiet);
                    break;
                case TargetId.MemoryDoor63:
                    yield return MemoryArgument63();
                    yield break;
                case TargetId.Grave:
                    HUD.Picture(Gravestone);
                    if (story.Stage == StoryStage.Farewell)
                    {
                        yield return Say("Grace", "Eleanor Vance. I know how to read it—Mom taught me.");
                        yield return Say("Grace", "Grandma, it thundered last night. I sang our song by your door.", expression: Expression.Quiet);
                        yield return Delay(.85f);
                        yield return Say("Grace", "Nobody answered this time.", expression: Expression.Quiet);
                        yield return Delay(.85f);
                        HUD.Picture(null);
                        Story41Log.Data.act1_inspected_grave=true;
                        story.Stage = StoryStage.FindDad;
                        room.Dad.SetCrying(true);
                        yield return Say("Grace", "Dad’s still standing here. His sleeve is wet where he wiped his face. I’ll stand with him.", expression: Expression.Quiet);
                        if (qa) yield return Capture("01f-dad-after-headstone");
                    }
                    else yield return Say("Grace", "She is home now.");
                    break;
                case TargetId.WhiteFlowers:
                    Story41Log.Data.act1_inspected_flowers=true;
                    yield return Say("Grace", "So many white lilies. Grandma hated strong flowers—they always made her sneeze.", "01d-flowers-dialogue");
                    yield return Say("Grace", "She said they made her sneeze. I can’t remember when she stopped saying that.", expression: Expression.Concern);
                    break;
                case TargetId.Gate:
                    gateCalls++;
                    if (story.Stage == StoryStage.Farewell)
                        yield return Say("Mom  ·  By the path", "Gracie, go see Grandma’s headstone. Look for the white flowers on the right.");
                    else if (story.Stage == StoryStage.FindDad || story.Stage == StoryStage.OpenParcel)
                        yield return Say("Mom  ·  By the path", "Dad’s still beside her stone, love. I’ll wait for you here.");
                    else
                        yield return Say("Mom  ·  By the path", "Gracie! Back this way, love. I’m by the path.");
                    break;
                case TargetId.Window:
                    HUD.Picture(WindowView);
                    if (qa) yield return Capture("04-window");
                    yield return Say("Grace", "The swing’s still wet. Those are the same flowers she planted by the path.");
                    if (room.Id == RoomId.Study && story.Stage == StoryStage.ExploreMemory)
                    {
                        story.Stage = StoryStage.Complete;
                        HUD.Picture(null);
                        music.Play(null);
                        yield return Say("Grace", "I thought I might hear her in here.", expression: Expression.Quiet);
                        yield return Delay(.55f);
                        yield return Say("Grace", "But there's only the rain now. Mom's waiting for me.", expression: Expression.Quiet);
                    }
                    break;
                case TargetId.Dad:
                    if(story.Stage==StoryStage.OpenParcel){
                        yield return ReceiveGrandmasBox();
                        yield break;
                    }
                    if (story.Stage == StoryStage.Farewell)
                    {
                        yield return Say("Grace", "Dad?", expression: Expression.Concern);
                        yield return Delay(.85f);
                        yield return Say("Grace", "He’s looking at the white flowers. I’ll read Grandma’s stone first.", expression: Expression.Quiet);
                    }
                    else if (story.Stage != StoryStage.FindDad)
                        yield return Say("Dad", "I’m all right to stay here a minute.");
                    else { yield return Flashback(); yield break; }
                    break;
                case TargetId.Mom:
                    if (story.Stage == StoryStage.Farewell)
                    {
                        yield return Say("Grace", "Mom, Dad looks even more tired than last night.", expression: Expression.Concern);
                        yield return Say("Mom", "I think he’d like some company. Go say hello to Grandma at her stone first, love.", "01e-facing", Expression.Quiet);
                    }
                    else if (story.Stage != StoryStage.FindMom)
                        yield return Say("Mom", "Want me to come with you? It’s okay if you need another minute.");
                    else
                    {
                        yield return Say("Mom","Your dad’s by the headstone. He’s been keeping something dry for you.");
                        story.Stage = StoryStage.OpenParcel;
                    }
                    break;
                case TargetId.Parcel:
                    yield return Say("Grace","There's a dry patch under the bench. Mom must have left her bag here earlier.");
                    break;
                case TargetId.ToStudy:
                    yield return ChangeRoom(RoomId.Study);
                    if (story.Stage == StoryStage.FindStudy) story.Stage = StoryStage.ExploreMemory;
                    break;
                case TargetId.ToHall:
                    yield return ChangeRoom(RoomId.Hall, true);
                    break;
                case TargetId.LeaveMemory:
                    yield return ChangeRoom(RoomId.Cemetery,true);
                    yield return Say("Mom","Ready, Gracie? Get that box inside your coat.",expression:Expression.Quiet);
                    yield return IntoBedroom();
                    yield break;
                case TargetId.Ribbon:
                    story.Ribbon = true;
                    Story41Log.Data.act1_saw_mud_ribbon=true;
                    if (nearby && nearby.Id == target && nearby.ConditionalArt) nearby.ConditionalArt.enabled = false;
                    yield return Say("Grace", "A scrap of blue ribbon in the mud... the exact same blue as Grandma’s sugar jar.");
                    break;
                case TargetId.Puddle:
                    HUD.Picture(PuddleReflection);
                    yield return Say("Grace", "I can see the flowers in the water. Then a drop lands and they’re gone.", "01g-puddle-reflection");
                    break;
                case TargetId.Photo:
                    story.Photo = true;
                    yield return Say("Grace", "Dad's boot is still in the mud. The boy in the picture is smaller than I am.");
                    break;
                case TargetId.Uncle:
                    yield return Say("Uncle James", "Your dad used to ring me after midnight. My turn to sit up with her. He'd still be there at breakfast, with his coat on.");
                    break;
                case TargetId.Aunt:
                    yield return Say("Aunt", "Lilies made her sneeze. Once I offered to take them away. She said, ‘Wait till the person who brought them has gone.’");
                    break;
                case TargetId.Grandfather:
                    yield return Say("Grandpa", "Your café used to take buttons. Once I came home with three biscuits and my coat wouldn't do up. Your grandma said my credit was good.");
                    yield return Say("Grace", "You paid with the buttons off your coat?", expression:Expression.Surprise);
                    yield return Say("Grandpa", "I was about to pull off the last one. Your grandma said, ‘Put that one on my bill. He needs his coat.’");
                    yield return Say("Grandpa", "She’d saved the biggest star for me. We split it while the tea was still hot.");
                    yield return Say("Grace", "I remember the tin we put the buttons in.", expression:Expression.Warm);
                    break;
                case TargetId.Book:
                    story.Book = true;
                    foreach (var item in room.Targets)
                        if (item.Id == TargetId.Book && item.ConditionalArt) item.ConditionalArt.enabled = false;
                    yield return Say("Grace", "There’s a flower in here. I think this goes on the shelf in the back room.");
                    break;
                case TargetId.Shelf:
                    if (story.Book)
                    {
                        story.Book = false; story.Shelved = true;
                        foreach (var item in room.Targets)
                            if (item.Id == TargetId.Shelf && item.ConditionalArt) item.ConditionalArt.enabled = true;
                        yield return Say("Grace", "Something fell out when I put the book back. ‘One more story, if there’s time.’");
                    }
                    else yield return Say("Grace", story.Shelved ? "The blue book fits right there." : "There’s a space between the books.");
                    break;
                default:
                    yield return Say("Grace", target switch
                    {
                        TargetId.Birdbath => "The stone birdbath is full to the brim. No birds today.",
                        TargetId.Plaque => "My sleeve’s wet where I touched the gate. Grandma brought me through here in the spring.",
                        TargetId.Register => "Pages full of grown-up names. A raindrop smudged the corner of one.",
                        TargetId.Note => "The rain took most of the words. I can still read ‘Still here.’",
                        TargetId.OldCross => "The stone looks very old, but those flowers are fresh.",
                        TargetId.Memorial => "I can’t make out the name. Someone still comes to leave flowers.",
                        TargetId.FamilyPlot => "They have the same last name, like me and Dad.",
                        TargetId.Blanket => "This is the blanket she’d put over my knees. It’s scratchy on this side.",
                        TargetId.Sewing => "It’s the same blue as the ribbon. She kept little bits of thread for when things tore.",
                        TargetId.Letters => "That one’s for Dad. She wrote, ‘The kettle’s on.’",
                        TargetId.Tea => room.Id == RoomId.Study ? "That little cup’s mine. She used to fill it with milk." : "Grandma’s cup. I wasn’t allowed to carry it when it was full.",
                        _ => "I remember this."
                    }, thought:true);
                    break;
            }
            Enable();
        }

        IEnumerator Fade(float from, float to)
        {
            float duration = qa ? .08f : .29f;
            for (float time = 0; time < duration; time += Time.deltaTime)
            {
                HUD.Fade(Mathf.Lerp(from, to, time / duration));
                yield return null;
            }
            HUD.Fade(to);
        }

        IEnumerator MomHeadstoneReminder()
        {
            var mom = TargetInRoom(TargetId.Mom).Speaker;
            Vector2 feet = Grace.Body.position;
            Vector3 from = CameraPosition(Grace.transform.position);
            Vector3 to = CameraPosition(mom.transform.position);
            mom.Look(feet - (Vector2)mom.transform.position);
            cemeteryPan = true;
            yield return PanCamera(from, to);
            yield return Say("Mom  ·  From the path", "Gracie, Grandma’s headstone is by the white flowers. Go and see her spot, love.",
                "01h-fourth-grave-pan");
            if (qa && (Vector3.Distance(from, to) < .5f || Vector3.Distance(WorldCamera.transform.position, to) > .01f ||
                       Vector2.Distance(Grace.Body.position, feet) > .01f))
                throw new InvalidOperationException("The fourth old grave must pan to Mom while Grace stays at the grave.");
            yield return PanCamera(to, from);
            cemeteryPan = false;
            if (qa)
            {
                if (Vector3.Distance(WorldCamera.transform.position, from) > .01f ||
                    Vector2.Distance(Grace.Body.position, feet) > .01f)
                    throw new InvalidOperationException("The camera did not return to Grace after Mom’s reminder.");
                qaMomPans++;
            }
        }

        IEnumerator PanCamera(Vector3 from, Vector3 to)
        {
            float duration = qa ? .14f : .72f;
            for (float elapsed = 0; elapsed < duration; elapsed += Time.deltaTime)
            {
                WorldCamera.transform.position = Vector3.Lerp(from, to, Mathf.SmoothStep(0, 1, elapsed / duration));
                yield return null;
            }
            WorldCamera.transform.position = to;
        }

        IEnumerator WindMusicBox()
        {
            float duration = qa ? .24f : 1.75f;
            float originalRain = ambience.Volume;
            bool firstClick = false, secondClick = false, playing = false;
            for (float elapsed = 0; elapsed < duration; elapsed += Time.deltaTime)
            {
                float progress = elapsed / duration;
                HUD.WindMusicBox(progress);
                ambience.Volume = originalRain * (1 - .72f * Mathf.SmoothStep(0, 1, progress));
                if (!firstClick && progress >= .30f)
                {
                    firstClick = true;
                    if (windingClick) effects.PlayOneShot(windingClick, .48f);
                }
                if (!secondClick && progress >= .54f)
                {
                    secondClick = true;
                    if (windingClick) effects.PlayOneShot(windingClick, .42f);
                }
                if (!playing && progress >= .76f)
                {
                    playing = true;
                    rememberedSong.Play(BoxMusic,fade:AudioTiming57.MusicBoxFadeIn,oneShot:true);
                }
                yield return null;
            }
            HUD.WindMusicBox(1);
            if (!playing) rememberedSong.Play(BoxMusic,fade:AudioTiming57.MusicBoxFadeIn,oneShot:true);
            yield return Delay(.45f);
            ambience.Play(null, fade: .45f);
            ambience.Volume = originalRain;
        }

        IEnumerator ChangeRoom(RoomId id, bool returnDoor = false, Sprite firstPicture = null, bool alreadyDark = false,
            Vector2? arrival = null)
        {
            if (!alreadyDark) yield return Fade(0, 1);
            HUD.Picture(null);
            Enter(id, returnDoor, savedFeet: arrival);
            if(id==RoomId.Cemetery && returnDoor && story.Stage==StoryStage.OpenParcel)
            {
                Grace.Place(TargetInRoom(TargetId.Dad).Approach);
                FaceSpeaker(TargetInRoom(TargetId.Dad));
            }
            HUD.Picture(firstPicture);
            yield return Fade(1, 0);
            if (qa && id == RoomId.Flashback && Array.IndexOf(Environment.GetCommandLineArgs(), "-cafe-walk") < 0)
            {
                Vector2 entry = Grace.Body.position;
                Grace.Place(new Vector2(437f / 96f, (864f - 310f) / 96f));
                if (Grace.Resolve(Vector2.up).y > .30f)
                    throw new InvalidOperationException("The first flashback fireplace admits Grace from the front.");
                Grace.Place(new Vector2(330f / 96f, (864f - 235f) / 96f));
                if (Grace.Resolve(Vector2.right).x > .19f)
                    throw new InvalidOperationException("The first flashback fireplace admits Grace from the side.");
                yield return Capture("02c-flashback-fireplace-side");
                Enter(RoomId.Flashback, savedFeet: new Vector2(437f / 96f, (864f - 235f) / 96f));
                if (Physics2D.OverlapCircle(Grace.Body.position, Grace.Feet.radius * Grace.Feet.transform.lossyScale.x, 1 << 8))
                    throw new InvalidOperationException("An older save left Grace embedded in the flashback hearth.");
                yield return Capture("02d-flashback-old-save-recovery");
                var grandma = (Vector2)room.Grandma.transform.position;
                var below = grandma + Vector2.down * .64f;
                var door = TargetInRoom(TargetId.MemoryDoor63);
                Vector2 side = new Vector2(6.43f, 5.80f);
                if (Grace.CanSweep(below, grandma + Vector2.up * .40f) ||
                    Grace.CanSweep(grandma + Vector2.right * .64f, grandma - Vector2.right * .40f) ||
                    !Grace.CanSweep(below + Vector2.right * .49f, side) ||
                    !door.CanReach(side, out _))
                    throw new InvalidOperationException("Grandma’s feet must block Grace while leaving the right approach to the door clear.");
                Enter(RoomId.Flashback, savedFeet: grandma);
                if (Physics2D.OverlapCircle(Grace.Body.position, Grace.Feet.bounds.extents.x, (1 << 8) | (1 << 9)))
                    throw new InvalidOperationException("An older save left Grace standing inside Grandma.");
                Debug.Log("V71_GRANDMA_COLLISION_PASS");
                Grace.Place(entry);
                yield return Capture("02-flashback");
                Debug.Log("REMEMBER_FLASHBACK_HEARTH_PASS: first flashback front and side collision verified.");
            }
        }

        IEnumerator WalkActor(ActorView actor, Vector2 end, bool frameDoor = false)
        {
            bool grandma = actor == room.Grandma;
            FatherGait father = null;
            if (grandma) actor.UseGrandmaWalk();
            else
            {
                father = FatherGait.Attach(actor.Renderer);
                father.Footfall -= PlayDadFootfall;
                father.Footfall += PlayDadFootfall;
                father.ResetPosition();
            }
            Vector2 start = actor.transform.position;
            Vector3 cameraStart = WorldCamera.transform.position;
            float viewSize = WorldCamera.orthographicSize;
            // Grandma takes shorter, tentative steps. Dad crosses the room in a hurry.
            float speed = grandma ? .80f : 1.60f;
            float stride = grandma ? .63f : .78f;
            int solid = (1 << 8) | (grandma ? 0 : 1 << 9);
            float walked = 0;
            float duration = Vector2.Distance(start, end) / speed + .18f;
            for (float t = 0; t < 1;)
            {
                Vector2 prior = actor.transform.position;
                t = Mathf.Min(1, t + Time.deltaTime / duration);
                float travelFraction = Mathf.SmoothStep(0, 1, t);
                Vector2 target = Vector2.Lerp(start, end, travelFraction);
                Vector2 displacement = target - prior;
                if (displacement.sqrMagnitude > .000001f &&
                    Physics2D.CircleCast(prior, .105f, displacement.normalized, displacement.magnitude, solid))
                {
                    if (qa) throw new InvalidOperationException(actor.name + " crossed furniture at " + target);
                    break;
                }
                actor.transform.position = target;
                Vector2 travel = (Vector2)actor.transform.position - prior;
                float next = walked + travel.magnitude;
                if (grandma && Mathf.FloorToInt(next / .33f) != Mathf.FloorToInt(walked / .33f))
                    SceneSounds.Step(footsteps, false, ref lastGrandmaStep, .39f);
                walked = next;
                actor.Pose(travel, false, false, travel.magnitude / (2 * stride), facingIntent: end - start);
                if (frameDoor)
                {
                    WorldCamera.orthographicSize = Mathf.Lerp(viewSize, 2.16f, travelFraction);
                    Vector2 focus = Vector2.Lerp(actor.transform.position, room.Door.transform.position, .48f);
                    WorldCamera.transform.position = Vector3.Lerp(cameraStart, CameraPosition(focus + Vector2.up * .25f), travelFraction);
                }
                yield return null;
            }
            if (father) father.ResetPosition();
            actor.transform.localRotation = Quaternion.identity;
            actor.Pose(Vector2.zero, false, false, 0);
        }

        ActorView flashMom;
        FlashbackEscort flashEscort;
        readonly Sprite[] momSteps=new Sprite[4];
        readonly Sprite[] reactionFaces=new Sprite[2], reactionBodies=new Sprite[2];
        readonly Sprite[,] doorActions = new Sprite[2, 4];
        float momDistance;
        Vector3 momScale;

        void LoadDoorReactions()
        {
            if(reactionFaces[0])return;
            var sheet=Resources.Load<Texture2D>("KitchenChapter/Art/DoorReaction");
            int tile=sheet.width/2;
            var original=room.Grandma.Idle[0];
            float ppu=tile*original.pixelsPerUnit/original.rect.height;
            for(int i=0;i<2;i++)
            {
                reactionFaces[i]=Sprite.Create(sheet,new Rect(i*tile,tile,tile,tile),new Vector2(.5f,.5f),100,0,SpriteMeshType.FullRect);
                reactionBodies[i]=Sprite.Create(sheet,new Rect(i*tile,0,tile,tile),new Vector2(.5f,0),ppu,0,SpriteMeshType.FullRect);
            }
        }

        IEnumerator TouchFlashbackDoor(ActorView actor, bool opening, Action onImpact = null)
        {
            if (!doorActions[0, 0])
            {
                var sheet = Resources.Load<Texture2D>("KitchenChapter/Art/FamilyDoorActions");
                int width = sheet.width / 4, height = sheet.height / 2;
                var pivot = new Vector2(.5f, 9f / 448f);
                for (int row = 0; row < 2; row++)
                {
                    var body = row == 0 ? room.Grandma : room.Dad;
                    float paintedHeight = row == 0 ? 405 : 423;
                    float ppu = paintedHeight * (height / 448f) / body.Idle[0].bounds.size.y;
                    for (int frame = 0; frame < 4; frame++)
                    {
                        var rect = new Rect(frame * width, (1 - row) * height, width, height);
                        doorActions[row, frame] = Sprite.Create(sheet, rect, pivot, ppu, 0, SpriteMeshType.FullRect);
                    }
                }
            }

            int action = opening ? 0 : 1;
            actor.Renderer.flipX = false;
            actor.Renderer.sprite = doorActions[action, 0];
            yield return Delay(opening ? .21f : .09f);
            actor.Renderer.sprite = doorActions[action, 1];
            yield return Delay(opening ? .18f : .08f);
            actor.Renderer.sprite = doorActions[action, 2];
            if (qa) yield return Capture(opening ? "02m-grandma-reaches-door" : "02b-door");

            room.Door.sprite = opening ? room.OpenDoor : room.ClosedDoor;
            // The empty jamb is already in the wall painting. Only the closed leaf needs its own renderer.
            room.Door.enabled = !opening;
            if (opening) doorOpened = true;
            SceneSounds.Door(effects, opening, opening ? .56f : .68f);
            onImpact?.Invoke();

            yield return Delay(.12f);
            actor.Renderer.sprite = doorActions[action, 3];
            yield return Delay(.15f);
        }

        void MoveMom(Vector2 next)
        {
            var delta=next-(Vector2)flashMom.transform.position;
            int planted = Mathf.FloorToInt(momDistance / .495f);
            momDistance+=delta.magnitude;
            if (Mathf.FloorToInt(momDistance / .495f) != planted)
                SceneSounds.Step(footsteps, false, ref lastMomStep, .41f);
            flashMom.transform.position=next;
            // Use the mother's own authored stride, with the same material as her idle pose.
            float stride = momDistance / .99f;
            int frame = Mathf.FloorToInt(stride * 4) % 4;
            if(Mathf.Abs(delta.x)>.001f) flashMom.Renderer.flipX=delta.x>0;
            flashMom.Renderer.sprite=momSteps[frame];
            flashMom.Renderer.sortingOrder=ActorView.Depth(next.y);
            float pace = Mathf.Clamp01(delta.magnitude / Mathf.Max(.001f, Time.deltaTime * 1.2f));
            flashMom.transform.localRotation = Quaternion.Euler(0, 0, pace * (.8f * Mathf.Sin(stride * 2 * Mathf.PI) - .4f * delta.normalized.x));
        }

        IEnumerator ApproachGrace()
        {
            Vector2 start=flashMom.gameObject.activeSelf ? (Vector2)flashMom.transform.position : new Vector2(5.98f,.76f);
            Vector2 end=Grace.Body.position+flashEscort.MotherOffset;
            Vector2 bend=new Vector2(6.1f,(start.y+end.y)*.5f);
            float framing = WorldCamera.orthographicSize;
            Vector3 view = WorldCamera.transform.position;
            float duration = Mathf.Max(2.6f, Vector2.Distance(start,end)/1.45f);
            flashMom.transform.position=start;
            momDistance=0;
            flashMom.gameObject.SetActive(true);
            bool strideCaptured = false;
            for(float time=0;time<1;)
            {
                time=Mathf.Min(1,time+Time.deltaTime/duration);
                float t=Mathf.SmoothStep(0,1,time);
                MoveMom(Vector2.Lerp(Vector2.Lerp(start,bend,t),Vector2.Lerp(bend,end,t),t));
                WorldCamera.orthographicSize = Mathf.Lerp(framing, RoomLayout59.ViewHalfHeight / 96f, t);
                WorldCamera.transform.position = Vector3.Lerp(view, CameraPosition(Grace.Body.position + Vector2.up * .34f), t);
                if (qa && !strideCaptured && time > .90f)
                {
                    strideCaptured = true;
                    float strideHeight = flashMom.Renderer.sprite.bounds.size.y * flashMom.transform.lossyScale.y * .96f;
                    if (Mathf.Abs(strideHeight - flashEscort.MotherHeight) > .04f)
                        throw new InvalidOperationException("Mom changes scale between her stride and the paired poses.");
                    yield return Capture("v65-mom-stride");
                }
                yield return null;
            }
            flashMom.Renderer.flipX=false;
            flashMom.transform.localRotation = Quaternion.identity;
            flashMom.transform.localScale = momScale;
            flashMom.Look(Grace.Body.position-end);
            Grace.LookAt(end);
        }


        void PrepareFlashbackMother()
        {
            if(!flashMom){
                var source=Array.Find(Rooms[0].Targets,t=>t.Id==TargetId.Mom).Speaker;
                flashMom=new GameObject("Mom at the entrance").AddComponent<ActorView>();
                flashMom.transform.SetParent(room.transform);
                flashMom.Idle=source.Idle;
                var sheet=Resources.Load<Texture2D>("KitchenChapter/Art/MomStride");
                int w=sheet.width/4, h=sheet.height/2;
                flashEscort = FlashbackEscort.Create(room.transform, Grace.View);
                float ppu=h*.96f/source.Idle[0].bounds.size.y;
                for(int f=0;f<4;f++)
                    momSteps[f]=Sprite.Create(sheet,new Rect(f*w,h,w,h),new Vector2(.5f,.025f),ppu,0,SpriteMeshType.FullRect);
                flashMom.Renderer=flashMom.gameObject.AddComponent<SpriteRenderer>();
                flashMom.Renderer.sharedMaterial=source.Renderer.sharedMaterial;
                flashMom.Renderer.color=source.Renderer.color;
                flashMom.transform.localScale=Vector3.one * (flashEscort.MotherHeight / source.Idle[0].bounds.size.y);
                momScale = flashMom.transform.localScale;
            }
            flashMom.transform.position=new Vector2(5.97f,.70f);
            flashMom.Look(Vector2.up);
            flashMom.gameObject.SetActive(false);
        }

        Sprite MemoryPrint(string name)
        {
            var texture=Story41Art.Load(name);
            return Sprite.Create(texture,new Rect(0,0,texture.width,texture.height),new Vector2(.5f,.5f));
        }

        IEnumerator PhotoCloseup(string image,string speaker,string words,Expression expression=Expression.Quiet)
        {
            var photo=MemoryPrint(image);
            HUD.Picture(photo);
            yield return Say(speaker,words,expression:expression);
            HUD.Picture(null);
            Destroy(photo);
        }

        IEnumerator SpillPictures()
        {
            bool capturedImpact = false;
            var feet=(Vector2)room.Grandma.transform.position;
            var hand=feet+new Vector2(.19f,.59f);
            var landings=new[]{new Vector2(-.13f,-.17f),new Vector2(.25f,-.33f),new Vector2(.46f,-.19f)};
            var prints=new SpriteRenderer[3];
            for(int i=0;i<prints.Length;i++)
            {
                var print=new GameObject("Fallen "+MemoryPhotos.Names[i]).AddComponent<SpriteRenderer>();
                print.transform.SetParent(room.transform);
                print.sprite=MemoryPrint(MemoryPhotos.Names[i]);
                print.transform.localScale=Vector3.one*(.25f/print.sprite.bounds.size.x);
                print.transform.position=hand;
                print.sortingOrder=room.Grandma.Renderer.sortingOrder+2;
                prints[i]=print;
            }
            for(float time=0;time<1.26f;time+=Time.deltaTime)
            {
                for(int i=0;i<prints.Length;i++)
                {
                    float t=Mathf.Clamp01((time-.085f*i)/(.62f+.04f*i));
                    var p=prints[i];
                    var floor=feet+landings[i];
                    var drift=Vector2.Lerp(new Vector2(hand.x,feet.y),floor,t);
                    float height=.59f*(1-t*t);
                    p.transform.position=drift+Vector2.up*height;
                    float flutter=Mathf.Sin(t*Mathf.PI*2+i)*Mathf.Sin(t*Mathf.PI);
                    p.transform.rotation=Quaternion.Euler(56*t+15*flutter,0,(i-1)*19*t+7*flutter);
                    if(t>=1)p.sortingOrder=ActorView.Depth(feet.y)-2;
                }
                if(qa && !capturedImpact && time>.08f)
                {
                    capturedImpact=true;
                    yield return Capture("02b-v61-photos-at-door-impact");
                }
                yield return null;
            }
            if(qa)Debug.Log("MEMORY_THREE_PRINTS_PASS");
            // These prints stay on the floor until the room goes dark.
            droppedPictures=prints;
        }
        SpriteRenderer[] droppedPictures;
        void ClearPrints()
        {
            if(droppedPictures==null)return;
            foreach(var print in droppedPictures){Destroy(print.sprite);Destroy(print.gameObject);}
            droppedPictures=null;
        }

        IEnumerator LeaveWithMom()
        {
            Vector2 start = Grace.Body.position;
            Vector2 end = new Vector2(5.79f, 1.41f);
            var bend = new Vector2(5.84f, Mathf.Lerp(start.y, end.y, .62f));
            float duration = Mathf.Max(2.7f, Vector2.Distance(start, end) / 1.13f);
            float distance = 0;
            int frames = 0;
            bool capturedWalk = false;
            for (float time = 0; time < 1;)
            {
                time = Mathf.Min(1, time + Time.deltaTime / duration);
                float t = Mathf.SmoothStep(0, 1, time);
                Vector2 prior = Grace.Body.position;
                Grace.MoveScripted(Vector2.Lerp(Vector2.Lerp(start, bend, t), Vector2.Lerp(bend, end, t), t));
                int gracePlant = Mathf.FloorToInt(distance / .365f);
                int momPlant = Mathf.FloorToInt((distance + .13f) / .365f);
                distance += Vector2.Distance(prior, Grace.Body.position);
                if (Mathf.FloorToInt(distance / .365f) != gracePlant)
                    SceneSounds.Step(footsteps, false, ref lastWoodStep, .34f);
                if (Mathf.FloorToInt((distance + .13f) / .365f) != momPlant)
                    SceneSounds.Step(footsteps, false, ref lastMomStep, .42f);
                int frame = Mathf.FloorToInt(distance * (4 / .98f)) % 4;
                int pose = distance < .15f ? FlashbackEscort.FirstStep : FlashbackEscort.Walk + frame;
                if (pose >= FlashbackEscort.Walk) frames |= 1 << frame;
                ShowEscort(pose);
                WorldCamera.transform.position = CameraPosition(Grace.Body.position + Vector2.up * .34f);
                if (qa && !capturedWalk && distance > 1.15f && frame == 0)
                {
                    capturedWalk = true;
                    yield return Capture("02j-mom-and-grace-walk");
                }
                yield return null;
            }
            ShowEscort(FlashbackEscort.Clasp);
            if (qa)
            {
                if (!capturedWalk || frames != 15 || Vector2.Distance(Grace.Body.position, end) > .06f)
                    throw new InvalidOperationException("The hand-held escort did not finish all its walking poses at the entrance.");
                if (Grace.View.Renderer.enabled || flashMom.Renderer.enabled || !flashEscort.IsShowing ||
                    Vector2.Distance(flashEscort.transform.position, Grace.Body.position) > .001f)
                    throw new InvalidOperationException("The paired escort separated from Grace's feet.");
                Debug.Log("FAMILY_ESCORT_HANDHOLD_PASS: original offer, reach, clasp and four registered walk poses.");
            }
        }

        void ShowEscort(int pose)
        {
            Vector2 feet = Grace.Body.position;
            Grace.View.Renderer.enabled = false;
            flashMom.Renderer.enabled = false;
            flashMom.transform.position = feet + flashEscort.MotherOffset;
            flashEscort.Show(pose, feet);
        }

        IEnumerator ReceiveGrandmasBox()
        {
            FaceSpeaker(TargetInRoom(TargetId.Dad));
            yield return Say("Dad", "Grace? Hey—what’s on your mind?", expression:Expression.Warm);
            yield return Say("Grace", "I can hear you shouting when I think about her. I’m trying to hear her laugh.", expression:Expression.Quiet);
            yield return Say("Dad", "I remember shouting. I’m sorry you heard me, Gracie. I’m sorry I did it.", expression:Expression.Quiet);
            yield return Say("Dad","Grandma left this for you. She said whenever you want to hear the song, you can wind the music box yourself.",expression:Expression.Quiet);
            yield return PhotoCloseup("HandoffV1","Grace","It has my name on it... the G leans sideways.");
            story.ParcelOpened=true;Story41Log.Data.act1_received_box=true;
            yield return Say("Dad","She wrote every letter herself. Tuck it under your coat so the rain doesn’t get it.",expression:Expression.Warm);
            HUD.Picture(OpenParcel);
            yield return Say("Grace", "A little music box, its key, and my biscuit stamp in the blue cloth.", expression: Expression.Quiet);
            HUD.Picture(null);
            story.Stage = StoryStage.Complete;
            yield return Say("Mom","Ready, Gracie? Keep the box under your coat on the way home.",expression:Expression.Quiet);
            yield return IntoBedroom();
        }

        IEnumerator IntoBedroom()
        {
            Story41Log.Phase("01c_Bedroom");
            yield return Fade(0, 1);
            HUD.Picture(WalkHomeInRain);
            ambience.Volume = .18f;
            yield return Fade(1, 0);
            if (qa && (!WalkHomeInRain || !HUD.ShowsPicture(WalkHomeInRain)))
                throw new InvalidOperationException("The walk home illustration did not open.");
            yield return Say("Mom", "I nearly rang Eleanor to tell her what James said. I had my hand in my pocket for the phone.", "05a-walk-home", Expression.Quiet);
            yield return Say("Grace", "What would you have told her?", expression: Expression.Surprise);
            yield return Say("Mom", "That he finally got up before the kettle boiled.", expression: Expression.Warm);
            yield return Fade(0, 1);
            room.gameObject.SetActive(false);
            Grace.gameObject.SetActive(false);
            cemeteryPan = true;
            AmbientBridge57.Set(LoadSoundtrack("HouseRain"),.075f,1400,.12f);
            if(qa)
            {
                if(ambience.Current!=AmbientBridge57.RainForRoom(LoadSoundtrack("HouseRain"),1400) || AmbientBridge57.RainCutoff>1800)
                    throw new InvalidOperationException("The homecoming foyer retained outdoor cemetery audio.");
                Debug.Log("ACT1_INDOOR_AUDIO_PASS");
            }
            HUD.ChapterCard(true, illustrated: true);
            yield return Fade(1, 0);
            if (qa)
            {
                Debug.Log("V76_ACT_II_TITLE_VISIBLE: " + StoryText.Display("The Things Grandma Left Behind"));
                yield return Capture("05b-act-two-bridge", 200);
            }
            music.Play(null, fade: 1.6f);
            // The shared rain bed continues into the next chapter.
            for (float visible = 0; visible < 3.2f; visible += Mathf.Min(.12f, Time.unscaledDeltaTime))
                yield return null;
            yield return Fade(0, 1);
            if (qa)
            {
                if (!Application.CanStreamedLevelBeLoaded("Kitchen"))
                    throw new InvalidOperationException("The Act II bedroom scene is unavailable.");
                if (!HUD.ShowsPicture(WalkHomeInRain)) throw new InvalidOperationException("Act II title backdrop is missing.");
                Debug.Log("V65_ACT_II_BRIDGE_PASS: illustration remains behind title; parcel leads directly home.");
#if !UNITY_WEBGL || UNITY_EDITOR
                if (Array.IndexOf(Environment.GetCommandLineArgs(), "-with-kitchen") < 0)
                {
                    Application.Quit(0);
                    yield break;
                }
#endif
            }
            KitchenPrototype.OnArrival = story;
            UnityEngine.SceneManagement.SceneManager.LoadScene("Kitchen");
        }

        IEnumerator Flashback(bool albumOnly=false)
        {
            var first=MemoryPrint(MemoryPhotos.Names[0]);
            if(!albumOnly)
            {
                yield return Say("Grace", "Dad?", "02a-grace-talk", Expression.Concern);
                yield return Delay(.8f);
                yield return Say("Dad", "Yeah, Gracie? Are you cold?", "02a-dad-portrait");
                yield return Say("Grace", "Are you crying?", expression:Expression.Concern);
                var bent = MemoryPrint("PhotoCornerBent57");
                HUD.Picture(bent);
                yield return Say("Dad", "A little... I just miss Grandma so much.", expression: Expression.Grief);
                yield return Say("Grace", "That’s you in your mud boots... why is the corner bent?", expression: Expression.Quiet);
                yield return Say("Dad", "I thought I'd flattened that corner. It was raining like this when it happened.", expression: Expression.Grief);
                HUD.Picture(null);
                Destroy(bent);
                ambience.Volume = .32f;
                SceneSounds.Door(effects, true, .22f);
                yield return Delay(.7f);
            }
            story.Stage = StoryStage.BeforeArgument;
            yield return ChangeRoom(RoomId.Flashback, firstPicture: first, arrival: new Vector2(5.12f, 4.87f));
            if (qa && music.Current != argumentMusic)
                throw new InvalidOperationException("Part 2 must start with the first memory picture.");
            Grace.LookAt(room.Grandma.transform.position);
            yield return Say("Grandma","I'd better get home. My other shoe was here a minute ago.",expression:Expression.Quiet);
            yield return Say("Mom","Grandma wants to go out. Come over to the door with me. The steps are slippery in this rain.",expression:Expression.Quiet);
            HUD.Picture(null);
            Destroy(first);
            yield return MemoryArgument63();
        }

        IEnumerator MemoryArgument63()
        {
            if (qa && Grace.CanMove) throw new InvalidOperationException("Grace can move during the argument film.");
            if (qa) Debug.Log("V72_FLASHBACK_LOCKED_PASS");
            yield return Say("Grandma","My mother waits in her coat if I'm late. I'll show her the pictures when I get there.",expression:Expression.Quiet);
            yield return Say("Grace","I can carry them for you.",expression:Expression.Warm);
            yield return Say("Mom","Let me take over for a bit.",expression:Expression.Quiet);
            yield return Say("Dad","I've got it.",expression:Expression.Concern);
            Vector2 threshold = room.Door.transform.position;
            // Each person steps up to the latch, then back beside it as the door swings.
            Vector2 grandmaMark = threshold + new Vector2(-.32f, -.71f);
            Vector2 dadMark = threshold + new Vector2(.88f, -.71f);
            Vector2 dadAisle = threshold + new Vector2(.34f, -.71f);
            // Grace makes room at the latch. The same move leaves clear floor for
            // Mom to take her hand even if the player approached from the doorway.
            Vector2 before = Grace.Body.position;
            Vector2 watching = new Vector2(5.25f, 4.64f);
            var retreat = Grace.CanSweep(before, watching) ? new[] { watching } :
                new[] { new Vector2(6.43f, before.y), new Vector2(6.43f, watching.y), watching };
            foreach (var stop in retreat)
            {
                before = Grace.Body.position;
                if (!Grace.CanSweep(before, stop)) break;
                float travel = Mathf.Max(.20f, 1.5f * Vector2.Distance(before, stop) / Grace.WalkSpeed);
                for (float t=0;t<1;)
                {
                    t=Mathf.Min(1,t+Time.deltaTime/travel);
                    Grace.MoveScripted(Vector2.Lerp(before,stop,Mathf.SmoothStep(0,1,t)));
                    yield return null;
                }
            }
            if (qa && Vector2.Distance(Grace.Body.position, watching) > .1f)
                throw new InvalidOperationException("Grace did not finish the walk away from the latch.");
            Grace.LookAt(grandmaMark);
            yield return WalkActor(room.Grandma, grandmaMark + Vector2.up * .42f, frameDoor: true);
            yield return TouchFlashbackDoor(room.Grandma, true);
            // The jamb and cupboard leave a narrow strip of clear floor beside the door.
            yield return WalkActor(room.Grandma, grandmaMark);
            room.Grandma.Look(Vector2.right);
            music.Volume = .22f;
            if (qa)
            {
                if (music.Current != argumentMusic)
                    throw new InvalidOperationException("The argument soundtrack did not start with the memory.");
                Debug.Log("V67_ARGUMENT_AUDIO_PASS: Part 2 crossfades at memory entry.");
            }
            yield return Say("Dad", "Mum, look at the steps. You'll slip.", expression: Expression.Concern);
            Grace.LookAt(dadMark);
            yield return WalkActor(room.Dad, dadMark);
            yield return WalkActor(room.Dad, dadAisle);
            yield return WalkActor(room.Dad, threshold + new Vector2(.34f, -.32f));
            Coroutine falling = null;
            yield return TouchFlashbackDoor(room.Dad, false, () =>
            {
                LoadDoorReactions();
                room.Grandma.Look(Vector2.down);
                room.Grandma.Renderer.sprite = reactionBodies[0];
                falling = StartCoroutine(SpillPictures());
                Debug.Log("V61_SLAM_PHOTOS_SAME_FRAME: " + Time.frameCount);
            });
            yield return WalkActor(room.Dad, dadAisle);
            yield return WalkActor(room.Dad, dadMark);
            Vector2 grandmaFeet = room.Grandma.transform.position;
            Vector2 dadFeet = room.Dad.transform.position;
            doorClosedBeside = Mathf.Abs(grandmaFeet.y - dadFeet.y) < .05f &&
                grandmaFeet.y <= threshold.y - .65f && dadFeet.x - grandmaFeet.x > .64f &&
                dadFeet.x > threshold.x && grandmaFeet.x < threshold.x;
            yield return Say("Grandma","Oh!", "02e-startled",portraitOverride:reactionFaces[0]);
            yield return falling;
            room.Grandma.Renderer.sprite=reactionBodies[1];
            yield return Delay(.78f);
            yield return Say("Grandma","My pictures. They're on the floor.","02f-looking-for-home",portraitOverride:reactionFaces[1]);
            yield return Delay(.6f);
            yield return Say("Grandma","She waits with her coat on when I’m late.",portraitOverride:reactionFaces[1]);
            room.Dad.Look(room.Grandma.transform.position-room.Dad.transform.position);
            yield return Say("Dad","We're already home, Mum! Wait—I'll pick those up.",expression:Expression.Tense);
            if(qa)Debug.Log("FAMILY_ESCORT_APPROACH");
            yield return Say("Mom", "Give her a moment.", expression: Expression.Quiet);
            yield return ApproachGrace();
            ShowEscort(FlashbackEscort.Offer);
            yield return Say("Mom","Gracie. Here’s my hand. Come with me, sweetheart.", "02g-mom-offers-hand", Expression.Warm);
            yield return Say("Grace", "What about Grandma?", expression: Expression.Concern);
            yield return Say("Mom", "Come next door with me. I want to stay with her too. Give me your hand, love.", expression: Expression.Quiet);
            ShowEscort(FlashbackEscort.Reach);
            if (qa) yield return Capture("02h-grace-reaches");
            yield return Delay(.24f);
            ShowEscort(FlashbackEscort.Clasp);
            if (qa) yield return Capture("02i-mom-and-grace-clasp");
            yield return Delay(.30f);
            if(qa)Debug.Log("FAMILY_ESCORT_LEAVE");
            yield return LeaveWithMom();
            int response = dialogueReplay.RecordedAnswer();
            if (response < 0) HUD.Menu("Beside Mom", "The doorway is still in sight.", new[]{"Why does she want to go home?", "Why was Dad so loud?", "Move closer to Mom"}, i => {response=i; dialogueReplay.RecordAnswer(i); HUD.HideMenu();}, photoMenu:true);
            if (qa && response < 0)
            {
                yield return null;
                int answer = Array.IndexOf(Environment.GetCommandLineArgs(), "-memory-stay") >= 0 ? 2 :
                    Array.IndexOf(Environment.GetCommandLineArgs(), "-cafe-direct") >= 0 ? 0 : 1;
                HUD.HoverForVerification(answer);
                HUD.SubmitForVerification();
            }
            yield return new WaitUntil(() => response >= 0);
            if (response == 0) yield return Say("Mom","She knows what it feels like to have someone waiting for her. Perhaps this room didn't feel like hers just then.", expression: Expression.Quiet);
            else if (response == 1) {
                yield return Say("Grace","He scared me.",expression:Expression.Quiet);
                yield return Say("Mom","He scared me too. You can tell me the rest. I'm listening.",expression:Expression.Quiet);
            } else yield return Say("Mom","Here, love. We can stay here together.",expression:Expression.Warm);
            yield return Fade(0, 1);
            yield return HUD.PlayFamilyFilm("TheFold", qa, qa ? name => Capture(name) : null);
            Story41Log.Data.act1_flashback_done=true;
            story.Stage=StoryStage.OpenParcel;
            yield return ChangeRoom(RoomId.Cemetery,true,alreadyDark:true);
            ClearPrints();
            if(qa)
            {
                if (!funeralMusic || !cemeteryRain || music.Current != funeralMusic || ambience.Current != cemeteryRain)
                    throw new InvalidOperationException("The cemetery soundtrack did not return after the flashback.");
                Debug.Log("REMEMBER_CEMETERY_AUDIO_PASS");
                if(!doorOpened || !doorClosedBeside)throw new InvalidOperationException("Dad missed the door beside Grandma.");
                Debug.Log("REMEMBER_SMOKE_PASS: photos fall, Mom escorts Grace, Dad gives her the box directly.");
            }
            yield return ReceiveGrandmasBox();
        }

        string GracesThought()
        {
            if (InPrologue)
            {
                if (story.Prologue == PrologueStep.Rest) return "I want to go back to my bed.";
                if (story.Prologue == PrologueStep.LeaveForFuneral) return "Dad’s hands are full. I’ll get the front door.";
                return story.NightRoom switch
                {
                    PrologueRoom.Bedroom => "The door to the hall is just past my rug.",
                    PrologueRoom.Hall => "Her room is through the right-hand door, past the clock.",
                    PrologueRoom.InnerRoom when story.NightHeardParents && story.Prologue == PrologueStep.OpenGrandma => "That’s Dad’s voice. I can push her door open now.",
                    PrologueRoom.InnerRoom => "I’ll stand close to Grandma’s door on the right and listen.",
                    PrologueRoom.Kitchen => "I came through the dining room. I can get back to the hall that way.",
                    PrologueRoom.Dining => "Through the sitting room, then back to the clock.",
                    PrologueRoom.Foyer => "I’ll go back through the sitting room. I need the hall with the clock.",
                    _ => "I need the clock hall. I can find her door from there."
                };
            }
            return story.Stage switch
            {
                StoryStage.Farewell => "Mom pointed out the white flowers on the right. I want to read Grandma’s name.",
                StoryStage.FindDad => "Dad’s beside her stone. I could just stand next to him.",
                StoryStage.OpenParcel => "Dad’s keeping something dry under his coat. I’ll go to him.",
                StoryStage.ExploreMemory when room.Id == RoomId.Study => "I remember the view from that window.",
                _ => Objective()
            };
        }

        void Pause(int focusedChoice = 0)
        {
            Grace.CanMove = false; menuSave = false;
            HUD.Menu("Paused", GracesThought(), new[] {"Resume", "Inventory", "Save Game", "Load Game", "Sound settings", "Return to Title", StoryText.Language},
                choice =>
                {
                    if (choice == 0) CloseMenu();
                    if (choice == 1) Inventory();
                    if (choice == 2) SaveMenu(true);
                    if (choice == 3) SaveMenu(false);
                    if (choice == 4) HUD.SoundSettings(() => Pause());
                    if (choice == 5) Title();
                    if (choice == 6) { StoryText.Toggle(); Pause(6); }
                }, focusedChoice: focusedChoice);
        }
        void Inventory(bool fromPause = true)
        {
            Grace.CanMove = false;
            var items = new System.Collections.Generic.List<(string Name, Sprite Art)>();
            Sprite Art(TargetId id)
            {
                foreach (var scene in Rooms)
                    foreach (var target in scene.Targets)
                        if (target.Id == id && target.FocusArt) return target.FocusArt.sprite;
                return OpenParcel;
            }
            if (story.ParcelOpened && story.Stage == StoryStage.OpenParcel) items.Add(("Grandma’s parcel", ClosedParcel));
            if (story.ParcelOpened && story.Stage > StoryStage.OpenParcel)
            {
                items.Add(("Music box & key", Mechanism));
                items.Add(("Biscuit stamp in the blue cloth", OpenParcel));
            }
            if (story.Ribbon) items.Add(("Blue ribbon", Art(TargetId.Ribbon)));
            if (story.Book && !story.Shelved) items.Add(("Blue storybook", Art(TargetId.Book)));
            HUD.Inventory(items, () => { if (fromPause) Pause(); else CloseMenu(); });
        }
        void Save()
        {
            story.Feet = Grace.Body.position;
            story.CemeteryLayout = 2;
            string result;
            try { story.Save(saveFile); result = "Your place and keepsakes were saved."; }
            catch (Exception error) when (error is IOException || error is UnauthorizedAccessException || error is PlayerPrefsException)
            { result = "Couldn’t write the save file."; }
            menuSave = true;
            HUD.Menu("Save Game", result, new[] {"Back"}, _ => Pause());
        }
        void Load()
        {
            if (!Act1Story.TryRead(saveFile, out var saved))
            {
                HUD.Menu("Load Game", "There is no readable save.", new[] {"Back"}, _ => { if (atTitle) Title(); else Pause(); });
                return;
            }
            Restore(saved);
        }

        void Restore(Act1Story saved)
        {
            prologue?.Hide();
            HUD.HideTitleKeepsakes();
            story = saved; atTitle = false; menuSave = false;
            HUD.HideMenu();
            if (InPrologue)
            {
                EnterPrologue(story.Feet);
                lastPrologueAutosave = (story.Prologue, story.NightRoom, story.NightHeardParents);
                lastAutosave = null;
                Enable();
                return;
            }
            if (story.Stage == StoryStage.FindMom && story.CemeteryLayout < 2) story.Stage = StoryStage.OpenParcel;
            if (story.Room == RoomId.Study && story.Stage == StoryStage.FindStudy)
                story.Stage = StoryStage.ExploreMemory;
            bool cemeteryMoved = story.Room == RoomId.Cemetery && story.CemeteryLayout < 2;
            Enter(story.Room, cemeteryMoved && story.Stage >= StoryStage.FindMom, cemeteryMoved ? null : story.Feet);
            lastAutosave = story.Stage;
            Enable();
        }

        void MaybeAutosave()
        {
            if (InPrologue)
            {
                var state = (story.Prologue, story.NightRoom, story.NightHeardParents);
                if (lastPrologueAutosave == state) return;
                lastPrologueAutosave = state;
                if (!qa) HUD.AutosaveNotice(StoreSlot(GameSaveSlots.Auto));
                return;
            }
            if (lastAutosave == story.Stage) return;
            if (story.Stage != StoryStage.Farewell && story.Stage != StoryStage.FindDad &&
                story.Stage != StoryStage.OpenParcel && story.Stage != StoryStage.BeforeArgument && story.Stage != StoryStage.FindStudy && story.Stage != StoryStage.ExploreMemory &&
                story.Stage != StoryStage.Complete) return;
            lastAutosave = story.Stage;
            HUD.AutosaveNotice(StoreSlot(GameSaveSlots.Auto));
        }

        bool StoreSlot(int slot)
        {
            story.Feet = Grace.Body.position;
            story.CemeteryLayout = 2;
            string label = InPrologue ? "Prologue · The storm" :
                room.Id == RoomId.Cemetery ? "Act I · Cemetery" : "Act I · The house";
            var pending = activeLine == null ? null : dialogueReplay.Capture(new[] {activeLine});
            return GameSaveSlots.Write(slot, false, label, JsonUtility.ToJson(story), pending);
        }

        void SaveMenu(bool saving, string message = null)
        {
            menuSave = true;
            if (atTitle && !saving) Debug.Log("REMEMBER_TITLE_LOAD_SLOTS");
            HUD.Menu(saving ? "Save Game" : "Load Game", message ?? (saving ?
                "Choose a manual slot. An occupied slot will be replaced." : "Choose a saved game."),
                GameSaveSlots.Labels(), slot =>
                {
                    if (slot == GameSaveSlots.Count) { CloseMenu(); return; }
                    if (saving) { SaveMenu(true, StoreSlot(slot) ? "Game saved." : "Couldn’t save the game."); return; }
                    if (!LoadSlot(slot)) SaveMenu(false, "This save could not be read.");
                }, slot => GameSaveSlots.CanChoose(slot, saving));
        }

        bool LoadSlot(int slot)
        {
            var entry = GameSaveSlots.Read(slot);
            if (entry == null) return false;
            if (entry.kitchen)
            {
                TransferSlot = entry;
                KitchenPrototype.RestoreOnStart = entry.data;
                UnityEngine.SceneManagement.SceneManager.LoadScene("Kitchen");
                return true;
            }
            if (!Act1Story.TryDecode(entry.data, out var saved)) return false;
            if (busy || entry.dialogue != null || saved.Room == RoomId.Flashback)
            {
                TransferSlot = entry;
                RestoreOnStart = saved;
                UnityEngine.SceneManagement.SceneManager.LoadScene("RememberMeAct1");
            }
            else
            {
                DialogueJournal.Restore(entry.history);
                Restore(saved);
            }
            return true;
        }

        void MarkDialogueStart(string action)
        {
            story.Feet = Grace.Body.position;
            story.CemeteryLayout = 2;
            dialogueReplay.Reset(action,JsonUtility.ToJson(story));
        }

        void ContinueSavedDialogue(DialogueSave save)
        {
            if (save?.action == "begin")
            {
                dialogueReplay.Resume(save);
                StartCoroutine(Begin());
                return;
            }
            if (save?.action != null && Act1Story.TryDecode(save.state,out var start))
            {
                Restore(start);
                dialogueReplay.Resume(save);
                if (save.action.StartsWith("target:",StringComparison.Ordinal) &&
                    Enum.TryParse<TargetId>(save.action.Substring(7),out var id))
                {
                    Lock();
                    FaceSpeaker(TargetInRoom(id));
                    StartCoroutine(Interact(id));
                    return;
                }
                if (save.action.StartsWith("night:",StringComparison.Ordinal) &&
                    Act1Prologue.FindSpot(story.NightRoom,save.action.Substring(6)) is Act1Prologue.Spot spot)
                {
                    Lock();
                    StartCoroutine(UsePrologueSpot(spot));
                    return;
                }
            }
            if (room && room.Id == RoomId.Flashback)
            {
                Lock();
                StartCoroutine(MemoryArgument63());
            }
        }

        void CloseMenu()
        {
            if (menuSave) { if (atTitle) Title(); else Pause(); return; }
            HUD.HideMenu(); HUD.ShowHUD(true); Grace.CanMove = true;
        }

        bool qaWind, doorOpened, doorClosedBeside;
        IEnumerator TestPuddle()
        {
            var target = TargetInRoom(TargetId.Puddle);
            Grace.Place(target.Approach);
            yield return null;
            if (nearby != target || !HUD.ShowsPrompt("C", "Crouch to look into the puddle"))
                throw new InvalidOperationException("The standing puddle prompt must show the crouch control.");
            Trigger(TargetId.Puddle);
            if (busy || HUD.ShowsPicture(PuddleReflection))
                throw new InvalidOperationException("The puddle opened while Grace was standing.");
            yield return Capture("01g-puddle-approach");

            Grace.SetInput(Vector2.zero, false, true);
            yield return null;
            if (!Grace.Crouched || !HUD.ShowsPrompt("E / Enter", "Look into the puddle"))
                throw new InvalidOperationException("The crouched puddle prompt must show the interaction control.");
            Trigger(TargetId.Puddle);
            if (!busy || !PuddleReflection || !HUD.ShowsPicture(PuddleReflection))
                throw new InvalidOperationException("The puddle illustration did not open while Grace was crouching.");
            yield return new WaitUntil(() => !busy);
            if (HUD.ShowsPicture(PuddleReflection))
                throw new InvalidOperationException("The puddle illustration stayed open after dialogue.");
        }

        IEnumerator TestAction(TargetId target, Vector2 offset = default)
        {
            var entry = Array.Find(room.Targets, item => item.Id == target);
            if (!entry) throw new InvalidOperationException("Smoke target not present: " + target);
            Grace.Place(entry.Approach + offset);
            if (entry.Speaker) Grace.LookAt(entry.Speaker.transform.position);
            if (NeedsCrouch(target)) Grace.SetInput(Vector2.zero, false, true);
            yield return new WaitForFixedUpdate();
            nearby = Closest(Grace.Body.position, Grace.View.Forward);
            if (!nearby || nearby.Id != target) throw new InvalidOperationException("Unreachable smoke interaction: " + target);
            if (target == TargetId.Mom && offset != Vector2.zero) yield return Capture("01e-mom-prompt");
            Trigger(nearby.Id);
            if (entry.Speaker)
            {
                Vector2 toSpeaker = (Vector2)entry.Speaker.transform.position - Grace.Body.position;
                if (Grace.View.Facing != ActorView.Direction(toSpeaker, -1) ||
                    entry.Speaker.Facing != ActorView.Direction(-toSpeaker, -1))
                    throw new InvalidOperationException("Dialogue sprites did not face each other: " + target);
            }
            yield return new WaitUntil(() => !busy);
        }

        IEnumerator WalkPrologueTo(Vector2 destination)
        {
            for (int i = 0; i < 380 && !busy; i++)
            {
                Vector2 delta = destination - Grace.Body.position;
                if (delta.sqrMagnitude < .17f * .17f) break;
                qaDirection = delta.normalized;
                yield return null;
                yield return new WaitForFixedUpdate();
            }
            qaDirection = Vector2.zero;
            if (!busy && Vector2.Distance(Grace.Body.position, destination) >= .22f)
                throw new InvalidOperationException("Blocked in the night " + story.NightRoom + ": " + Grace.Body.position + " to " + destination);
            yield return null;
        }

        IEnumerator UseNightSpot(string action, PrologueRoom destination, params Vector2[] waypoints)
        {
            foreach (Vector2 point in waypoints) yield return WalkPrologueTo(point);
            // Physics and HUD update on different ticks; wait for the displayed player prompt.
            float promptDeadline=Time.realtimeSinceStartup+.75f;
            while(!HUD.ShowsPrompt("E / Enter",action) && Time.realtimeSinceStartup<promptDeadline)
                yield return null;
            if (!HUD.ShowsPrompt("E / Enter", action))
                throw new InvalidOperationException("The night interaction is unreachable: " + action+
                    " room="+story.NightRoom+" feet="+Grace.Body.position+" nearby="+prologue.Nearby(story)?.Action);
            HUD.ClickInteractionForVerification();
            yield return null;
            yield return new WaitUntil(() => !busy);
            if (story.NightRoom != destination)
                throw new InvalidOperationException("Night interaction sent Grace to " + story.NightRoom + " instead of " + destination);
        }

        IEnumerator VerifyNightDoor(string action, PrologueRoom destination, Vector2[] waypoints, params string[] cues)
        {
            var heard = new List<string>();
            void Record(AudioSource source, AudioClip clip)
            {
                if (source == effects) heard.Add(clip.name);
            }

            SceneSounds.DoorPlayed += Record;
            try { yield return UseNightSpot(action, destination, waypoints); }
            finally { SceneSounds.DoorPlayed -= Record; }
            if (heard.Count != cues.Length)
                throw new InvalidOperationException(action + " played " + string.Join(", ", heard));
            for (int i = 0; i < cues.Length; i++)
                if (heard[i] != cues[i]) throw new InvalidOperationException(action + " played " + heard[i] + " instead of " + cues[i]);
        }

        IEnumerator VerifyTapSteps()
        {
            Vector2 start = Grace.Body.position;
            Vector2 facing = Grace.View.Forward;
            Sprite lastStep = null;
            var taps = new[] { (Vector2.right, true), (Vector2.right, true), (Vector2.up, true), (Vector2.left, false), (Vector2.right, true) };
            foreach (var (direction, settle) in taps)
            {
                Vector2 before = Grace.Body.position;
                // Deliver a press and release before physics observes either input.
                Grace.SetInput(direction, false, false);
                Grace.SetInput(Vector2.zero, false, false);
                yield return new WaitForFixedUpdate();
                yield return new WaitForEndOfFrame();
                Sprite pose = Grace.View.Renderer.sprite;
                int frame = Array.IndexOf(Grace.View.Walk, pose);
                if (Vector2.Dot(Grace.Body.position - before, direction) < .008f ||
                    frame < 0 || frame / 3 != ActorView.Direction(direction, -1) || frame % 3 == 1 || pose == lastStep)
                    throw new InvalidOperationException("A quick direction tap missed Grace's first walking step.");
                lastStep = pose;
                if (!settle) continue;
                yield return new WaitForSeconds(.14f);
                if (Grace.Motion != Vector2.zero || Array.IndexOf(Grace.View.Idle, Grace.View.Renderer.sprite) < 0)
                    throw new InvalidOperationException("Grace did not settle after a quick direction tap.");
            }
            Grace.Place(start);
            Grace.LookAt(start + facing);
            Debug.Log("V69_GRACE_TAP_STEPS_PASS");
        }

        IEnumerator SmokePrologue()
        {
            prologue.VerifyBedroomDepth();
            yield return Capture("00a-v57-standing");
            yield return VerifyTapSteps();
            Vector2 At(float x, float y) => Act1Prologue.At(x, y);

            yield return Capture("00a-prologue-bedroom");
            yield return VerifyNightDoor("Open the bedroom door", PrologueRoom.Hall,
                new[] { At(576, 616), At(576, 784) }, "DoorOpen", "DoorClose");
            yield return UseNightSpot("Go into your bedroom", PrologueRoom.Bedroom, At(576, 359));
            yield return UseNightSpot("Open the bedroom door", PrologueRoom.Hall, At(576, 784));
            yield return UseNightSpot("Check your parents’ door", PrologueRoom.Hall, At(318, 380));
            yield return Capture("00a-v57-parents-door-closed");
            yield return UseNightSpot("Go into the inner room", PrologueRoom.InnerRoom, At(835, 369));
            yield return UseNightSpot("Check the glasshouse door", PrologueRoom.InnerRoom, At(576, 420));
            yield return UseNightSpot("Back to the clock hall", PrologueRoom.Hall, At(576, 806));
            yield return UseNightSpot("Go into the sitting room", PrologueRoom.Parlor, At(575, 795));
            yield return Capture("00a-v61-parlor-night-return-door");
            yield return UseNightSpot("Go into the foyer", PrologueRoom.Foyer, At(851, 414), At(576, 615), At(576, 784));
            yield return UseNightSpot("Look through the front door", PrologueRoom.Foyer, At(443, 382));
            yield return WalkPrologueTo(At(735, 395));
            if (Grace.View.Renderer.color.r < .94f)
                throw new InvalidOperationException("Grace stayed in moonlight beneath the foyer lamp.");
            yield return Capture("00a-prologue-foyer-lamp");
            yield return UseNightSpot("Back to the sitting room", PrologueRoom.Parlor, At(576, 835));
            Debug.Log("REMEMBER_PROLOGUE_EXPLORATION_PASS");
            yield return UseNightSpot("Go into the dining room", PrologueRoom.Dining, At(575, 389), At(545, 285), At(214, 247));
            yield return Capture("00a-v61-dining-night");
            yield return UseNightSpot("Go into the kitchen", PrologueRoom.Kitchen,
                At(575, 627), At(166, 568), At(134, 352), At(113, 342));
            yield return Capture("00a-prologue-kitchen");
            yield return UseNightSpot("Drink a glass of water", PrologueRoom.Kitchen, At(576, 619), At(909, 366));
            story.Feet = Grace.Body.position;
            string checkpoint = JsonUtility.ToJson(story);
            if (!Act1Story.TryDecode(checkpoint, out var saved)) throw new InvalidOperationException("The storm checkpoint did not decode.");
            Restore(saved);
            if (story.Prologue != PrologueStep.FindGrandma || story.NightRoom != PrologueRoom.Kitchen ||
                Vector2.Distance(Grace.Body.position, story.Feet) > .01f)
                throw new InvalidOperationException("Loading the storm checkpoint lost Grace’s objective or position.");

            string legacy = "{\"Stage\":0,\"Room\":0,\"Prologue\":7,\"Feet\":{\"x\":9.25,\"y\":4.75}}";
            if (!Act1Story.TryDecode(legacy, out var previousCheckpoint))
                throw new InvalidOperationException("The original storm checkpoint did not decode.");
            Restore(previousCheckpoint);
            if (story.Prologue != PrologueStep.Rest || story.NightRoom != PrologueRoom.Kitchen ||
                !story.NightHeardParents || Vector2.Distance(Grace.Body.position, new Vector2(9.25f, 4.75f)) > .01f)
                throw new InvalidOperationException("The original storm checkpoint lost its room, water or position.");
            Restore(saved);

            yield return UseNightSpot("Back to the dining room", PrologueRoom.Dining, At(576, 621), At(576, 784));
            yield return UseNightSpot("Back to the sitting room", PrologueRoom.Parlor, At(159, 567), At(575, 628), At(575, 784));
            yield return UseNightSpot("Back to the clock hall", PrologueRoom.Hall, At(550, 285), At(850, 282), At(922, 247));
            yield return UseNightSpot("Go into the inner room", PrologueRoom.InnerRoom, At(835, 369));
            yield return WalkPrologueTo(At(882, 409));
            yield return new WaitUntil(() => !busy && story.Prologue == PrologueStep.OpenGrandma);
            yield return VerifyNightDoor("Push the door open a crack", PrologueRoom.InnerRoom,
                new[] { At(882, 409) }, "DoorOpen");
            yield return Capture("00a-v57-grandma-door-ajar");
            yield return Capture("00a-grandmas-door");
            yield return VerifyNightDoor("Open the door", PrologueRoom.Foyer, new[] { At(882, 409) }, "PullDoor");
            yield return Capture("00a-funeral-departure");
            yield return WalkPrologueTo(prologue.ObjectiveFeet(story));
            yield return Capture("00a-v61-front-door-rain-panes");
            yield return VerifyNightDoor("Open the front door", PrologueRoom.None, new[] { prologue.ObjectiveFeet(story) }, "DoorOpen");
            Debug.Log("V69_NIGHT_DOOR_FOLEY_PASS");
            if (InPrologue || room.Id != RoomId.Cemetery || story.Stage != StoryStage.Farewell)
                throw new InvalidOperationException("The storm did not hand off to the funeral.");
            Debug.Log("REMEMBER_PROLOGUE_PASS");
        }

        IEnumerator Smoke()
        {
            yield return null;
#if !UNITY_WEBGL || UNITY_EDITOR
            if (Array.IndexOf(Environment.GetCommandLineArgs(), "-title-check") >= 0)
            {
                yield return VerifyTitlePresentation();
                Application.Quit();
                yield break;
            }
#endif
            HUD.HoverForVerification(0);
            HUD.VerifyFocus(0);
            yield return Capture("00-title");
            HUD.HoverForVerification(0);
            HUD.SubmitForVerification();
            if (atTitle || story.Prologue != PrologueStep.LeaveBedroom)
                throw new InvalidOperationException("New Game must open at night in Grace’s bedroom.");
            yield return new WaitUntil(() => !busy && !atTitle);
            yield return VerifySoundSettings61();
            yield return SmokePrologue();
            if (!WorldCamera.orthographic || Rooms.Length != 4) { Application.Quit(2); yield break; }
            Inventory(false); HUD.VerifyInventory(0); CloseMenu();
            Grace.Place(room.Entry);
            Debug.Log("EMPTY_START_INVENTORY_PASS");
            yield return Capture("01-cemetery");
            // Stay beyond a complete score cycle: Part 2 must never start on a timer.
            yield return new WaitForSecondsRealtime(funeralMusic.length + 2);
            if (music.Current != funeralMusic)
                throw new InvalidOperationException("Cemetery advanced to Part 2 before entering the memory.");
            Debug.Log("V61_CEMETERY_PART1_LOOP_PASS");
#if !UNITY_WEBGL || UNITY_EDITOR
            if(Array.IndexOf(Environment.GetCommandLineArgs(),"-presentation-check")>=0)
            {
                Debug.Log("V61_PRESENTATION_PASS");
                Application.Quit(0);
                yield break;
            }
#endif
            if (room.Size != new Vector2(22, 15) || room.GetComponentsInChildren<ActorView>().Length != 5 ||
                room.GetComponentInChildren<Act1Patrol>())
                throw new InvalidOperationException("The cemetery must contain only Grace’s five family NPCs.");
            Vector3 entryCamera = WorldCamera.transform.position;
            float entryZoom = WorldCamera.orthographicSize;
            qaWideView = true;
            WorldCamera.orthographicSize = room.Size.y / 2;
            WorldCamera.transform.position = new Vector3(room.Size.x / 2, room.Size.y / 2, -10);
            HUD.Locate(WorldCamera, null, null);
            yield return Capture("01b-cemetery-overview");
            WorldCamera.transform.position = entryCamera;
            WorldCamera.orthographicSize = entryZoom;
            qaWideView = false;
            Vector2 walkedFrom = Grace.Body.position;
            qaDirection = Vector2.up;
            yield return MotionFrames(17);
            float walked = Vector2.Distance(walkedFrom, Grace.Body.position);
            if (walked < .4f || Array.IndexOf(Grace.View.Walk, Grace.View.Renderer.sprite) < 0)
                throw new InvalidOperationException($"Walk input moved {walked:F2} units with sprite {Grace.View.Renderer.sprite.name}.");
            yield return Capture("01a-walk");
            qaDirection = Vector2.left;
            yield return null;
            yield return new WaitForFixedUpdate();
            if (Grace.Motion.x >= -.001f || Grace.Motion.y <= .001f)
                throw new InvalidOperationException("Steering must travel through an intermediate heading when the input turns.");
            qaDirection = Vector2.up;
            qaSprint = true;
            yield return MotionFrames();
            if (!Grace.Running || Array.IndexOf(Grace.View.Run, Grace.View.Renderer.sprite) < 0)
                throw new InvalidOperationException("Sprint input did not draw a run frame.");
            yield return Capture("01a-run");
            qaSprint = false;
            Grace.SetInput(qaDirection, false, true);
            yield return MotionFrames();
            if (!Grace.Crouched || Grace.Running || Array.IndexOf(Grace.View.Crouch, Grace.View.Renderer.sprite) < 0)
                throw new InvalidOperationException("Crouch input did not draw a crouch frame.");
            yield return Capture("01a-crouch");
            qaSprint = true;
            yield return MotionFrames();
            if (Grace.Crouched || !Grace.Running)
                throw new InvalidOperationException("Sprint input did not release the crouch.");
            qaDirection = Vector2.zero; qaSprint = false;
            Debug.Log("REMEMBER_MOTION_PASS: separate walk, sprint, and crouch poses; sprint exits crouch.");
            Grace.Place(new Vector2(11f, 1.18f));
            qaDirection = Vector2.down;
            float gateDeadline = Time.time + 1f;
            yield return new WaitUntil(() => HUD.ShowsDialogue("Mom  ·  By the path", "Grandma’s headstone") || Time.time >= gateDeadline);
            qaDirection = Vector2.zero;
            if (!HUD.ShowsDialogue("Mom  ·  By the path", "Grandma’s headstone"))
                throw new InvalidOperationException("Mom did not direct Grace from the gate to Grandma’s headstone.");
            yield return new WaitUntil(() => !busy);
            yield return MotionFrames();
            if (gateCalls != 1) throw new InvalidOperationException("Walking to the gate must trigger exactly one call while inside the region.");
            var mom = TargetInRoom(TargetId.Mom);
            foreach (var direction in new[] { Vector2.left, Vector2.right, Vector2.up, Vector2.down })
            {
                Vector2 point = (Vector2)mom.Footprint.bounds.center + direction * .55f;
                if (Closest(point, -direction) != mom) throw new InvalidOperationException($"Mom is inaccessible from {direction}.");
            }
            yield return TestAction(TargetId.Mom, new Vector2(.45f, .64f));
            yield return TestAction(TargetId.Aunt);
            yield return TestAction(TargetId.Uncle);
            yield return TestAction(TargetId.Register);
            yield return TestAction(TargetId.Plaque);
            yield return TestAction(TargetId.Note);
            yield return TestPuddle();
            yield return TestAction(TargetId.Birdbath);
            yield return TestAction(TargetId.Grandfather);
            yield return TestAction(TargetId.FamilyPlot);
            yield return TestAction(TargetId.OldCross);
            yield return TestAction(TargetId.Memorial);
            var grave = TargetInRoom(TargetId.Grave);
            Grace.Place(grave.Approach);
            WorldCamera.transform.position = CameraPosition(Grace.Body.position);
            yield return null;
            yield return Capture("01c-grave-guidance");
            if (!HUD.HasObjectiveArrow) throw new InvalidOperationException("The headstone objective arrow did not appear.");
            yield return TestAction(TargetId.WhiteFlowers);
            yield return TestAction(TargetId.Ribbon);
            if (!story.Ribbon) { Application.Quit(8); yield break; }
            for (int index = 0; index < 4; index++) yield return TestAction((TargetId)((int)TargetId.WiltedGrave + index));
            yield return TestAction(TargetId.WiltedGrave);
            if (story.Graves != 15 || !story.MomCalled || qaMomPans != 1 || story.Stage != StoryStage.Farewell)
                throw new InvalidOperationException("The four unique graves must trigger exactly one reminder before reading Grandma’s headstone.");
            yield return TestAction(TargetId.Grave);
            if (!room.Dad.Crying || Array.IndexOf(room.Dad.Cry, room.Dad.Renderer.sprite) < 0)
                throw new InvalidOperationException("Dad did not switch to the crying sprite after the headstone interaction.");
            story.Graves &= 7;
            story.MomCalled = false;
            yield return TestAction(TargetId.PebbleGrave);
            if (story.Stage != StoryStage.FindDad || qaMomPans != 1)
                throw new InvalidOperationException("Visiting the last old grave after reading Grandma’s headstone must leave Dad’s objective active.");
            Save();
            var savedPosition=Grace.Body.position;
            yield return null;
            Title(); Load();
            if(story.Stage!=StoryStage.FindDad || Vector2.Distance(savedPosition,Grace.Body.position)>.02f)
                throw new InvalidOperationException("Cemetery save did not restore the conversation with Dad.");
            if (!StoreSlot(1) || GameSaveSlots.CanChoose(GameSaveSlots.Auto, true) ||
                !Act1Story.TryDecode(GameSaveSlots.Read(GameSaveSlots.Auto)?.data, out var autosave) ||
                !Act1Story.TryDecode(GameSaveSlots.Read(1)?.data, out var manual) ||
                autosave.Stage != StoryStage.FindDad || Vector2.Distance(manual.Feet, savedPosition) > .02f)
                throw new InvalidOperationException("The independent Act I autosave and manual slot did not round-trip.");
            HUD.AutosaveNotice(true);
            Debug.Log("ACT1_SAVE_SLOTS_PASS");
            yield return TestAction(TargetId.Dad);
        }

        static IEnumerator MotionFrames(int count = 12)
        {
            yield return null;
            for (int i = 0; i < count; i++) yield return new WaitForFixedUpdate();
            yield return new WaitForEndOfFrame();
        }
        IEnumerator VerifySoundSettings61()
        {
            float originalMusic=AudioPreferences.Music,originalEffects=AudioPreferences.Effects;
            var score=music.Current;float position=music.PositionSeconds;
            Pause();HUD.ChooseForVerification(4);
            if(!HUD.SoundSettingsOpen || Grace.CanMove)throw new InvalidOperationException("Act I sound controls did not open from Pause.");
            try
            {
                HUD.SetSoundForVerification(.65f,.25f);
                HUD.MoveFocusForVerification(MoveDirection.Right);
                if(Mathf.Abs(AudioPreferences.Music-.66f)>.001f || Mathf.Abs(AudioPreferences.Effects-.25f)>.001f)
                    throw new InvalidOperationException("Music slider did not handle the right arrow independently.");
                HUD.MoveFocusForVerification(MoveDirection.Down);HUD.MoveFocusForVerification(MoveDirection.Right);
                if(Mathf.Abs(AudioPreferences.Effects-.26f)>.001f)
                    throw new InvalidOperationException("Sound slider keyboard navigation failed.");
                HUD.SetSoundForVerification(.65f,.25f);
                yield return null;
                if(Mathf.Abs(effects.volume-AudioPreferences.Level(effects)*.25f)>.001f)
                    throw new InvalidOperationException("Act I sound effects gain did not reach its source.");
                yield return Capture("00a-v61-sound-settings");
                HUD.SetSoundForVerification(0,0);yield return null;
                if(music.AudibleLevel>.001f || ambience.AudibleLevel>.001f || effects.volume>.001f)
                    throw new InvalidOperationException("Sound settings did not mute score, rain and effects.");
                HUD.CloseSoundSettings();HUD.ChooseForVerification(4);
                if(HUD.SoundLevelsForVerification.sqrMagnitude>.001f ||
                    PlayerPrefs.GetFloat(AudioPreferences.MusicKey,-1)!=0 || PlayerPrefs.GetFloat(AudioPreferences.EffectsKey,-1)!=0)
                    throw new InvalidOperationException("Sound settings did not persist after closing the panel.");
                if(music.Current!=score || music.PositionSeconds<position)
                    throw new InvalidOperationException("Changing volume restarted the score.");
                Debug.Log("V61_ACT1_SOUND_SETTINGS_PASS");
            }
            finally
            {
                AudioPreferences.SetMusic(originalMusic);AudioPreferences.SetEffects(originalEffects);AudioPreferences.Save();
                if(HUD.SoundSettingsOpen)HUD.CloseSoundSettings();
                HUD.ChooseForVerification(0);
            }
        }

        IEnumerator VerifyTitlePresentation()
        {
            int original = HUD.TitleCoverIndex;
            bool wasChinese = StoryText.Chinese;
            if (wasChinese) HUD.ChooseForVerification(3);
            for (int i = 0; i < 3; i++)
            {
                yield return new WaitUntil(() => HUD.TitleCoverSettled);
                HUD.VerifyTitleCover((i + original) % 3);
                yield return Capture("title-" + HUD.TitleCoverIndex + "-en");
                HUD.HoverForVerification(3);
                HUD.SubmitForVerification();
                HUD.VerifyFocus(3);
                HUD.VerifyTitleCover((i + original) % 3);
                yield return Capture("title-" + HUD.TitleCoverIndex + "-zh");
                HUD.SubmitForVerification();
                HUD.VerifyFocus(3);
                HUD.NextTitleCoverForVerification();
            }
            yield return new WaitUntil(() => HUD.TitleCoverSettled);
            HUD.VerifyTitleCover(original);
            if (wasChinese) HUD.ChooseForVerification(3);
            Debug.Log("V72_TITLE_GALLERY_PASS: three paintings, rain, and both languages retain focus.");
            float deadline = Time.unscaledTime + 8;
            yield return new WaitUntil(() => HUD.TitleWindingActive || Time.unscaledTime >= deadline);
            if (!HUD.TitleWindingActive || HUD.TitleCoverIndex != original)
                throw new InvalidOperationException("The title did not wind the music box before changing the painting.");
            var frames = new System.Collections.Generic.HashSet<Rect>();
            while (HUD.TitleWindingActive)
            {
                frames.Add(HUD.TitleKeyUv);
                if (HUD.TitleCoverIndex != original || music.Current != TitleMusic)
                    throw new InvalidOperationException("Winding replaced the painting or the score too early.");
                yield return null;
            }
            if (frames.Count < 4 || music.Current != TitleMusic)
                throw new InvalidOperationException("The title winding animation did not preserve its frames or score.");
            yield return new WaitUntil(() => HUD.TitleCoverSettled);
            HUD.VerifyTitleCover((original + 1) % 3);
            Debug.Log("V77_TITLE_WINDING_PASS: frame sequence precedes the automatic cover change.");
        }

        IEnumerator Capture(string name, int minimumLit = 1500)
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            yield return null;
#else
            string location = Path.Combine(Application.dataPath, "..", "..", "..", "QA");
            var arguments = Environment.GetCommandLineArgs();
            int captureArgument = Array.IndexOf(arguments,"-kitchen-capture");
            if(captureArgument>=0 && captureArgument+1<arguments.Length) location=arguments[captureArgument+1];
            Directory.CreateDirectory(location);
            var target = RenderTexture.GetTemporary(Screen.width, Screen.height, 24, RenderTextureFormat.ARGB32);
            var prior = RenderTexture.active;
            var texture = new Texture2D(target.width, target.height, TextureFormat.RGB24, false);
            HUD.PrepareCapture(WorldCamera);
            yield return null;
            try
            {
                WorldCamera.targetTexture=target; WorldCamera.Render(); WorldCamera.targetTexture=null;
                RenderTexture.active = target;
                texture.ReadPixels(new Rect(0, 0, target.width, target.height), 0, 0);
                texture.Apply();
                var pixels = texture.GetPixels32();
                int lit = 0;
                for (int index = 0; index < pixels.Length; index += 32)
                    if (pixels[index].r + pixels[index].g + pixels[index].b > 70) lit++;
                if (lit < minimumLit) throw new InvalidOperationException("Empty capture: " + name);
                File.WriteAllBytes(Path.Combine(location, name + ".png"), texture.EncodeToPNG());
            }
            finally
            {
                HUD.FinishCapture();
                RenderTexture.active = prior;
                RenderTexture.ReleaseTemporary(target);
                Destroy(texture);
            }
#endif
        }
    }
}
