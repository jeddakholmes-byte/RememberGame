using System;
using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace RememberMe
{
    public sealed class Act1Game : MonoBehaviour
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
        AudioSource music, ambience, effects, footsteps;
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
        AudioClip[] gravelSteps, woodSteps;
        int lastGravelStep = -1, lastWoodStep = -1;
        readonly System.Random stepRandom = new();
        string saveFile;

        static bool openedChapterLink;

        void Start()
        {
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
                (Story41Link.Passages || Story41Link.Pantry || Story41Link.Reunion || Story41Link.Choices ||
                 Story41Link.Bake || Story41Link.Maze || Story41Link.Chase || Story41Link.Garden ||
                 page.Query == "?kitchen=1" || page.Query == "?kitchen-check=1"))
            {
                openedChapterLink = true;
                enabled = false;
                UnityEngine.SceneManagement.SceneManager.LoadScene("Kitchen");
                return;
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
                return;
            }
            qa = Array.IndexOf(args, "-remember-smoke") >= 0;
            saveFile = Path.Combine(Application.persistentDataPath, qa ? "qa-act1.json" : "act1.json");
#endif
            if (qa) Debug.Log("REMEMBER_SMOKE_STARTED");
            HUD.Initialize();
            graceExpressions = LoadGraceExpressions();
            grandmaExpressions = LoadGrandmaExpressions();
            momExpressions = LoadExpressions("Mom", new[] { 0, 1, 5, 2, 4, 6, 3, 7 });
            dadExpressions = LoadDadExpressions();
            music = Audio(true, .42f);
            ambience = Audio(true, .25f);
            effects = Audio(false, .42f);
            footsteps = Audio(false, .55f);
            gravelSteps = LoadSteps(Gravel, "Stone");
            woodSteps = LoadSteps(Board, "Wood");
            Grace.Footfall += PlayFootfall;
            windingClick = Resources.Load<AudioClip>("MusicBox/Winding");
            HUD.Fade(0);
            Title();
            if (qa) StartCoroutine(Smoke());
            else if (!openedChapterLink && Uri.TryCreate(Application.absoluteURL,UriKind.Absolute,out var link) && link.Query=="?scene=album")
            {
                openedChapterLink=true;
                atTitle=false;busy=true;HUD.HideMenu();
                Story41Log.Begin();
                story=new Act1Story {Stage=StoryStage.FindDad};
                StartCoroutine(Flashback(true));
            }
        }

        AudioSource Audio(bool loop, float volume)
        {
            var source = gameObject.AddComponent<AudioSource>();
            source.loop = loop; source.volume = volume;
            source.playOnAwake = false;
            return source;
        }

        static bool Press(KeyCode key) => Input.GetKeyDown(key);
        static float Axis(KeyCode plus, KeyCode altPlus, KeyCode minus, KeyCode altMinus) =>
            (Input.GetKey(plus) || Input.GetKey(altPlus) ? 1 : 0) -
            (Input.GetKey(minus) || Input.GetKey(altMinus) ? 1 : 0);

        void Update()
        {
            if (HUD.IsModal)
            {
                if (HUD.BagIsOpen) { HUD.HandleBagInput(); return; }
                HUD.HandleMenuInput();
                if (Press(KeyCode.Escape) && !busy && !atTitle) CloseMenu();
                return;
            }
            if (atTitle) return;
            if (busy)
            {
                if (HUD.TakeContinue()) read = true;
                return;
            }
            if (Press(KeyCode.Escape)) { Pause(); return; }
            if (HUD.TakeBag()) { Inventory(false); return; }
            Vector2 direction = new(Axis(KeyCode.D, KeyCode.RightArrow, KeyCode.A, KeyCode.LeftArrow),
                Axis(KeyCode.W, KeyCode.UpArrow, KeyCode.S, KeyCode.DownArrow));
            Grace.SetInput(qa ? qaDirection : direction,
                qa ? qaSprint : Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift), Press(KeyCode.C) || HUD.TakeCrouchClick());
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
                nearby.Id == TargetId.Dad && story.Stage==StoryStage.OpenParcel ? "Take Grandma’s box" : nearby.Label;
            HUD.Guide(Objective(), needsCrouch ? "C" : "E / Enter", action);
            if (nearby && HUD.TakeInteraction()) Trigger(nearby.Id);
        }

        static AudioClip[] LoadSteps(AudioClip fallback, string surface)
        {
            var clips = Resources.LoadAll<AudioClip>("Footsteps/" + surface);
            return clips.Length > 0 ? clips : new[] { fallback };
        }

        void PlayFootfall()
        {
            if (busy || atTitle || room == null || HUD.IsModal) return;
            bool outdoors = room.Id == RoomId.Cemetery;
            var clips = outdoors ? gravelSteps : woodSteps;
            int previous = outdoors ? lastGravelStep : lastWoodStep;
            int index = stepRandom.Next(previous < 0 ? clips.Length : Mathf.Max(1, clips.Length - 1));
            if (clips.Length > 1 && previous >= 0 && index >= previous) index++;
            if (outdoors) lastGravelStep = index;
            else lastWoodStep = index;

            var clip = clips[index];
            if (!clip) return;
            footsteps.pitch = .94f + (float)stepRandom.NextDouble() * .12f;
            float strength = Grace.Crouched ? .23f : Grace.Running ? .58f : .42f;
            footsteps.PlayOneShot(clip, strength * (.87f + (float)stepRandom.NextDouble() * .26f));
        }

        void LateUpdate()
        {
            if (atTitle || room == null || room.Id == RoomId.Flashback || qaWideView || cemeteryPan) return;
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
            if (room.Id == RoomId.Hall)
                return new Vector3(size.x / 2, size.y / 2, -10);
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

        string Objective() => story.Stage switch
        {
            StoryStage.Farewell => "Find Grandma’s headstone",
            StoryStage.FindDad => "Talk to Dad near the grave",
            StoryStage.FindMom => "Return to Mom by the path",
            StoryStage.OpenParcel => "Receive Grandma’s box from Dad",
            StoryStage.FindStudy => "Follow the melody to the back room",
            StoryStage.ExploreMemory => room.Id == RoomId.Hall ? "Return to the back room" : "Look through the bay window",
            StoryStage.Complete => room.Id == RoomId.Hall ? "Return to the back room" : "Leave the memory",
            _ => ""
        };

        Act1Target TargetInRoom(TargetId id) => Array.Find(room.Targets, item => item.Id == id);

        Act1Target ObjectiveTarget() => story.Stage switch
        {
            StoryStage.Farewell => TargetInRoom(TargetId.Grave),
            StoryStage.FindDad => TargetInRoom(TargetId.Dad),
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

        void Song(AudioSource source, AudioClip clip)
        {
            if (source.clip == clip && source.isPlaying) return;
            source.clip = clip;
            if (clip) source.Play(); else source.Stop();
        }

        void Title()
        {
            atTitle = true; busy = false; Grace.CanMove = false;
            HUD.ShowButterfly(WorldCamera, null);
            foreach (var entry in Rooms) entry.gameObject.SetActive(false);
            Grace.gameObject.SetActive(false);
            HUD.HideDialogue(); HUD.ShowHUD(false); HUD.Picture(Cover);
            Song(music, TitleMusic); Song(ambience, null);
            HUD.Menu("Remember Me", "A story about love, memory and goodbye.",
#if UNITY_WEBGL && !UNITY_EDITOR
                new[] {"New Game", "Continue", "Kitchen"}, choice =>
#else
                new[] {"New Game", "Continue", "Kitchen", "Quit"}, choice =>
#endif
                {
                    if (choice == 0) StartCoroutine(Begin());
                    if (choice == 1) {
                        if(!qa && KitchenPrototype.HasLatestSave){KitchenPrototype.RestoreOnStart=true;UnityEngine.SceneManagement.SceneManager.LoadScene("Kitchen");}
                        else Load();
                    }
                    if (choice == 2) {Story41Log.Begin(); UnityEngine.SceneManagement.SceneManager.LoadScene("Kitchen");}
                    if (choice == 3) Application.Quit();
                }, choice => choice != 1 || (!qa && KitchenPrototype.HasLatestSave) || Act1Story.TryRead(saveFile, out _), coverMenu: true);
        }

        IEnumerator Begin()
        {
            atTitle = false; busy = true; HUD.HideMenu();
            Story41Log.Begin();
            story = new Act1Story();
            Enter(RoomId.Cemetery);
            HUD.Picture(Gravestone);
            HUD.ChapterCard(true, funeral: true);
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
            yield return Say("Grace", "Everyone wore black today.", expression: Expression.Quiet);
            yield return Delay(.45f);
            yield return Say("Grace", "Even Uncle James wore a tie. He never wears ties.", expression: Expression.Quiet);
            FaceSpeaker(TargetInRoom(TargetId.Mom));
            yield return Say("Mom", "See the white flowers past the first crossing, on the right? That’s Grandma’s spot.");
            yield return Say("Mom", "You can go ahead. I’ll stay here by the gate.", expression: Expression.Warm);
            Enable();
        }

        void Enter(RoomId id, bool returnDoor = false, Vector2? savedFeet = null)
        {
            HUD.ShowButterfly(WorldCamera, null);
            butterflyGuiding = false;
            room = Array.Find(Rooms, entry => entry.Id == id);
            foreach (var entry in Rooms) entry.gameObject.SetActive(entry == room);
            story.Room = id;
            gateCallLatched = false;
            Grace.gameObject.SetActive(true);
            Grace.Place(savedFeet ?? (returnDoor ? room.ReturnEntry : room.Entry));
            // Older saves may contain feet inside furniture that subsequently gained
            // a full footprint. Recover onto the floor before enabling movement.
            if (savedFeet.HasValue)
            {
                float radius = Grace.Feet.radius * Grace.Feet.transform.lossyScale.x;
                for (int step = 0; step < 64 && Physics2D.OverlapCircle(Grace.Body.position, radius, 1 << 8); step++)
                    Grace.Place(Grace.Body.position + Vector2.down * .12f);
                if (Physics2D.OverlapCircle(Grace.Body.position, radius, 1 << 8)) Grace.Place(room.Entry);
            }
            if (id == RoomId.Flashback){
                Grace.LookAt(new Vector2(6,6.5f));
                PrepareFlashbackMother();
            }
            if (id == RoomId.Cemetery)
            {
                room.Dad.SetCrying(story.Stage == StoryStage.FindDad);
                room.Dad.Look(TargetInRoom(TargetId.Grave).FocusArt.transform.position - room.Dad.transform.position);
            }
            WorldCamera.orthographicSize = id switch
            {
                RoomId.Flashback => 4.4f,
                RoomId.Hall => 4.3f,
                RoomId.Cemetery => 3.38f,
                _ => 3.22f
            };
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
            Song(music, inMemory && story.Stage == StoryStage.Complete ? null : room.Music);
            ambience.volume = inMemory ? .11f : .25f;
            Song(ambience, room.Ambience);
            Physics2D.SyncTransforms();
        }

        void Enable()
        {
            busy = false;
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
            Lock();
            FaceSpeaker(TargetInRoom(id));
            StartCoroutine(Interact(id));
        }

        bool NeedsCrouch(TargetId id) => (id == TargetId.Ribbon || id == TargetId.Puddle) && !Grace.Crouched;

        internal static Sprite[] LoadDadExpressions() => LoadExpressions("Dad", new[] { 0, 1, 4, 3, 7, 6, 5, 2 });

        internal static Sprite[] LoadGraceExpressions() => LoadExpressions("Grace", new[] { 0, 1, 2, 3, 4, 5, 6, 7 });

        internal static Sprite[] LoadGrandmaExpressions() => LoadExpressions("Grandma", new[] { 0, 1, 4, 2, 3, 5, 6, 7 });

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

        IEnumerator Say(string speaker, string line, string qaPicture = null, Expression expression = Expression.Neutral, Sprite portraitOverride = null)
        {
            read = false;
            Sprite face = speaker switch
            {
                "Grace" => Face(graceExpressions, expression, GracePortrait),
                "Mom" or "Mom  ·  From the path" or "Mom  ·  By the path" => Face(momExpressions, expression, MomPortrait),
                "Dad" when room.Id == RoomId.Cemetery && room.Dad.Crying => Face(dadExpressions,
                    expression == Expression.Neutral ? Expression.Grief : expression, DadSadPortrait),
                "Dad" => Face(dadExpressions, expression, DadPortrait),
                "Grandma" => Face(grandmaExpressions, expression, GrandmaPortrait),
                "Grandpa" => GrandpaPortrait,
                "Uncle James" => UnclePortrait,
                "Aunt" => AuntPortrait,
                _ => null
            };
            if (portraitOverride) face=portraitOverride;
            HUD.Dialogue(speaker, line, face);
            if (qa && (face == null || !HUD.HasPortrait))
                throw new InvalidOperationException("Dialogue portrait missing for " + speaker);
            if (qa && qaPicture != null) yield return Capture(qaPicture);
            if (qa) yield return new WaitForSeconds(.10f);
            else yield return new WaitUntil(() => read);
            HUD.HideDialogue();
        }

        WaitForSeconds Delay(float time) => new WaitForSeconds(qa ? Mathf.Min(.2f, time) : time);

        IEnumerator Interact(TargetId target)
        {
            if (target >= TargetId.WiltedGrave && target <= TargetId.PebbleGrave)
            {
                string[] descriptions = {"The petals are all curled up. Someone tied the stems together.", "I can only read half the name. The rest is under the moss.",
                    "It smells like the leaves Grandma rubbed between her fingers.", "Three stones in a row. One’s just a little crooked."};
                int index = target - TargetId.WiltedGrave;
                yield return Say("Grace", descriptions[index]);
                if (story.VisitOldGrave(index) && story.Stage == StoryStage.Farewell)
                    yield return MomHeadstoneReminder();
                Enable(); yield break;
            }
            switch (target)
            {
                case TargetId.Grave:
                    HUD.Picture(Gravestone);
                    if (story.Stage == StoryStage.Farewell)
                    {
                        yield return Say("Grace", "Eleanor Vance. I can read it without Mom.");
                        yield return Say("Grace", "Is that her? Her hair looks different.", expression: Expression.Surprise);
                        yield return Delay(.65f);
                        yield return Say("Grace", "She knew my name then.", expression: Expression.Quiet);
                        yield return Delay(.85f);
                        HUD.Picture(null);
                        Story41Log.Data.act1_inspected_grave=true;
                        story.Stage = StoryStage.FindDad;
                        room.Dad.SetCrying(true);
                        if (qa) yield return Capture("01f-dad-after-headstone");
                    }
                    else yield return Say("Grace", "She is home now.");
                    break;
                case TargetId.WhiteFlowers:
                    Story41Log.Data.act1_inspected_flowers=true;
                    yield return Say("Grace", "Those grew by Grandma’s door. The ones with the little yellow middles.", "01d-flowers-dialogue");
                    yield return Say("Grace", "She said they made her sneeze. I can’t remember when she stopped saying that.", expression: Expression.Concern);
                    break;
                case TargetId.Gate:
                    gateCalls++;
                    if (story.Stage == StoryStage.Farewell)
                        yield return Say("Mom  ·  By the path", "Gracie, go see Grandma’s headstone. Look for the white flowers on the right.");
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
                        Song(music, null);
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
                    if (story.Stage != StoryStage.FindDad)
                        yield return Say("Dad", story.Stage == StoryStage.Farewell ? "There you are. See those flowers? Auntie brought them for Grandma." : "I’m all right to stay here a minute.");
                    else { yield return Flashback(); yield break; }
                    break;
                case TargetId.Mom:
                    if (story.Stage == StoryStage.Farewell)
                    {
                        yield return Say("Grace", "Mom? Where’s Grandma now? I mean… where did she go?", expression: Expression.Tense);
                        yield return Say("Mom", "I don’t know, sweetheart.", expression: Expression.Grief);
                        yield return Say("Mom", "Come find me if you want to talk, all right? I’ll be here.", "01e-facing");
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
                    yield return IntoBedroom();
                    yield break;
                case TargetId.Ribbon:
                    story.Ribbon = true;
                    if (nearby && nearby.Id == target && nearby.ConditionalArt) nearby.ConditionalArt.enabled = false;
                    yield return Say("Grace", "A blue ribbon. Grandma could tie a bow with one hand while she held my hair with the other.");
                    break;
                case TargetId.Puddle:
                    HUD.Picture(PuddleReflection);
                    yield return Say("Grace", "I can see the flowers in the water. Then a drop lands and they’re gone.", "01g-puddle-reflection");
                    break;
                case TargetId.Photo:
                    story.Photo = true;
                    yield return Say("Grace", "That’s the picture from the box. My knees were all muddy that day.");
                    break;
                case TargetId.Uncle:
                    yield return Say("Uncle James", "She kept an extra tie in the hall for me. I never remembered to bring one.");
                    break;
                case TargetId.Aunt:
                    yield return Say("Aunt", "I got those flowers from her garden. Remember how she let you pick them in the rain?");
                    break;
                case TargetId.Grandfather:
                    yield return Say("Grandpa", "I put the kettle on this morning and waited for her to start humming. Funny what you still expect to hear.");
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
                        TargetId.Birdbath => "There used to be sparrows here. Grandma and I tried to count them, but they wouldn’t sit still.",
                        TargetId.Plaque => "My sleeve’s wet where I touched the gate. Grandma brought me through here in the spring.",
                        TargetId.Register => "Grandma signed this page, too. Look, there’s her name again on the next one.",
                        TargetId.Note => "The rain took most of the words. I can still read ‘Still here.’",
                        TargetId.OldCross => "The stone looks very old, but those flowers are fresh.",
                        TargetId.Memorial => "I can’t make out the name. Someone still comes to leave flowers.",
                        TargetId.FamilyPlot => "They have the same last name, like me and Dad.",
                        TargetId.Blanket => "This is the blanket she’d put over my knees. It’s scratchy on this side.",
                        TargetId.Sewing => "It’s the same blue as the ribbon. She kept little bits of thread for when things tore.",
                        TargetId.Letters => "That one’s for Dad. She wrote, ‘The kettle’s on.’",
                        TargetId.Tea => room.Id == RoomId.Study ? "That little cup’s mine. She used to fill it with milk." : "Grandma’s cup. I wasn’t allowed to carry it when it was full.",
                        _ => "I remember this."
                    });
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
            float originalRain = ambience.volume;
            bool firstClick = false, secondClick = false, playing = false;
            for (float elapsed = 0; elapsed < duration; elapsed += Time.deltaTime)
            {
                float progress = elapsed / duration;
                HUD.WindMusicBox(progress);
                ambience.volume = originalRain * (1 - .72f * Mathf.SmoothStep(0, 1, progress));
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
                    Song(music, BoxMusic);
                }
                yield return null;
            }
            HUD.WindMusicBox(1);
            if (!playing) Song(music, BoxMusic);
            yield return Delay(.45f);
            // The room transition swaps the rain loop while the screen is dark.
            ambience.Stop();
            ambience.volume = originalRain;
        }

        IEnumerator ChangeRoom(RoomId id, bool returnDoor = false, Sprite firstPicture = null)
        {
            yield return Fade(0, 1);
            HUD.Picture(null);
            Enter(id, returnDoor);
            if(id==RoomId.Cemetery && returnDoor && story.Stage==StoryStage.OpenParcel)
            {
                Grace.Place(TargetInRoom(TargetId.Dad).Approach);
                FaceSpeaker(TargetInRoom(TargetId.Dad));
            }
            HUD.Picture(firstPicture);
            yield return Fade(1, 0);
            if (qa && id == RoomId.Flashback)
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
                Grace.Place(entry);
                yield return Capture("02-flashback");
                Debug.Log("REMEMBER_FLASHBACK_HEARTH_PASS: first flashback front and side collision verified.");
            }
        }

        IEnumerator WalkActor(ActorView actor, Vector2 end)
        {
            if (actor == room.Dad) FatherGait.Attach(actor.Renderer);
            while (Vector2.Distance(actor.transform.position, end) > .004f)
            {
                Vector2 prior = actor.transform.position;
                actor.transform.position = Vector2.MoveTowards(prior, end, (qa ? 9f : 1.4f) * Time.deltaTime);
                actor.Pose((Vector2)actor.transform.position - prior, false, false, Time.deltaTime);
                yield return null;
            }
            actor.Pose(Vector2.zero, false, false, 0);
        }

        ActorView flashMom;
        readonly Sprite[,] momSteps=new Sprite[2,4];
        readonly Sprite[] reactionFaces=new Sprite[2], reactionBodies=new Sprite[2];
        float momDistance;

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

        void MoveMom(Vector2 next,int row)
        {
            var delta=next-(Vector2)flashMom.transform.position;
            momDistance+=delta.magnitude;
            flashMom.transform.position=next;
            // Each drawing covers a quarter stride. Keep the sole planted as speed changes.
            int frame=Mathf.FloorToInt(momDistance/.28f)%4;
            if(Mathf.Abs(delta.x)>.001f)
                flashMom.Renderer.flipX=row==0 ? delta.x>0 : delta.x<0;
            flashMom.Renderer.sprite=momSteps[row,frame];
            flashMom.Renderer.sortingOrder=ActorView.Depth(next.y);
        }

        IEnumerator ApproachGrace()
        {
            Vector2 start=new Vector2(5.98f,.76f);
            Vector2 end=Grace.Body.position+new Vector2(.65f,-.14f);
            Vector2 bend=new Vector2(6.1f,(start.y+end.y)*.5f);
            flashMom.transform.position=start;
            momDistance=0;
            flashMom.gameObject.SetActive(true);
            for(float time=0;time<1;)
            {
                time=Mathf.Min(1,time+Time.deltaTime/Mathf.Max(2.6f,Vector2.Distance(start,end)/1.45f));
                float t=Mathf.SmoothStep(0,1,time);
                MoveMom(Vector2.Lerp(Vector2.Lerp(start,bend,t),Vector2.Lerp(bend,end,t),t),0);
                yield return null;
            }
            flashMom.Renderer.flipX=false;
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
                float ppu=h*source.Idle[0].pixelsPerUnit/source.Idle[0].rect.height;
                for(int d=0;d<2;d++)
                    for(int f=0;f<4;f++)
                        momSteps[d,f]=Sprite.Create(sheet,new Rect(f*w,(1-d)*h,w,h),new Vector2(.5f,0),ppu,0,SpriteMeshType.FullRect);
                flashMom.Renderer=flashMom.gameObject.AddComponent<SpriteRenderer>();
                flashMom.transform.localScale=source.transform.lossyScale;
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
            var graceStart=Grace.Body.position;
            var momStart=(Vector2)flashMom.transform.position;
            var momEnd=new Vector2(6.16f,1.28f);
            var graceEnd=new Vector2(5.67f,1.56f);
            float duration=Mathf.Max(2.7f,Vector2.Distance(momStart,momEnd)/1.32f);
            momDistance=0;
            for(float time=0;time<duration+.28f;time+=Time.deltaTime)
            {
                float lead=Mathf.SmoothStep(0,1,time/duration);
                float follow=Mathf.SmoothStep(0,1,(time-.28f)/duration);
                MoveMom(Vector2.Lerp(momStart,momEnd,lead),1);
                Grace.MoveScripted(Vector2.Lerp(graceStart,graceEnd,follow));
                yield return null;
            }
            MoveMom(momEnd,1);
            Grace.MoveScripted(graceEnd);
            if(qa && Vector2.Distance(graceStart,Grace.Body.position)<1.4f)
                throw new InvalidOperationException("Grace could not walk out with Mom.");
            flashMom.Renderer.flipX=false;
            flashMom.Look(Vector2.down);
        }

        IEnumerator ReceiveGrandmasBox()
        {
            FaceSpeaker(TargetInRoom(TargetId.Dad));
            yield return Say("Dad","Your grandma left this for you, Gracie. Both hands, love. It’s a little heavy.",expression:Expression.Warm);
            yield return PhotoCloseup("HandoffV1","Grace","It’s heavier than it looks. That’s my name on the front.");
            story.ParcelOpened=true;Story41Log.Data.act1_received_box=true;
            yield return Say("Dad","She wrote that G herself. Tuck the box under your coat. Let’s go home.",expression:Expression.Quiet);
            yield return IntoBedroom();
        }

        IEnumerator IntoBedroom()
        {
            Story41Log.Phase("01c_Bedroom");
            yield return Fade(0, 1);
            HUD.Picture(WalkHomeInRain);
            ambience.volume = .18f;
            yield return Fade(1, 0);
            if (qa && (!WalkHomeInRain || !HUD.ShowsPicture(WalkHomeInRain)))
                throw new InvalidOperationException("The walk home illustration did not open.");
            yield return Say("Grace", "Later, Mom and I walked home under her umbrella.", "05a-walk-home", Expression.Quiet);
            yield return Fade(0, 1);
            HUD.Picture(null);
            HUD.ChapterCard(true);
            yield return Fade(1, 0);
            if (qa) yield return Capture("05b-act-two-bridge", 200);
            yield return Delay(1.8f);
            yield return Fade(0, 1);
            if (qa)
            {
                if (!Application.CanStreamedLevelBeLoaded("Kitchen"))
                    throw new InvalidOperationException("The Act II bedroom scene is unavailable.");
                Debug.Log("REMEMBER_ACT_II_BRIDGE_PASS: leave the empty memory and open Act II at home.");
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
            if(!albumOnly)
            {
                yield return Say("Grace", "Dad?", "02a-grace-talk", Expression.Concern);
                yield return Delay(.8f);
                yield return Say("Grace", "Dad.", expression: Expression.Concern);
                yield return Say("Dad", "Hey, Gracie. Just give me a second.", "02a-dad-portrait");
                yield return Say("Grace", "Are you crying?");
                yield return Delay(.55f);
                yield return Say("Dad", "Yeah. I miss her.", expression: Expression.Grief);
                yield return Delay(.7f);
                yield return Say("Grace", "I remember another evening at Grandma's house.", expression: Expression.Quiet);
            }
            var first=MemoryPrint(MemoryPhotos.Names[0]);
            yield return ChangeRoom(RoomId.Flashback,firstPicture:first);
            room.Door.sprite=room.ClosedDoor;
            Grace.Place(new Vector2(5.12f,4.87f));
            room.Grandma.transform.position=new Vector2(5.94f,5.04f);
            room.Grandma.Look(Grace.Body.position-(Vector2)room.Grandma.transform.position);
            Grace.LookAt(room.Grandma.transform.position);
            room.Dad.transform.position=new Vector2(7.2f,5.12f);
            if(qa && !HUD.ShowsPicture(first))throw new InvalidOperationException("The album must open on a photograph.");
            yield return Say("Grandma","Look at your dad’s boots. He told me the dog made those muddy prints on my skirt.",expression:Expression.Warm);
            yield return Say("Grace","A dog in boots? Dad needs a better story.",expression:Expression.Warm);
            HUD.Picture(null);Destroy(first);
            yield return PhotoCloseup(MemoryPhotos.Names[2],"Grandma","And here’s my little baker. You got flour on my nose on purpose.",Expression.Warm);
            yield return PhotoCloseup(MemoryPhotos.Names[1],"Grace","There’s your bench! Can we sit there again?",Expression.Warm);
            yield return Say("Grandma","The pear tree used to lean right across that bench. I could reach it from the back step.",expression:Expression.Warm);
            room.Grandma.Look(Vector2.up);
            yield return Delay(.85f);
            yield return Say("Grandma","Where’s the back step, love? Mum will be waiting for me. It’s nearly dark.",expression:Expression.Concern);
            yield return Say("Grace","I can stay with you, Grandma.",expression:Expression.Concern);
            yield return Say("Grandma","I’d better go home.",expression:Expression.Quiet);
            yield return PhotoCloseup("Fist41","Grace","She takes all three pictures with her. The corner of the bench one sticks out between her fingers.");
            Vector2 threshold = room.Door.transform.position;
            // Leave room for the whole sprite to stand on the floor in front of the door.
            Vector2 grandmaMark = threshold + new Vector2(-.29f, -.71f);
            Vector2 dadMark = threshold + new Vector2(.41f, -.71f);
            yield return WalkActor(room.Grandma, grandmaMark);
            room.Door.sprite = room.OpenDoor;
            doorOpened = true;
            if (Hinge) effects.PlayOneShot(Hinge);
            yield return Say("Dad", "Mum! Get back from the door. I told you to stay inside!", expression: Expression.Concern);
            yield return WalkActor(room.Dad, dadMark);
            room.Dad.Face(Vector2.up);
            if (qa) yield return Capture("02b-door");
            if (Latch) effects.PlayOneShot(Latch);
            room.Door.sprite = room.ClosedDoor;
            Vector2 grandmaFeet = room.Grandma.transform.position;
            Vector2 dadFeet = room.Dad.transform.position;
            doorClosedBeside = Mathf.Abs(grandmaFeet.y - dadFeet.y) < .05f &&
                grandmaFeet.y <= threshold.y - .65f && dadFeet.x - grandmaFeet.x > .64f &&
                dadFeet.x > threshold.x && grandmaFeet.x < threshold.x;
            LoadDoorReactions();
            room.Grandma.Look(Vector2.down);
            room.Grandma.Renderer.sprite=reactionBodies[0];
            var falling=StartCoroutine(SpillPictures());
            yield return Say("Grandma","Oh!", "02e-startled",portraitOverride:reactionFaces[0]);
            yield return falling;
            room.Grandma.Renderer.sprite=reactionBodies[1];
            yield return Delay(.78f);
            yield return Say("Grandma","I want to go home.","02f-looking-for-home",portraitOverride:reactionFaces[1]);
            yield return Delay(.6f);
            yield return Say("Grandma","I want to go home. I want to go home.",portraitOverride:reactionFaces[1]);
            room.Dad.Look(room.Grandma.transform.position-room.Dad.transform.position);
            yield return Say("Dad","Mum, you ARE home! What else am I supposed to say?",expression:Expression.Tense);
            if(qa)Debug.Log("FAMILY_ESCORT_APPROACH");
            yield return ApproachGrace();
            yield return Say("Mom","Gracie. Here’s my hand. Come with me, sweetheart.",expression:Expression.Warm);
            if(qa)Debug.Log("FAMILY_ESCORT_LEAVE");
            yield return LeaveWithMom();
            Story41Log.Data.act1_flashback_done=true;
            story.Stage=StoryStage.OpenParcel;
            yield return ChangeRoom(RoomId.Cemetery,true);
            ClearPrints();
            if(qa)
            {
                if(!doorOpened || !doorClosedBeside)throw new InvalidOperationException("Dad missed the door beside Grandma.");
                Debug.Log("REMEMBER_SMOKE_PASS: photos fall, Mom escorts Grace, Dad gives her the box directly.");
            }
            yield return ReceiveGrandmasBox();
        }

        void Pause()
        {
            Grace.CanMove = false; menuSave = false;
            HUD.Menu("Paused", Objective(), new[] {"Resume", "Inventory", "Save Game", "Load Game", "Return to Title"},
                choice =>
                {
                    if (choice == 0) CloseMenu();
                    if (choice == 1) Inventory();
                    if (choice == 2) Save();
                    if (choice == 3) Load();
                    if (choice == 4) Title();
                }, choice => choice != 3 || Act1Story.TryRead(saveFile, out _));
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
                items.Add(("Grandma’s letter", OpenParcel));
            }
            if (story.Ribbon) items.Add(("Blue ribbon", Art(TargetId.Ribbon)));
            if (story.Photo) items.Add(("Family photograph", Art(TargetId.Photo)));
            if (story.Book && !story.Shelved) items.Add(("Blue storybook", Art(TargetId.Book)));
            HUD.Inventory(items, () => { if (fromPause) Pause(); else CloseMenu(); });
        }
        void Save()
        {
            story.Feet = Grace.Body.position;
            story.CemeteryLayout = 2;
            string result;
            try { story.Save(saveFile); if(!qa){ PlayerPrefs.SetInt("RememberMe.v41.resume",0);PlayerPrefs.Save(); } result = "Your place and keepsakes were saved."; }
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
            story = saved; atTitle = false;
            if(story.Stage==StoryStage.FindMom) story.Stage=StoryStage.OpenParcel;
            HUD.HideMenu();
            if (story.Room == RoomId.Study && story.Stage == StoryStage.FindStudy)
                story.Stage = StoryStage.ExploreMemory;
            bool cemeteryMoved = story.Room == RoomId.Cemetery && story.CemeteryLayout < 2;
            Enter(story.Room, cemeteryMoved && story.Stage >= StoryStage.FindMom, cemeteryMoved ? null : story.Feet);
            Enable();
        }
        void CloseMenu()
        {
            if (menuSave) { Pause(); return; }
            HUD.HideMenu(); Grace.CanMove = true;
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
        IEnumerator Smoke()
        {
            yield return null;
            HUD.VerifyFocus(0);
            yield return Capture("00-title");
            HUD.SubmitForVerification();
            if (atTitle) throw new InvalidOperationException("New Game did not start the cemetery directly.");
            yield return new WaitUntil(() => !busy && !atTitle);
            if (!WorldCamera.orthographic || Rooms.Length != 4) { Application.Quit(2); yield break; }
            Inventory(false); HUD.VerifyInventory(0); CloseMenu();
            Debug.Log("EMPTY_START_INVENTORY_PASS");
            yield return Capture("01-cemetery");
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
            Title(); Load();
            if(story.Stage!=StoryStage.FindDad || Vector2.Distance(savedPosition,Grace.Body.position)>.02f)
                throw new InvalidOperationException("Cemetery save did not restore the conversation with Dad.");
            yield return TestAction(TargetId.Dad);
        }

        static IEnumerator MotionFrames(int count = 12)
        {
            yield return null;
            for (int i = 0; i < count; i++) yield return new WaitForFixedUpdate();
            yield return new WaitForEndOfFrame();
        }
        IEnumerator Capture(string name, int minimumLit = 1500)
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            yield return null;
#else
            string location = Path.Combine(Application.dataPath, "..", "..", "..", "QA");
            Directory.CreateDirectory(location);
            var target = RenderTexture.GetTemporary(Screen.width, Screen.height, 24, RenderTextureFormat.ARGB32);
            var prior = RenderTexture.active;
            var texture = new Texture2D(target.width, target.height, TextureFormat.RGB24, false);
            HUD.PrepareCapture(WorldCamera);
            yield return null;
            try
            {
                RenderPipeline.SubmitRenderRequest(WorldCamera, new UniversalRenderPipeline.SingleCameraRequest { destination = target });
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
