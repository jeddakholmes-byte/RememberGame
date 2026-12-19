using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using Expression = RememberMe.Act1Game.Expression;

namespace RememberMe
{
    public sealed partial class KitchenPrototype : MonoBehaviour
    {
        const float Width = 1152f;
        const float Height = 864f;
        const float Ppu = 134f;

        enum Room { Kitchen, Hall, Parlor, Bedroom, Compass, Study, Garden, DeepRoom, Foyer, Dining, Court, Porch, GrandmaBedroom }
        enum Chapter { Bedroom, MeetGrandma, Ingredients, Cards, Baking, Tray, FirstCollapse, FindDoor, ReturnForGrandma, Escort, Ending, Finished }
        enum Door { Clock, Curtains, Water }
        enum Reach { Fixture, Object, Character, Threshold, DoorEnd, Spot }
        const int FlourBit = 1, ButterBit = 2, EggsBit = 4, SugarBit = 8;
        const int AllIngredients = FlourBit | ButterBit | EggsBit | SugarBit;
        const int AllCards = 7;
        const int MixSteps = 4, DoughPieces = 3;

        [Serializable] sealed class RoomCatalog { public RoomArt[] rooms; }
        [Serializable] sealed class RoomArt { public string art; public float top; public Rect[] furniture; }

        sealed class Actor
        {
            public ActorView View;
            public SpriteRenderer Renderer => View.Renderer;
            public Vector2 Feet;

        }

        sealed class Target
        {
            public readonly Vector2 Feet;
            public readonly string Label;
            public readonly Action Use;
            public readonly Reach Kind;
            public readonly Func<bool> Available;
            public Target(float x, float y, string label, Action use, Reach kind = Reach.Fixture, Func<bool> available = null)
            {
                Feet = new Vector2(x, y);
                Label = label;
                Use = use;
                Kind = kind;
                Available = available;
            }
        }

        RoomCatalog catalog;
        Room currentRoom;
        Chapter chapter;
        Camera view;
        SpriteRenderer backdrop;
        Material roomMaterial;
        [SerializeField] Sprite[] graceIdle, graceWalk, graceDiagonal, graceRun, graceCrouch;
        [SerializeField] Sprite[] grandmaIdle, grandmaWalk;
        GraceMotor motor;
        Vector3 indoorGraceScale, indoorGrandmaScale;
        GameObject obstacles;
        Collider2D grandmaFeet;
        Collider2D keepsakeCollider;
        Rect doorwayPassage;
        AudioSource footsteps;
        int lastStep = -1, lastGrandmaStep = -1, lastDadStep = -1;
        Actor grace;
        Actor grandma;
        CrossfadeAudio music;
        AudioSource sound;
        Sprite[] graceFaces, grandmaFaces, momFaces;
        Expression mood;
        Texture2D photo, livingRoomPhoto;
        readonly Texture2D[] cardArt = new Texture2D[3];
        readonly SpriteRenderer[] counterCards = new SpriteRenderer[3];
        int visibleCard = -1;
        bool showingFamilyPhoto, waterSpace;
        Door? shownDoor;
        [SerializeField] Font typeface;
        [SerializeField] Sprite recipeTable, shadow;
        Act1HUD hud;
        SpriteRenderer table, tableShadow, bed, keepsake, familyFrame;
        float grandmaPace;
        float grandmaStride;
        Vector2 grandmaHeading = Vector2.down;
        Action whenGrandmaArrives;
        Target grandmaTarget;
        int choiceFrame;
        Vector2 cameraVelocity;
        readonly Queue<Vector2> trail = new Queue<Vector2>();
        Vector2 lastTrailPoint;

        Target[] targets;
        readonly DialogueReplay dialogueReplay = new();
        int replayAnswer = -1;
        SpokenLine activeDialogue;
        AudioSource familyVoice;
        bool resumingChapter;
        Target nearby;
        string speaker;
        string[] lines;
        Action afterDialogue;
        int line;
        float beatTime;
        Action afterBeat;
        Action<float> duringBeat;
        float beatDuration;
        bool realTimeBeat;
        bool flourSetOut;
        float memoryFade;
        bool WaitingForBeat => afterBeat != null;
        int anchors; // Objects Grace has recognised on the return trip.
        bool showingFreshCookies, largestServed, sugarClueFound;
        float trayFocus;
        bool looped;
        bool showPhoto, showingNote;
        float decay, handCue, clockTime, doorFlicker;
        float endingTime, transition;
        int wrongDoors, inspectedDoors, mixCount, shapedCount, shapedSlots;
        float bedroomArrival;
        bool mixing, shaping, serving;

        void Awake()
        {
            catalog = JsonUtility.FromJson<RoomCatalog>(Resources.Load<TextAsset>("KitchenChapter/Data/Rooms").text);
            view = new GameObject("Story camera").AddComponent<Camera>();
            view.gameObject.AddComponent<AudioListener>();
            view.orthographic = true;
            view.orthographicSize = Height / Ppu / 2f;
            view.transform.position = new Vector3(Width / Ppu / 2f, -Height / Ppu / 2f, -10f);
            view.clearFlags = CameraClearFlags.SolidColor;
            view.backgroundColor = new Color(.041f, .045f, .058f);
            view.rect = new Rect(0, 0, 1, 1);
            backdrop = new GameObject("Room illustration").AddComponent<SpriteRenderer>();
            roomMaterial = new Material(Resources.Load<Shader>("KitchenChapter/Art/MemoryWash"));
            backdrop.sharedMaterial = roomMaterial;
            backdrop.transform.position = new Vector3(0, -Height / Ppu, 0);
            hud = gameObject.AddComponent<Act1HUD>();
            hud.BrowserTypeface = typeface;
            hud.Initialize();
            table = Prop("Family recipe table", recipeTable, new Vector2(355,534), 193,121);
            tableShadow = Prop("Table contact shadow",shadow,new Vector2(355,545),206,34);
            tableShadow.sortingOrder = 1;
            graceFaces = Act1Game.LoadGraceExpressions();
            grandmaFaces = Act1Game.LoadGrandmaExpressions();
            momFaces = Act1Game.LoadMomExpressions();
            grace = CreateActor("Grace", graceIdle, graceWalk, RoomLayout59.GraceHeight/Ppu);
            grace.View.WalkDiagonal = graceDiagonal;
            grace.View.Run = graceRun;
            grace.View.Crouch = graceCrouch;
            motor = grace.View.gameObject.AddComponent<GraceMotor>();
            motor.View = grace.View;
            motor.Body = motor.GetComponent<Rigidbody2D>();
            motor.Body.bodyType = RigidbodyType2D.Kinematic;
            motor.Body.interpolation = RigidbodyInterpolation2D.Interpolate;
            motor.Body.gravityScale = 0;
            motor.Feet = motor.GetComponent<CircleCollider2D>();
            motor.Feet.radius = RoomLayout59.FootRadius / Ppu / motor.transform.localScale.x;
            motor.Feet.offset = Vector2.zero;
            indoorGraceScale=grace.View.transform.localScale;
            grandma = CreateActor("Grandma", grandmaIdle, grandmaWalk, RoomLayout59.GrandmaHeight/Ppu);
            indoorGrandmaScale=grandma.View.transform.localScale;
            grandma.View.UseGrandmaWalk();
            var figure = new GameObject("Grandma figure");
            figure.transform.SetParent(grandma.View.transform,false);
            figure.AddComponent<GrandmaFigure>().Bind(grandma.View);
            grandma.View.gameObject.layer = 9;
            var grandmaCollider = grandma.View.gameObject.AddComponent<CircleCollider2D>();
            grandmaCollider.radius = .12f / grandma.View.transform.localScale.x;
            grandmaCollider.offset = Vector2.zero;
            grandmaFeet = grandmaCollider;
            var grandmaBody = grandma.View.gameObject.AddComponent<Rigidbody2D>();
            grandmaBody.bodyType = RigidbodyType2D.Kinematic;
            grandmaBody.gravityScale = 0;
            var feetShade = Prop("Grandma contact shadow", shadow, Vector2.zero, 47,13);
            feetShade.transform.SetParent(grandma.View.transform, true);
            feetShade.transform.localPosition = new Vector3(0,-.015f,0);
            feetShade.sortingOrder = 2;
            grandmaShadow = feetShade;
            footsteps = gameObject.AddComponent<AudioSource>();
            footsteps.volume = .55f;
            AudioPreferences.Register(footsteps);
            motor.Footfall += PlayWoodStep;
            music = new CrossfadeAudio(gameObject, .32f);
            sound = gameObject.AddComponent<AudioSource>();
            AudioPreferences.Register(sound);
            bed = RoomProp("Grace’s bed", "Bed", new Vector2(300, 489), 177, 242);
            parentsBed = RoomProp("Parents’ double bed", "Bed", new Vector2(274, 499), 225, 244);
            keepsake = RoomProp("Keepsake box", "Parcel", new Vector2(411, 484), 43, 34);
            familyFrame = RoomProp("Young Dad beside the blue curtains", "LivingRoomPhoto", new Vector2(530, 154), 77, 46);
            photo = LoadTexture("Photograph");
            livingRoomPhoto = LoadTexture("LivingRoomPhoto");
            for (int i = 0; i < cardArt.Length; i++) cardArt[i] = LoadTexture("Card" + i);
            counterCards[0] = RoomProp("Picture card beside the bowl", "Card0", new Vector2(677, 324), 40, 40);
            counterCards[1] = RoomProp("Picture card on the baking counter", "Card1", new Vector2(460, 324), 40, 40);
            counterCards[2] = RoomProp("Picture card on the refrigerator", "Card2", new Vector2(775, 313), 40, 40);
            kitchenArt = Resources.Load<Texture2D>("KitchenChapter/Art/Kitchen");
            cookieTray = new GameObject("Grandma’s enamel tray").AddComponent<SpriteRenderer>();
            enamel = new Material(Resources.Load<Shader>("KitchenChapter/Art/EnamelTray"));
            var white = Texture2D.whiteTexture;
            trayQuad = Sprite.Create(white, new Rect(0,0,white.width,white.height),new Vector2(.5f,.5f),white.width,0,SpriteMeshType.FullRect);
            cookieTray.sprite = trayQuad;
            cookieTray.sharedMaterial = enamel;
            platedCookie = new GameObject("Star Biscuit on Dad’s desk").AddComponent<SpriteRenderer>();
            platedCookie.sprite = trayQuad;
            plateMaterial = new Material(enamel);
            plateMaterial.SetFloat("_SingleCookie", 1);
            InitializeRoomLayers();
            platedCookie.transform.position = World(new Vector2(754, 291));
            platedCookie.transform.localScale = new Vector3(.33f, .21f, 1);
            platedCookie.sortingOrder = 4;
            Restart();
            cemeteryItems = OnArrival;
            OnArrival = null;
            var preview = Story41Link.TakePreview();
            chapterPreview = !string.IsNullOrEmpty(preview);
            if (RestoreOnStart != null)
            {
                string data = RestoreOnStart;
                RestoreOnStart = null;
                bedroomArrival = 0;
                hud.Fade(0);
                var transfer = Act1Game.TransferSlot;
                Act1Game.TransferSlot = null;
                if (transfer != null) DialogueJournal.Restore(transfer.history);
                RestoreChapterDialogue(data,transfer?.dialogue);
            }
            else if (preview == "bakery")
            {
                StartBakeryPreview();
                if (CafeQaFlag("bakery-menu-check")) StartCoroutine(VerifyBakeryPreview64());
                return;
            }
            else if(preview == "passages"){
                bedroomArrival=0;hud.Fade(0);chapter=Chapter.Ingredients;storyDemo.cakeDelivered=true;
                BeginHouseMaze();
            }
            else if (preview == "pantry")
            {
                bedroomArrival=0;hud.Fade(0);chapter=Chapter.Ingredients;storyDemo.step=Beat.Lids;
                Travel(Room.Kitchen,351,559);OpenLids();
            }
            else if (preview == "reunion")
            {
                bedroomArrival=0;hud.Fade(0);
                EnterKitchenMemory();
                RecognizeGrandma();
            }
            else if (preview == "bake" || preview == "choices")
            {
                bedroomArrival=0; hud.Fade(0); chapter=Chapter.Ingredients;
                storyDemo.matched=3; storyDemo.step=Beat.Cooperate;
                Travel(Room.Kitchen,570,441);
                grace.View.Look(World(grandma.Feet-grace.Feet));
                if (preview == "choices") KitchenChoice();
                else { storyDemo.firstChoice = "coop"; BakeTogether(); }
            }
            else if (preview == "maze"){bedroomArrival=0;hud.Fade(0);chapter=Chapter.Ingredients;storyDemo.matched=3;storyDemo.step=Beat.Cookies;Travel(Room.Kitchen,576,765);PlayBakingMusic();}
            else if (preview == "chase")
            {
                bedroomArrival=0; hud.Fade(0); chapter=Chapter.Ingredients;
                // Direct entry bypasses BeginHouseMaze, which establishes the storm lighting.
                storyDemo.cakeDelivered=true;
                storyDemo.shortHouse=true;
                StartChase(Room.Parlor);
            }
            else if (preview == "garden") StartGardenPreview();
#if !UNITY_WEBGL || UNITY_EDITOR
            if (BeginSlotCheck63()) return;
            if (GameSaveSlots.IsVerification() && Array.IndexOf(Environment.GetCommandLineArgs(), "-cafe-soundtrack") >= 0)
            {
                StartCoroutine(CheckCafeSoundtrack63());
                return;
            }
#else
            if (GameSaveSlots.IsVerification() && Application.absoluteURL.EndsWith("#reopen", StringComparison.Ordinal))
            {
                if (storyDemo.step != Beat.End || storyDemo.cafe == null || string.IsNullOrEmpty(storyDemo.endingChoice) ||
                    choices == null || choices[0] != "Return to title")
                    throw new InvalidOperationException("The saved café ending did not restore from the title screen.");
                Debug.Log("V63_WEB_CAFE_SLOT_REOPENED: " + storyDemo.endingChoice);
                return;
            }
#endif
            StartPlaythroughIfRequested();
        }

        static Texture2D LoadTexture(string name)
        {
            var texture = RoomLayout59.Ground(name);
            if(!texture) texture = Resources.Load<Texture2D>("KitchenChapter/Art/" + name);
            if(!texture)texture=Story41Art.Load(name);
            texture.filterMode = FilterMode.Bilinear;
            texture.wrapMode = TextureWrapMode.Clamp;
            return texture;
        }

        static Actor CreateActor(string name, Sprite[] idle, Sprite[] walk, float height)
        {
            var obj = new GameObject(name);
            var actor = obj.AddComponent<ActorView>();
            actor.Renderer = obj.AddComponent<SpriteRenderer>();
            actor.Idle = idle;
            actor.Walk = walk;
            actor.transform.localScale *= height / idle[0].bounds.size.y;
            actor.Look(Vector2.down);
            return new Actor {View = actor};
        }

        static Vector2 World(Vector2 feet) => new Vector2(feet.x, -feet.y) / Ppu;

        void PlayWoodStep()
        {
            float level = motor.Crouched ? .154f : motor.Running ? .56f : .44f;
            SceneSounds.Step(footsteps, Outdoors, ref lastStep, ListenForStep() * level);
        }

        bool Outdoors => currentRoom == Room.Garden || currentRoom == Room.Court;
        float closeDoorAt;
        void PlayDadStep(bool sprint) => SceneSounds.Step(footsteps, Outdoors, ref lastDadStep, sprint ? .78f : .53f);
        void PlayDoor(bool opening, float volume) => SceneSounds.Door(sound, opening, volume);

        SpriteRenderer grandmaShadow, parentsBed;
        SpriteRenderer cookieTray, platedCookie;
        Material enamel, plateMaterial;
        Sprite trayQuad;
        Texture2D kitchenArt;
        bool inspectJars, sortingCards, viewRecipe;
        int[] remainingCardIds = Array.Empty<int>();
        readonly List<int> recipeOrder = new List<int>(3);
        readonly List<Sprite> roomPropSprites = new List<Sprite>();
        int exitWaypoint;
        readonly Vector2[] coatRoute = {new Vector2(508,503), new Vector2(418,380), new Vector2(371,244), new Vector2(319,246)};

        void OnDestroy()
        {
            if (dadHallLight) Destroy(dadHallLight);
            if (trayQuad) Destroy(trayQuad);
            if (enamel) Destroy(enamel);
            if (doughMaterial) Destroy(doughMaterial);
            if (cakeIcon){Destroy(cakeIcon.texture);Destroy(cakeIcon);}
            if (plateMaterial) Destroy(plateMaterial);
            if (deskPlateMaterial) Destroy(deskPlateMaterial);
            if (housePropMaterial) Destroy(housePropMaterial);
            if (glazedDoorMaterial) Destroy(glazedDoorMaterial);
            Story41Link.HideReviewMap(false);
            if (passagePaint) Destroy(passagePaint);
            if (passageGrid) Destroy(passageGrid);
            if (memoryMap65) Destroy(memoryMap65);
            if (roomMaterial) Destroy(roomMaterial);
            if (backdrop && backdrop.sprite) Destroy(backdrop.sprite);
            if (circle) Destroy(circle);
            foreach (var sprite in roomPropSprites) Destroy(sprite);
            foreach (var sheet in cafeTextures63.Values) if (sheet) Destroy(sheet);
        }


        SpriteRenderer Prop(string name, Sprite sprite, Vector2 feet, float width, float height)
        {
            var prop = new GameObject(name).AddComponent<SpriteRenderer>();
            prop.sprite = sprite;
            prop.transform.position = World(feet);
            prop.transform.localScale = new Vector3(width / (Ppu * sprite.bounds.size.x), height / (Ppu * sprite.bounds.size.y),1);
            prop.sortingOrder = ActorView.Depth(prop.transform.position.y);
            return prop;
        }

        SpriteRenderer RoomProp(string name, string art, Vector2 feet, float width, float height)
        {
            var texture = LoadTexture(art);
            var sprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height),
                new Vector2(.5f, 0), Ppu, 0, SpriteMeshType.FullRect);
            roomPropSprites.Add(sprite);
            return Prop(name, sprite, feet, width, height);
        }

        void Restart()
        {
            clockEchoPending = false;
            clockTick57 = 0;
            lastAutoBeat = null;
            CloseCafeWorkbench63();
            storyDemo = new StoryProgress();
            pursuitLead = 0;
            revealingDad=false; reunionFocus=0;
            HideLids();
            CloseDoorEcho();
            afterBeat = null;
            duringBeat = null;
            flourSetOut = false;
            memoryFade = 0;
            hud.Fade(0);
            beatTime = 0;
            chapter = Chapter.Bedroom;
            looped = showingFreshCookies = largestServed = sugarClueFound = false;
            trayFocus = handCue = clockTime = doorFlicker = 0;
            wrongDoors = anchors = ingredients = cards = baking = errors = inspectedDoors = mixCount = shapedCount = shapedSlots = 0;
            photoSeen = showPhoto = showingNote = showingFamilyPhoto = false;
            endingTime = decay = 0;
            exitWaypoint = 0;
            waterSpace = inspectJars = sortingCards = viewRecipe = mixing = shaping = serving = false;
            shownDoor = null;
            whenGrandmaArrives = null;
            visibleCard = -1;
            recipeOrder.Clear();
            choices = null;
            Story41Log.Phase("01c_Bedroom");
            music.Play(null,fade:2.5f);
            Enter(Room.Bedroom);
            bedroomArrival = .6f;
            hud.Fade(1f);
        }

        void Enter(Room room, Vector2? entry = null)
        {
            currentRoom = room;
            studyHintWait = room == Room.Study && storyDemo.shortHouse && storyDemo.step == Beat.Maze ? 12f : 0;
            Story41Link.HideReviewMap(storyDemo.step==Beat.Window || storyDemo.step==Beat.Maze || room==Room.Compass || (room==Room.DeepRoom && storyDemo.step==Beat.Lamp));
            view.backgroundColor=InPassages?new Color(.019f,.026f,.034f):new Color(.041f,.045f,.058f);
            backdrop.sharedMaterial=roomMaterial;
            roomMaterial.SetFloat("_IndependentRoom",RoomLayout59.Ground(catalog.rooms[(int)room].art ?? "") ? 1 : 0);
            backdrop.transform.position=World(new Vector2(0,Height));
            lastPassageShake=Vector2.zero;
            float figureScale=InPassages?1:RoomLayout59.FigureScale(room.ToString());
            grace.View.SetRoomScale(indoorGraceScale*figureScale);
            grandma.View.SetRoomScale(indoorGrandmaScale*figureScale);
            motor.Feet.radius=RoomLayout59.FootRadius/Ppu/grace.View.transform.localScale.x;
            transition = .45f;
            var art = room == Room.Garden ? GardenGround() : LoadTexture(catalog.rooms[(int)room].art);
            if (backdrop.sprite != null) Destroy(backdrop.sprite);
            backdrop.sprite = Sprite.Create(art, new Rect(0, 0, art.width, art.height),
                Vector2.zero, Ppu, 0, SpriteMeshType.FullRect);
            backdrop.transform.localScale = new Vector3(Width / art.width, Height / art.height, 1f);
            grace.Feet = entry ?? (room == Room.Kitchen ? new Vector2(585, 587) : new Vector2(576, 627));
            grandma.Feet = room == Room.Kitchen
                ? chapter == Chapter.Escort ? new Vector2(585, 627) :
                    chapter == Chapter.MeetGrandma ? KitchenGrandmaStation64 : new Vector2(625, 397)
                : room == Room.Hall ? new Vector2(576, 666) : new Vector2(542, 607);
            if(InPassages) EnterPassages(entry);
            motor.Place(World(grace.Feet));
            motor.View.Look(InPassages?Vector2.right:Vector2.up);
            grandma.View.transform.position = World(grandma.Feet);
            grandmaHeading = Vector2.down;
            grandma.View.Look(grandmaHeading);
            grandmaPace = 0;
            grandmaFeet.enabled = room == Room.Kitchen && chapter != Chapter.Escort;
            table.enabled = tableShadow.enabled = familyFrame.enabled = room == Room.Kitchen;
            bed.enabled = keepsake.enabled = room == Room.Bedroom;
            parentsBed.enabled = room == Room.Study;
            cameraVelocity = Vector2.zero;
            BuildObstacles();
            grandma.Renderer.enabled = (room == Room.Parlor && chapter >= Chapter.Ending) ||
                room == Room.Kitchen || (room == Room.Hall && chapter == Chapter.Escort);
            grandmaShadow.enabled = grandma.Renderer.enabled;
            trail.Clear();
            lastTrailPoint = grace.Feet;
            whenGrandmaArrives = null;
            FitView(true);
            targets = room == Room.Kitchen ? new[]
            {
                new Target(895, 339, "Blue serving tray", TakeTray),
                new Target(177, 339, "Flour cupboard", Flour, available: () => chapter >= Chapter.Ingredients),
                new Target(330, 339, "White jars", Jars, available: () => chapter >= Chapter.Ingredients),
                new Target(761, 339, "Refrigerator", Fridge, available: () => chapter >= Chapter.Ingredients),
                new Target(585, 339, "Recipe book", Recipe),
                new Target(677, 339, "Mixing bowl", Bowl),
                new Target(460, 339, "Baking counter", Counter),
                new Target(518, 339, "Family photograph", FamilyPhoto),
                new Target(975, 339, "Music box", MusicBox),
                grandmaTarget = new Target(625, 397, "Talk to Grandma", HelpGrandma, Reach.Character),
                new Target(576, 781, "Kitchen doorway", LeaveKitchen, Reach.Threshold)
            } : room == Room.Hall ? new[]
            {
                FrontDoor(317, "Inspect the left door", () => InspectDoor(Door.Clock)),
                FrontDoor(576, "Inspect the middle door", () => InspectDoor(Door.Curtains)),
                FrontDoor(836, "Inspect the right door", () => InspectDoor(Door.Water)),
                new Target(576, 781, "Back to the kitchen", () => Enter(Room.Kitchen), Reach.Threshold)
            } : room == Room.Bedroom ? new[] {new Target(411, 487, "Open the keepsake box", OpenBox, Reach.Object)} :
                room == Room.Parlor && chapter == Chapter.ReturnForGrandma
                ? new[] {new Target(576, 781, "Back to the hallway", () => Enter(Room.Hall, new Vector2(576, 410)), Reach.Threshold)}
                : Array.Empty<Target>();
            nearby = null;
            ConfigureStoryRoom();
            ConfigureGarden();
            BindRoomLayers();
            PaintRoomLayers();
            RecoverRoomFeet59();
        }

        void RecoverRoomFeet59()
        {
            if(InPassages)return;
            Physics2D.SyncTransforms();
            bool Clear(Vector2 p) => p.x>0 && p.x<Width && p.y>0 && p.y<Height &&
                !Physics2D.OverlapCircle(World(p),motor.Feet.bounds.extents.x,1<<8);
            if(Clear(grace.Feet))return;
            Vector2 original=new Vector2(Mathf.Clamp(grace.Feet.x,0,Width),Mathf.Clamp(grace.Feet.y,0,Height));
            // An old checkpoint can lie inside a newly separated prop. Use its nearest floor,
            // rather than keeping the player embedded or sending them to another room.
            for(float radius=8;radius<1440;radius+=8)
                for(int i=0;i<32;i++)
                {
                    float angle=i*Mathf.PI/16;
                    Vector2 point=original+radius*new Vector2(Mathf.Cos(angle),Mathf.Sin(angle));
                    if(!Clear(point))continue;
                    grace.Feet=point;motor.Place(World(point));FitView(true);return;
                }
            throw new InvalidOperationException("No clear floor for the saved position in "+currentRoom);
        }

        void Update()
        {
            TickMusicBox(Time.unscaledDeltaTime);
            TickStoryAudio57();
            float dt = Mathf.Min(Time.deltaTime, .05f);
            FitView();
            music.Tick(Time.unscaledDeltaTime);
            if (hud.TickDialogueTools(StoreChapterSlot, LoadChapterSlot, BakeryOpen,
                    () => { if (BakeryOpen) PaintBakery(); })) return;
            if (closeDoorAt > 0 && Time.unscaledTime >= closeDoorAt)
            {
                closeDoorAt = 0;
                PlayDoor(false, .27f);
            }
            if (bedroomArrival > 0)
            {
                bedroomArrival = Mathf.Max(0, bedroomArrival - dt);
                motor.CanMove = false;
                if (bedroomArrival == 0)
                {
                    hud.Fade(0);
                    transition = .45f;
                    // The Act II title card is intentionally silent; this line carries the cut.
                    Say("Grace", Expression.Quiet, new[] {"The box is damp underneath. I kept it under my coat all the way home."});
                }
                return;
            }
            transition = Mathf.Max(0, transition - dt);
            MaybeAutosaveChapter();
            handCue = Mathf.Max(0, handCue - dt);
            doorFlicker = Mathf.Max(0, doorFlicker - dt);
            if (chapter < Chapter.Cards) clockTime += dt;
            UpdateRoomMood(dt);
            bool cancel = Input.GetKeyDown(KeyCode.Escape) || routeCancel;
            bool simulatedConfirm = routeConfirm;
            bool confirm = StoryInput.ConfirmPressed || routeConfirm;
            routeCancel = routeConfirm = false;
            if (TickCredits66(cancel)) return;
            if (mazeListenCard66) mazeListenCard66.gameObject.SetActive(InPassages && CanExplore);
            if (mazeMapCard65 && (!InPassages || !CanExplore)) mazeMapCard65.gameObject.SetActive(false);
            if (WaitingForBeat)
            {
                motor.CanMove = false;
                motor.SetInput(Vector2.zero, false, false);
                // Discard clicks made during silence instead of carrying them into the next line.
                hud.TakeContinue();
                beatTime = Mathf.Max(0, beatTime - (realTimeBeat ? Time.unscaledDeltaTime : dt));
                duringBeat?.Invoke(1f - beatTime / beatDuration);
                if (beatTime == 0)
                {
                    var next = afterBeat;
                    afterBeat = null;
                    duringBeat = null;
                    choiceFrame = Time.frameCount;
                    next();
                }
                return;
            }
            if (TickBakery64(cancel, confirm) || TickCafeWorkbench63()) return;
            if (EchoOpen) { UpdateDoorEcho(cancel); return; }
            if (lidBoardOpen) { UpdateLidInput(cancel, confirm); return; }
            if (hud.BagIsOpen) { hud.HandleBagInput(cancel, simulatedConfirm); return; }
            if (CanExplore && hud.TakeBag())
            {
                ShowInventory(false);
                return;
            }
            if (cancel && lines == null)
            {
                CancelInteraction();
                return;
            }
            if (Input.GetKeyDown(KeyCode.R) && chapter == Chapter.Finished)
            {
                Restart();
                return;
            }

            motor.CanMove = choices == null && lines == null && !mixing && !shaping &&
                whenGrandmaArrives == null && chapter < Chapter.Ending;
            if (!motor.CanMove) motor.SetInput(Vector2.zero, false, false);
            if (choices != null)
            {
                if (replayAnswer >= 0)
                {
                    int answer = replayAnswer;
                    replayAnswer = -1;
                    Choose(answer);
                    return;
                }
                if (sortingCards && Input.GetKeyDown(KeyCode.Backspace)) { UndoRecipeCard(); return; }
                for (int n = 0; n < choices.Length; n++)
                    if (Input.GetKeyDown((KeyCode)((int)KeyCode.Alpha1 + n)) ||
                        Input.GetKeyDown((KeyCode)((int)KeyCode.Keypad1 + n))) { Choose(n); return; }
                hud.HandleMenuInput(confirm);
                return;
            }
            if (lines != null)
            {
                nearby = null;
                if ((StoryInput.Consume(simulatedConfirm) || hud.TakeContinue()) && choiceFrame != Time.frameCount)
                {
                    choiceFrame = Time.frameCount;
                    Advance();
                }
                grandma.View.Pose(Vector2.zero, false, false, 0);
            }
            else if (mixing || shaping)
            {
                if (StoryInput.Consume(confirm) && choiceFrame != Time.frameCount)
                {
                    if (mixing) MixDough();
                    else ShapeCookie();
                }
            }
            else if (whenGrandmaArrives != null)
            {
                FollowGrace(dt);
                if (Vector2.Distance(grace.Feet, grandma.Feet) <= 70f)
                {
                    var arrive = whenGrandmaArrives;
                    whenGrandmaArrives = null;
                    arrive();
                }
            }
            else if (chapter == Chapter.Ending && currentRoom == Room.Parlor) AdvanceEnding(dt);
            else if (chapter != Chapter.Finished)
            {
                if (!dialogueReplay.Replaying) dialogueReplay.Reset();
                MoveGrace();
                if (InCafe63 && !CafeOrdersActive63)
                {
                    UpdateCafeHouse63(dt);
                    if (!CanExplore) return;
                }
                if (TickStory41(dt)) return;
                FindTarget();
                if (StoryInput.Consume(simulatedConfirm) || hud.TakeInteraction()) ActivateNearby();
                if (InCafe63 && storyDemo.cafe.stage == CafeStage63.CafeCarry && lines == null && choices == null) FollowCafeCarry63(dt);
                if ((chapter == Chapter.Escort || StoryFollowing) && lines == null && choices == null) FollowGrace(dt);
            }
        }

        void CancelInteraction()
        {
            if(hud.SoundSettingsOpen){hud.CloseSoundSettings();return;}
            choiceFrame = Time.frameCount;
            if (CanExplore && CloseHousePlan()) return;
            if (choices != null && requiredChoice) return;
            else if (choices != null && saveSlotMenu) { CloseChoices(); PauseChapter(); }
            else if (choices != null) CloseChoices();
            else if (mixing || shaping) mixing = shaping = false;
            else if (whenGrandmaArrives != null) whenGrandmaArrives = null;
            else if (chapter == Chapter.Finished)
                UnityEngine.SceneManagement.SceneManager.LoadScene("RememberMeAct1");
            else PauseChapter();
        }

        void UpdateRoomMood(float dt)
        {
            float goal = 0;
            if (InNewStory) goal = IsHouseMaze ? .18f : 0;
            else if (currentRoom == Room.Kitchen)
            {
                if (chapter >= Chapter.Cards && chapter <= Chapter.FirstCollapse) goal = .30f;
                else if (chapter == Chapter.FindDoor) goal = .87f;
                else if (chapter == Chapter.ReturnForGrandma) goal = .93f - CountFinds(anchors) * .16f;
                else if (chapter == Chapter.Escort) goal = .40f;
            }
            else if (currentRoom == Room.Hall)
                goal = storyDemo.step==Beat.ToStudy ? 0f : chapter == Chapter.Escort ? .32f : .68f;
            else if (currentRoom == Room.Parlor && chapter >= Chapter.Ending)
                goal = Mathf.Clamp01((endingTime - 1f) * .14f);
            decay = Mathf.MoveTowards(decay, goal, dt * .55f);
            roomMaterial.SetFloat("_Decay", decay);
            roomMaterial.SetFloat("_Path", chapter == Chapter.Escort ? 1f : CountFinds(anchors) * .24f);
            roomMaterial.SetFloat("_ClockTime", clockTime);
            roomMaterial.SetFloat("_ClockMissing", chapter >= Chapter.FindDoor ? 1 : 0);
            roomMaterial.SetFloat("_DoorFlicker", Mathf.Clamp01(doorFlicker * 2f));
        }

        void FitView(bool snap = false)
        {
            float ratio = Mathf.Max(.1f, Screen.width / (float)Mathf.Max(1, Screen.height));
            if(InPassages){FitPassageView(snap,ratio);return;}
            bool kitchen = currentRoom == Room.Kitchen;
            float aspect = Mathf.Clamp(ratio, 1.25f, 1.72f);
            trayFocus = Mathf.MoveTowards(trayFocus, showingFreshCookies ? 1f : 0f, Time.deltaTime / .85f);
            float focus = Mathf.SmoothStep(0f,1f,trayFocus);
            float halfHeight = Mathf.Lerp(RoomLayout59.ViewHalfHeight*RoomLayout59.FigureScale(currentRoom.ToString()),142f,focus);
            float halfWidth = halfHeight * ratio;
            view.orthographicSize = halfHeight / Ppu;
            Vector2 center = RoomLayout59.CameraCenter(grace.Feet,halfWidth,halfHeight);
            if (kitchen) center = Vector2.Lerp(center, new Vector2(895,243), focus);
            if(currentRoom==Room.DeepRoom && reunionFocus>0)
                center=Vector2.Lerp(center,new Vector2(612,408),Mathf.SmoothStep(0,1,reunionFocus));
            if(currentRoom==Room.Garden){
                float gardenFocus=graceAtBench && graceAtBench.enabled?1f:0f;
                benchFraming=Mathf.MoveTowards(benchFraming,gardenFocus,Time.deltaTime*.72f);
                center=Vector2.Lerp(center,new Vector2(593,420),benchFraming);
            }
            var destination = World(center);
            if(IsHouseMaze) destination+=World(new Vector2(Mathf.Sin(Time.time*29),.63f*Mathf.Sin(Time.time*22))*houseShock*15);
            var cameraPoint = !snap
                ? Vector2.SmoothDamp(view.transform.position, destination, ref cameraVelocity, .14f)
                : destination;
            if(shadowDad && storyDemo.step==Beat.Chase && storyDemo.photos<prints.Length && shadowDad.enabled && !revealingDad && CanExplore){
                float near=1-Mathf.InverseLerp(48,340,Vector2.Distance(grace.Feet,shadowFeet));
                float strength=(.5f+4.5f*near)*(lostSightTime<1.45f?1:.34f);
                float beat=Time.time;
                cameraPoint+=World(new Vector2(Mathf.Sin(beat*16)+.32f*Mathf.Sin(beat*29),
                    .62f*Mathf.Cos(beat*21))*strength);
            }
            view.transform.position = new Vector3(cameraPoint.x,cameraPoint.y,-10);
        }

        static bool Held(KeyCode a, KeyCode b) => Input.GetKey(a) || Input.GetKey(b);

        void MoveGrace()
        {
            var input = new Vector2(
                (Held(KeyCode.D, KeyCode.RightArrow) ? 1 : 0) - (Held(KeyCode.A, KeyCode.LeftArrow) ? 1 : 0),
                (Held(KeyCode.W, KeyCode.UpArrow) ? 1 : 0) - (Held(KeyCode.S, KeyCode.DownArrow) ? 1 : 0));
            if (verifyingRoute) input = routeInput;
            bool escort = chapter == Chapter.Escort || StoryFollowing;
            bool carrying=CarryingCake;
            bool pursuit = storyDemo.step == Beat.Chase;
            // Match Act I's painted-floor travel speed across both pixels-per-unit scales.
            const float act1ToKitchen = 96f / Ppu;
            bool maze = InPassages || IsHouseMaze;
            motor.WalkSpeed = escort ? 1.15f : carrying ? 1.28f : pursuit ? 2.12f : maze ? 2.45f : GraceMotor.HomeWalk * act1ToKitchen;
            motor.RunSpeed = pursuit ? 3.12f : maze ? 4.15f : GraceMotor.HomeRun * act1ToKitchen;
            motor.CrouchSpeed = maze || pursuit ? 1.42f : GraceMotor.HomeCrouch * act1ToKitchen;
            motor.SetInput(input, !escort && !carrying && Held(KeyCode.LeftShift, KeyCode.RightShift), !escort && !carrying && (Input.GetKeyDown(KeyCode.C) || routeCrouch));
            routeCrouch=false;
            Vector2 position = motor.Body.position * Ppu;
            grace.Feet = new Vector2(position.x, -position.y);
        }

        void BuildObstacles()
        {
            if (obstacles != null) { obstacles.SetActive(false); Destroy(obstacles); }
            obstacles = new GameObject("Walkable room boundaries");
            if(InPassages){BuildPassageWalls();return;}
            doorwayPassage = currentRoom == Room.DeepRoom ? new Rect(506,761,138,67) :
                currentRoom == Room.Foyer ? new Rect(438,800,277,57) : new Rect(516,675,119,131);
            if (currentRoom == Room.Garden) AddGardenWalls();
            else RoomLayout59.Walls(obstacles.transform,currentRoom.ToString(),Ppu,0);
            float memoryShift = storyDemo.step == Beat.Displaced65 ? (storyDemo.displacedPasses65 % 2 == 0 ? -54 : 54) : 0;
            if(currentRoom!=Room.Garden)
                RoomLayout59.Furnish(obstacles.transform,currentRoom.ToString(),Ppu,0,housePropMaterial,Color.white,memoryShift);
            SetSolid(bed,currentRoom==Room.Bedroom,new Rect(227,330,146,150));
            keepsakeCollider=SetSolid(keepsake,currentRoom==Room.Bedroom,new Rect(390,461,42,22));
            SetSolid(parentsBed,currentRoom==Room.Study,new Rect(178,326,192,169));
            table.transform.position = World(new Vector2(355 + memoryShift,534));
            tableShadow.transform.position = World(new Vector2(355 + memoryShift,545));
            SetSolid(table,currentRoom==Room.Kitchen,new Rect(279 + memoryShift,507,152,24));
            SetSolid(studyDesk,currentRoom==Room.Study,new Rect(408,353,145,37));
            SetSolid(storyChair,currentRoom==Room.Study,new Rect(635,455,80,18));
            SetSolid(hallDesk,currentRoom==Room.Hall,new Rect(373,397,119,23));
            SetSolid(hallBench,currentRoom==Room.Hall,new Rect(640,346,104,26));
            Physics2D.SyncTransforms();
        }

        BoxCollider2D SetSolid(SpriteRenderer renderer,bool active,Rect footprint)
        {
            if(!renderer)return null;
            var collider=RoomLayout59.Solid(renderer,footprint,Ppu,0);
            collider.enabled=active;
            return collider;
        }

        Collider2D AddWall(Rect rect)
        {
            var wall = new GameObject("Boundary");
            wall.layer = 8;
            wall.transform.SetParent(obstacles.transform);
            wall.transform.position = World(rect.center);
            var collider = wall.AddComponent<BoxCollider2D>();
            collider.size = rect.size / Ppu;
            return collider;
        }

        void FollowGrace(float dt)
        {
            if (Vector2.Distance(lastTrailPoint, grace.Feet) >= 9f)
            {
                trail.Enqueue(grace.Feet);
                lastTrailPoint = grace.Feet;
            }
            float gap = Vector2.Distance(grandma.Feet, grace.Feet);
            if (gap >= 45f && (whenGrandmaArrives != null || trail.Count == 0) && ClearFollowPath(grandma.Feet, grace.Feet))
            {
                // Grace is stationary or too far away for the most recent point to hold the pair together.
                trail.Clear();
                trail.Enqueue(grace.Feet);
                lastTrailPoint = grace.Feet;
            }
            if (gap < 37f && ClearFollowPath(grandma.Feet, grace.Feet))
            {
                trail.Clear();
                lastTrailPoint = grace.Feet;
            }
            if (trail.Count == 0)
            {
                StopGrandma();
                return;
            }
            grandmaPace = Mathf.MoveTowards(grandmaPace, Mathf.Clamp((gap - 28f) * 4f, 48f, 184f), 365f * dt);
            float distanceBudget = grandmaPace * dt;
            Vector2 next = grandma.Feet;
            while (trail.Count > 0 && distanceBudget > 0)
            {
                Vector2 point = trail.Peek();
                float distance = Vector2.Distance(next, point);
                if (trail.Count == 1)
                {
                    next = Vector2.MoveTowards(next, point, Mathf.Min(distanceBudget, Mathf.Max(0, distance - 36f)));
                    break;
                }
                next = Vector2.MoveTowards(next, point, distanceBudget);
                distanceBudget -= distance;
                if (next == point) trail.Dequeue();
            }
            MoveGrandma(next);
        }

        static bool ClearFollowPath(Vector2 start, Vector2 end)
        {
            Vector2 delta = World(end - start);
            return !Physics2D.CircleCast(World(start), .112f, delta.normalized, delta.magnitude, 1 << 8);
        }

        void StopGrandma()
        {
            grandmaPace = 0;
            grandma.View.Pose(Vector2.zero, false, false, 0);
        }

        void MoveGrandma(Vector2 next)
        {
            Vector2 delta = World(next - grandma.Feet);
            if (delta.sqrMagnitude > .000001f)
            {
                var hit = Physics2D.CircleCast(World(grandma.Feet), .112f, delta.normalized, delta.magnitude + .012f, 1 << 8);
                if (hit.collider) next = grandma.Feet + new Vector2(delta.x, -delta.y).normalized *
                    Mathf.Max(0, hit.distance - .012f) * Ppu;
            }
            var movement = World(next - grandma.Feet);
            grandma.Feet = next;
            grandma.View.transform.position = World(next);
            var heading = movement.normalized;
            if (heading == Vector2.zero)
            {
                // Subpixel acceleration can be imperceptible for several frames on a fast display.
                grandma.View.Pose(Vector2.zero, false, false, 0);
                return;
            }
            if (Vector2.Dot(heading, grandmaHeading) < .62f)
                grandmaHeading = Mathf.Abs(heading.x) > Mathf.Abs(heading.y)
                    ? Vector2.right * Mathf.Sign(heading.x) : Vector2.up * Mathf.Sign(heading.y);
            grandmaStride += movement.magnitude;
            if (grandmaStride >= .37f)
            {
                grandmaStride -= .37f;
                SceneSounds.Step(footsteps, Outdoors, ref lastGrandmaStep, .34f);
            }
            grandma.View.Pose(heading, false, false, movement.magnitude / .74f, grandmaHeading);
        }

        void FindTarget()
        {
            nearby = null;
            float best = float.PositiveInfinity;
            foreach (var target in targets)
            {
                if (!TryReach(target, out float distance) || distance >= best) continue;
                best = distance;
                nearby = target;
            }
        }

        bool TryReach(Target target, out float distance)
        {
            distance = float.PositiveInfinity;
            if (target.Available != null && !target.Available()) return false;
            Vector2 approach = target.Feet;
            float footRadius = motor.Feet.bounds.extents.x * Ppu;
            if (target.Kind == Reach.Threshold)
            {
                approach.y=doorwayPassage.yMax-footRadius;
                if(Mathf.Abs(grace.Feet.y-approach.y)>28 || Mathf.Abs(grace.Feet.x-approach.x)>38)return false;
            }
            else if (target.Kind == Reach.DoorEnd)
            {
                if (Mathf.Abs(grace.Feet.y - approach.y) > 28 || Mathf.Abs(grace.Feet.x - approach.x) > 38) return false;
            }
            else if (target.Kind == Reach.Fixture)
            {
                // The art lies behind the countertop collider. Measure from a standing position in front of it.
                float floor = catalog.rooms[(int)currentRoom].top;
                approach.y = floor + footRadius + 3;
                float width = currentRoom == Room.Hall ? 72 : 54;
                if (Mathf.Abs(grace.Feet.x - approach.x) > width ||
                    grace.Feet.y < floor || grace.Feet.y - approach.y > 64) return false;
            }
            else if (target.Kind == Reach.Spot)
            {
                if ((approach - grace.Feet).sqrMagnitude > 80 * 80) return false;
            }
            else if (target.Kind == Reach.Character)
            {
                if (target == grandmaTarget) approach = grandma.Feet;
                if ((approach - grace.Feet).sqrMagnitude > 62 * 62) return false;
            }
            else
            {
                Vector2 closest = keepsakeCollider.ClosestPoint(World(grace.Feet)) * Ppu;
                approach = new Vector2(closest.x, -closest.y);
                if ((approach - grace.Feet).sqrMagnitude > 62 * 62) return false;
            }

            if (target.Kind != Reach.Threshold)
            {
                var blocker = Physics2D.Linecast(World(grace.Feet), World(approach), 1 << 8).collider;
                if (blocker && (target.Kind != Reach.Object || blocker != keepsakeCollider)) return false;
            }
            distance = (approach - grace.Feet).sqrMagnitude;
            return true;
        }

        void ActivateNearby()
        {
            if (nearby == null || choiceFrame == Time.frameCount) return;
            choiceFrame = Time.frameCount;
            motor.SetInput(Vector2.zero, false, false);
            var target = nearby;
            MarkDialogueStart("target:" + target.Label);
            target.Use();
        }


        int ingredients, cards, baking, errors;
        bool photoSeen;
        string[] choices;

        Action<int> choose;
        Func<int, bool> choiceEnabled;

        void Offer(string title, string[] options, Action<int> callback, bool compact = true,
            Func<int, bool> enabled = null, string description = null)
        {
            hud.HideDialogue();
            hud.ShowHUD(false);
            hud.Menu(title,description ?? title,options,Choose,enabled,photoMenu:compact);
            choices = options;
            choose = callback;
            choiceEnabled = enabled;
            replayAnswer = dialogueReplay.RecordedAnswer();
            nearby = null;
        }

        void Choose(int index)
        {
            if (choices == null || index < 0 || index >= choices.Length || choiceFrame == Time.frameCount ||
                (choiceEnabled != null && !choiceEnabled(index))) return;
            choiceFrame = Time.frameCount;
            var callback = choose;
            if (dialogueReplay.Action != null && !saveSlotMenu && !hud.DialogueToolsOpen) dialogueReplay.RecordAnswer(index);
            CloseChoices();
            callback(index);
        }

        void CloseChoices()
        {
            requiredChoice=false;
            replayAnswer = -1;
            saveSlotMenu = false;
            hud.HideMenu();
            inspectJars = sortingCards = viewRecipe = false;
            shownDoor = null;
            choices = null;
            choose = null;
            choiceEnabled = null;
        }

        void OpenBox()
        {
            hud.Picture(Plate41("Stamp41"));
            Say("Grace",Expression.Reflective,new[]{"Grandma’s star biscuit stamp... there’s still dried flour in the grooves. It almost smells like butter."},()=>
                Required("The little key is beside Grandma’s star stamp.",new[]{"Wind the music box"},_=>WindAtHome()));
        }

        Sprite[] bedroomWinding;
        void WindAtHome()
        {
            const float turnTime = .85f;
            var art = Resources.Load<Texture2D>("Story65/WindAtHome72");
            if (!art || dialogueReplay.Replaying)
            {
                if (!dialogueReplay.Replaying) PlayPhrase(false);
                DriftIntoKitchenMemory();
                return;
            }
            if (bedroomWinding == null)
            {
                int width = art.width/4, height = art.height/3;
                bedroomWinding = new Sprite[12];
                for (int i=0;i<bedroomWinding.Length;i++)
                    bedroomWinding[i]=InventorySprite(art,new Rect(i%4*width,(2-i/4)*height,width,height));
            }
            int last = -1, clicks = 0;
            bool phrase = false;
            var winding = Resources.Load<AudioClip>("MusicBox/Winding");
            var seconds = verifyingRoute ? 1.5f : turnTime+AudioTiming57.MusicBoxShortLength;
            PauseBeat(seconds,() =>
            {
                if (verifyingRoute) Debug.Log("V72_BEDROOM_WINDING_PASS: twelve frames with crank and cylinder sound.");
                DriftIntoKitchenMemory();
            }, progress =>
            {
                float elapsed = progress*seconds;
                float travel = Mathf.Min(elapsed,turnTime)*13.8f + Mathf.Max(0,elapsed-turnTime)*8.4f;
                int frame = Mathf.FloorToInt(travel)%bedroomWinding.Length;
                if (frame != last) { hud.Picture(bedroomWinding[frame]); last=frame; }
                if (clicks<3 && elapsed>=clicks*.27f)
                {
                    if (winding) sound.PlayOneShot(winding,.095f);
                    clicks++;
                }
                if (!phrase && elapsed>=turnTime)
                {
                    phrase=true;
                    PlayPhrase(false);
                }
            },realTime:true);
        }

        void DriftIntoKitchenMemory()
        {
            StoryPainting57("GraceDream57", 3.4f, StampTransition);
        }

        void EnterKitchenMemory()
        {
            showPhoto = false;
            chapter = Chapter.MeetGrandma;
            Enter(Room.Kitchen);
            PlayBakingMusic();
            grace.View.Look(World(grandma.Feet - grace.Feet));
        }

        void RecognizeGrandma()
        {
            grace.View.Look(World(grandma.Feet-grace.Feet));
            PauseBeat(.65f,()=>
                Say("Grace",Expression.Surprise,new[]{"Grandma? …Grandma! It’s you. You’re right there.",
                    "I went all the way to your door last night. I had something to tell you, and now I can’t remember a word of it."},()=>
                Say("Grandma",Expression.Warm,new[]{"You can tell me when it comes back. Come here, love. I’ve left your side of the bowl clear."},ContinueReunion)));
        }

        void ContinueReunion()
        {
            Say("Grace",Expression.Warm,new[]{"The butter smells just the same."},()=>
                Say("Grandma",Expression.Warm,new[]{"Of course. Here, hold your side of the bowl."},ApproachGrandma));
        }

        void ApproachGrandma()
        {
            Vector2 start = grace.Feet;
            Vector2 destination = new Vector2(585, 455);
            float duration = Mathf.Max(1.6f, Vector2.Distance(World(start), World(destination)) / motor.WalkSpeed);
            PauseBeat(duration, HelpGrandma, amount => {
                motor.MoveScripted(World(Vector2.Lerp(start, destination, amount)));
                var feet = motor.Body.position * Ppu;
                grace.Feet = new Vector2(feet.x, -feet.y);
            });
        }

        void FamilyPhoto()
        {
            photoSeen = true;
            showingFamilyPhoto = true;
            if (chapter == Chapter.ReturnForGrandma && (anchors & 1) == 0)
            {
                anchors |= 1;
                Say("Grace", Expression.Reflective, new[] {"Dad in his school coat. The sleeves cover his hands."},
                    () => Say("Grandma", Expression.Warm, new[] {"I left room for him to grow."}, () => showingFamilyPhoto = false));
                return;
            }
            Say("Grace", Expression.Surprise, new[] {"That's Dad! He's so little."}, () =>
                Say("Grandma", Expression.Reflective, new[] {"He was. Always hungry, too.",
                    "He always waited for cookies by the living room window. See the blue curtains?"},
                    () => showingFamilyPhoto = false));
        }

        void MusicBox()
        {
            Play("RM_Chime", .34f);
            if (chapter == Chapter.ReturnForGrandma && (anchors & 2) == 0)
            {
                anchors |= 2;
                Say("Grandma", Expression.Quiet, new[] {"There's a note missing at the end."},
                    () => Say("Grace", Expression.Warm, new[] {"I know. You always used to hum that bit."}));
                return;
            }
            Say("Grace", Expression.Reflective, new[] {"This sounds familiar."}, () =>
                Say("Grandma", Expression.Warm, new[] {"Your dad liked that song. I used to play it at bedtime."}, () =>
                Say("Grace", new[] {"Can you play it again?"}, () =>
                Say("Grandma", Expression.Warm, new[] {"Maybe later, sweetheart. The cookies first."}))));
        }

        void Flour()
        {
            if (chapter == Chapter.MeetGrandma) { AskGrandmaFirst(); return; }
            if ((ingredients & FlourBit) != 0) { Say("Grace", new[] {"I already have the flour."}); return; }
            ingredients |= FlourBit;
            Play("RM_StoryTap", .19f);
            if (chapter == Chapter.Ingredients && !flourSetOut)
                Say("Grace", new[] {"Found the flour."}, () =>
                    Say("Grandma", Expression.Warm, new[] {"Bring it to the recipe book, sweetheart."}));
        }

        void Fridge()
        {
            if (chapter == Chapter.MeetGrandma) { AskGrandmaFirst(); return; }
            if (chapter == Chapter.Cards) { Card(2); return; }
            if ((ingredients & EggsBit) != 0) { Say("Grace", new[] {"I already have the butter and eggs."}); return; }
            ingredients |= ButterBit | EggsBit;
            Play("RM_StoryTap", .19f);
        }

        void Jars()
        {
            if (chapter == Chapter.MeetGrandma) { AskGrandmaFirst(); return; }
            if ((ingredients & SugarBit) != 0) { Say("Grace", new[] {"I already have the ribbon jar."}); return; }
            inspectJars = true;
            Offer("Two white jars. The labels have worn away.", new[] {"Left jar", "Right jar"}, i => {
                if (i == 0)
                {
                    ingredients |= SugarBit;
                    Play("RM_StoryTap", .19f);
                }
                else Say("Grace", new[] {"Wait. This might be salt. I'll put it back."});
            });
        }

        static readonly string[] CardNames = {"Add eggs and flour", "Mix into dough", "Shape the cookies"};

        void Card(int index)
        {
            if ((cards & (1 << index)) != 0)
            {
                Say("Grace", new[] {"I already put this card beside the recipe."});
                return;
            }
            cards |= 1 << index;
            visibleCard = index;
            Play("RM_StoryTap", .21f);
            Say("Grace", new[] {"Dad drew this one. " + CardNames[index] + "."}, () => visibleCard = -1);
        }

        void Bowl()
        {
            if (chapter == Chapter.Cards) Card(0);
            else if (chapter == Chapter.Baking) Bake(false);
            else Say("Grace", new[] {"Grandma's wooden spoon is resting in the bowl."});
        }

        void Counter()
        {
            if (chapter == Chapter.Cards) Card(1);
            else if (chapter == Chapter.Baking) Bake(true);
            else Say("Grace", new[] {"Grandma's oven is here."});
        }

        void AskGrandmaFirst() => Say("Grace", new[] {"I should ask Grandma what she needs."});

        void ReadDadNote()
        {
            showingNote = true;
            sugarClueFound = true;
            Say("Grace", Expression.Reflective, new[] {"Dad wrote this?"}, () => showingNote = false);
        }

        void Recipe()
        {
            if (chapter <= Chapter.Ingredients)
            {
                Offer("The old recipe book", new[] {"Read Dad's note",
                    chapter == Chapter.Ingredients && !flourSetOut && (ingredients & FlourBit) != 0 ?
                        "Set out the flour" : "Set out the ingredients"}, i => {
                    if (i == 0) ReadDadNote();
                    else if (chapter == Chapter.MeetGrandma) AskGrandmaFirst();
                    else if (!flourSetOut && (ingredients & FlourBit) != 0) SetOutFlour();
                    else if (ingredients != AllIngredients) Say("Grace", new[] {"I can bring the ingredients back here once I have them."});
                    else {
                        chapter = Chapter.Cards;
                        PlayMusic("RM_Remember");
                        Say("Grandma", Expression.Warm, new[] {"There it is! Good job, Gracie.", "Your dad used to steal the sugar."},
                            () => Say("Grace", Expression.Surprise, new[] {"Dad?"}, () =>
                            Say("Grandma", Expression.Reflective, new[] {"Just a little. He thought I never noticed.",
                                "Now, let's see. What comes next? This part is hard to read.",
                                "Your dad drew some pictures for me. They must be around here somewhere."},
                            () => Say("Grace", Expression.Concern, new[] {"Grandma? Did the lights just…", "Never mind."}))));
                    }
                });
            }
            else if (chapter == Chapter.Cards && cards == AllCards)
            {
                viewRecipe = true;
                Offer("The family recipe", new[] {"Arrange the picture cards", "Read Dad's note"}, i => {
                    if (i == 1) ReadDadNote();
                    else
                    {
                        SortCards();
                    }
                });
            }
            else
            {
                viewRecipe = true;
                Offer(chapter == Chapter.Cards ? "Three steps are missing" : "The family recipe",
                    new[] {"Close the recipe", "Read Dad's note"}, i => { if (i == 1) ReadDadNote(); });
            }
        }

        void SetOutFlour()
        {
            flourSetOut = true;
            Play("RM_StoryTap", .19f);
            Say("Grace", new[] {"I'll put the flour here."}, () =>
                Say("Grandma", Expression.Warm, new[] {"Thank you, Gracie."}, () => {
                    if (ingredients == AllIngredients)
                        Say("Grace", new[] {"I've got everything else, too.", "We can set it all out by the recipe."});
                    else Say("Grandma", Expression.Warm, new[] {"We'll need butter, eggs and sugar, too.",
                        "Try the fridge for the butter and eggs."});
                }));
        }

        void SortCards()
        {
            var remaining = new List<int> {2,0,1};
            remaining.RemoveAll(recipeOrder.Contains);
            remainingCardIds = remaining.ToArray();
            sortingCards = viewRecipe = true;
            var options = remaining.ConvertAll(i => CardNames[i]);
            if (recipeOrder.Count > 0) options.Add("Undo last card");
            Offer("Choose the picture for step " + (recipeOrder.Count + 2), options.ToArray(), selection => {
                if (selection == remaining.Count) { UndoRecipeCard(); return; }
                recipeOrder.Add(remaining[selection]);
                if (recipeOrder.Count < 3) { SortCards(); return; }
                if (recipeOrder[0] != 0 || recipeOrder[1] != 1)
                {
                    errors++;
                    recipeOrder.Clear();
                    viewRecipe = true;
                    Say("Grace", new[] {errors > 1 ? "First add the flour and eggs. Mix the dough before shaping it." :
                        "Hmm. That doesn't look right. Try again?"}, () => viewRecipe = false);
                    return;
                }
                chapter = Chapter.Baking;
                Say("Grace", Expression.Warm, new[] {"Look, Grandma. Dad drew these. The pictures tell us what to do."}, () =>
                    Say("Grandma", Expression.Warm, new[] {"Oh. These are nice. Then let's try.", "Oh. What was I doing?"}, () =>
                    Say("Grace", Expression.Warm, new[] {"We were mixing. Look. Like this."}, () =>
                    Say("Grandma", Expression.Warm, new[] {"Right. Shall we do it together?"}))));
            });
        }

        void UndoRecipeCard()
        {
            // Choose closes the option menu before invoking its callback, which
            // clears sortingCards. Chapter and placed cards own undo eligibility.
            if (chapter != Chapter.Cards || recipeOrder.Count == 0) return;
            recipeOrder.RemoveAt(recipeOrder.Count - 1);
            SortCards();
        }

        void RemoveRecipeCardsFrom(int index)
        {
            if (!sortingCards || index < 0 || index >= recipeOrder.Count || choiceFrame == Time.frameCount) return;
            choiceFrame = Time.frameCount;
            recipeOrder.RemoveRange(index, recipeOrder.Count - index);
            SortCards();
        }

        string BakingHint()
        {
            if (baking == 0) return "Mix the dough together at the bowl.";
            if (baking == 1) return "Shape the dough at the baking counter.";
            return "Bake the cookies at the baking counter.";
        }

        void Bake(bool atCounter)
        {
            if (atCounter != (baking > 0))
            {
                Say("Grace", new[] { BakingHint() });
                return;
            }
            PlayBakingMusic();
            choiceFrame = Time.frameCount;
            if (baking == 0) { StartMixing(); }
            else if (baking == 1) shaping = true;
            else
            {
                chapter = Chapter.Tray;
                transition = .45f;
                Play("RM_DoorCreak", .21f);
                Play("RM_Chime", .36f);
                showingFreshCookies = true;
                Say("Grace", Expression.Warm, new[] {"They smell good!"}, () =>
                    Say("Grandma", Expression.Warm, new[] {"They do, don't they? We made them together.",
                        "All done. Let's bring these to your dad."}, () =>
                        {
                            showingFreshCookies = false;
                            PlayMusic("RM_StoryKeepsake");
                        }));
            }
        }

        void MixDough()
        {
            if (!mixing || lines != null || choiceFrame == Time.frameCount) return;
            choiceFrame = Time.frameCount;
            Play("RM_StoryTap", .18f);
            if (!SpoonInTime) { mixMiss = Time.time + .65f; return; }
            mixMiss = 0;
            lastFold = Time.time;
            spoonTravel += (Time.time - spoonUpdated) * FoldSpeeds[Mathf.Min(mixCount, MixSteps - 1)];
            spoonUpdated = Time.time;
            if (++mixCount < MixSteps) return;
            mixing = false;
            baking = 1;
            if(storyDemo.step==Beat.Cooperate){
                ConfigureStoryRoom();
                Say("Grace",Expression.Quiet,new[]{"The dough’s ready. I’ll take it to the blue tray beside the fridge and shape the biscuits there."});
                return;
            }
            Say("Grandma", Expression.Warm, new[] {"That's it. I'll keep holding the bowl. Now we can shape the dough."});
        }

        void ShapeCookie()
        {
            for (int slot = 0; slot < DoughPieces; slot++)
                if (CanPlaceDough(slot))
                {
                    ShapeCookie(slot);
                    return;
                }
        }

        bool CanPlaceDough(int slot)
        {
            return shaping && lines == null && slot >= 0 && slot < DoughPieces &&
                (shapedSlots & (1 << slot)) == 0 && (slot != DoughPieces - 1 || shapedCount == DoughPieces - 1);
        }

        void ShapeCookie(int slot)
        {
            if (!CanPlaceDough(slot) || choiceFrame == Time.frameCount) return;
            choiceFrame = Time.frameCount;
            shapedSlots |= 1 << slot;
            Play("RM_StoryTap", .22f);
            shapedCount++;
            if (shapedCount == DoughPieces - 1)
            {
                Say("Grandma", Expression.Warm, new[] {"Wait. Let's make this one bigger."}, () =>
                    Say("Grace", new[] {"Why?"}, () =>
                    Say("Grandma", Expression.Warm, new[] {"Your dad always likes the biggest one."}, () =>
                    Say("Grace", new[] {"Even now?"}, () =>
                    Say("Grandma", Expression.Warm, new[] {"Oh, yes."})))));
            }
            if (shapedCount < DoughPieces) return;
            shaping = false;
            baking = 2;
            if(storyDemo.step==Beat.Cooperate)
            {
                ConfigureStoryRoom();
                Say("Grace", Expression.Quiet, new[]{"Dad’s biscuit is the biggest. I’ll take the tray over to the oven, then press Grandma’s star into his biscuit."});
                return;
            }
            Say("Grandma", Expression.Warm, new[] {"There. That should do it."});
        }

        void TakeTray()
        {
            if (chapter < Chapter.Tray) { Say("Grace", new[] { "We'll need this when the cookies are ready." }); return; }
            if (chapter != Chapter.Tray)
            {
                Say("Grace", new[] { "I still have the tray. The cookies are warm." });
                return;
            }
            chapter = Chapter.FirstCollapse;
            Play("RM_StoryTap", .28f);
        }

        void LeaveKitchen()
        {
            if (chapter <= Chapter.Tray)
            {
                Say("Grace", new[] { "I'll finish the cookies with Grandma first." });
                return;
            }
            if (!looped)
            {
                looped = true;
                chapter = Chapter.FindDoor;
                doorFlicker = 1.2f;
                Play("RM_Swell", .54f);
                Say("Grace", Expression.Concern, new[] {"Grandma? Something's wrong."}, () =>
                    Say("Grandma", Expression.Concern, new[] {"Where's the living room?"}, () =>
                    Say("Grace", new[] {"It's right there. Wait here. I'll have a look."}, () =>
                    {
                        Play("RM_DoorCreak", .52f);
                        Enter(Room.Kitchen, new Vector2(485, 616));
                        Say("Grace", Expression.Surprise, new[] {"Huh? Wasn't I just here?"});
                    })));
                return;
            }
            if (chapter == Chapter.Escort) WaitForGrandma(() => Enter(Room.Hall));
            else Enter(Room.Hall);
        }

        void WaitForGrandma(Action ready)
        {
            if (Vector2.Distance(grace.Feet, grandma.Feet) <= 70f) ready();
            else
            {
                whenGrandmaArrives = ready;
                nearby = null;
                motor.SetInput(Vector2.zero, false, false);
            }
        }

        void InspectDoor(Door door)
        {
            inspectedDoors |= 1 << (int)door;
            shownDoor = door;
            string clue;
            if (door == Door.Clock)
            {
                Play("RM_StoryTap", .48f);
                clue = "A clock ticks on the other side.";
            }
            else if (door == Door.Water)
            {
                Play("RM_StoryDrip", .57f);
                clue = "Water drips on the other side.";
            }
            else
                clue = photoSeen ? "Blue curtains, like the ones in Dad’s picture." : "A blue curtain by a warmly lit window.";
            Offer(clue, new[] {"Open the door", "Step back"}, i => {
                if (i != 0) return;
                if (door == Door.Clock) ClockDoor();
                else if (door == Door.Water) SinkDoor();
                else BlueDoor();
            });
        }

        string WrongDoorHint()
        {
            if (wrongDoors < 2) return "I'll try another door.";
            if (!photoSeen) return "The living room… I've seen it before. Maybe the family photo can help.";
            return "Dad was sitting by the blue curtains.";
        }

        void ClockDoor()
        {
            wrongDoors++;
            Play("RM_DoorCreak", .42f);
            Enter(Room.Kitchen);
            Say("Grace", new[] {"Back in the kitchen. " + WrongDoorHint()});
        }

        void SinkDoor()
        {
            Play("RM_StoryDrip", .62f);
            wrongDoors++;
            transition = .45f;
            waterSpace = true;
            Say("Grace", Expression.Tense, new[] {"Is that water? The walls have disappeared."}, () => {
                waterSpace = false;
                transition = .45f;
                Say("Grace", new[] {"There's the hallway again. " + WrongDoorHint()});
            });
        }

        void BlueDoor()
        {
            if (chapter == Chapter.Escort)
            {
                WaitForGrandma(() => {
                    chapter = Chapter.Ending;
                    Enter(Room.Parlor);
                    endingTime = 0f;
                    PlayMusic("RM_StoryKeepsake");
                    StartCoroutine(ServeCookies());
                });
                return;
            }
            if (chapter == Chapter.ReturnForGrandma)
            {
                Say("Grace", new[] { "I’m going back for Grandma." });
                return;
            }
            chapter = Chapter.ReturnForGrandma;
            Play("RM_DoorCreak", .42f);
            Enter(Room.Parlor, new Vector2(576, 601));
            decay = 0;
            roomMaterial.SetFloat("_Decay", 0);
            Say("Grace", new[] {photoSeen ? "Like the blue curtains in Dad’s picture!" : "Blue curtains. There’s an empty chair by the window."},
                () => PauseBeat(.7f, () => {
                    grace.View.Look(Vector2.down);
                    Say("Grace", Expression.Concern, new[] {"Grandma?", "She's still waiting in the kitchen. I'll go back for her."});
                }));
        }

        void HelpGrandma()
        {
            if (chapter == Chapter.MeetGrandma && storyDemo.step == Beat.Opening) { BeginStoryKitchen(); return; }
            if (chapter == Chapter.MeetGrandma)
            {
                chapter = Chapter.Ingredients;
                Say("Grandma", Expression.Warm, new[] {"Let's start with the flour.",
                    "It's in the cupboard on the left.", "Bring it here, beside the recipe book."});
                return;
            }
            if (chapter == Chapter.Ingredients) { Say("Grandma", new[] {
                !flourSetOut ? (ingredients & FlourBit) == 0 ? "The flour is in the cupboard on the left." :
                    "Bring the flour to the recipe book, sweetheart." : ingredients == AllIngredients ?
                    "Let's set everything out beside the recipe book." : "We still need butter, eggs and sugar. Check the fridge and the jars."}); return; }
            if (chapter == Chapter.Cards || chapter == Chapter.Baking) { Say("Grandma", new[] {"Let's look at the pictures on the counter together."}); return; }
            if (chapter != Chapter.ReturnForGrandma)
            {
                Say("Grandma", new[] { "Make sure the one in the middle doesn’t fall off." });
                return;
            }
            Say("Grandma", Expression.Concern, new[] {"Grace? Where did you go? I can't find the door."},
                () => Say("Grace", Expression.Warm, new[] {"I'm here. I found it. Come with me."},
                () => Say("Grandma", Expression.Quiet, new[] {"Will you stay with me?"},
                () => Say("Grace", Expression.Warm, new[] {"Yes. Take my hand."}, () => {
                    handCue = 2.3f;
                    Say("Grandma", Expression.Warm, new[] {"All right, sweetheart. Let's go."}, () => {
                        chapter = Chapter.Escort;
                        grandmaFeet.enabled = false;
                        trail.Clear();
                        lastTrailPoint = grace.Feet;
                        PlayMusic("RM_Remember");
                    });
                }))));
        }

        System.Collections.IEnumerator ServeCookies()
        {
            serving = true;
            Vector2 place = new Vector2(759, 405);
            Vector2 atTable = new Vector2(796, 409);
            while (Vector2.Distance(grandma.Feet, place) > .5f || Vector2.Distance(grace.Feet, atTable) > .5f)
            {
                float dt = Mathf.Min(Time.deltaTime, .05f);
                MoveGrandma(Vector2.MoveTowards(grandma.Feet, place, 123f * dt));
                Vector2 next = Vector2.MoveTowards(grace.Feet, atTable, 143f * dt);
                motor.MoveScripted(World(next));
                Vector2 actual = motor.Body.position * Ppu;
                grace.Feet = new Vector2(actual.x, -actual.y);
                yield return null;
            }
            StopGrandma();
            grace.View.Look(Vector2.up);
            grandma.View.Look(Vector2.up);
            largestServed = true;
            serving = false;
            Say("Grandma", Expression.Warm, new[] {"There. Your dad always sits right here. He likes the biggest one."}, () =>
                Say("Grace", Expression.Reflective, new[] {"Where is he now?"}, () =>
                Say("Grandma", new[] {"He'll be home from school soon."}, () =>
                Say("Grace", Expression.Surprise, new[] {"From school?"}, () =>
                Say("Grandma", new[] {"Oh. I should get his coat ready. It's cold outside."})))));
        }

        void AdvanceEnding(float dt)
        {
            if (serving) return;
            float previous = endingTime;
            endingTime += dt;
            if (exitWaypoint < coatRoute.Length)
            {
                Vector2 next = Vector2.MoveTowards(grandma.Feet, coatRoute[exitWaypoint], 116f * dt);
                MoveGrandma(next);
                if (next == coatRoute[exitWaypoint]) exitWaypoint++;
            }
            else grandma.View.Look(Vector2.up);
            if (previous < 3.8f && endingTime >= 3.8f) Play("Key", .7f);
            if (endingTime < 4.9f || exitWaypoint < coatRoute.Length) return;
            chapter = Chapter.Finished;
            Say("Grace", Expression.Tense, new[] { "Grandma? Wait!" });
        }

        void Say(string name, string[] words, Action onFinish = null)
            => Say(name, Expression.Neutral, words, onFinish);
        
        void Say(string name, Expression expression, string[] words, Action onFinish = null)
        {
            mood = expression;
            speaker = name;
            lines = words;
            line = 0;
            afterDialogue = onFinish;
            if (name == "Grandma" && grandma.Renderer.enabled)
            {
                grandma.View.Look(World(grace.Feet - grandma.Feet));
                grandmaHeading = grandma.View.Forward;
            }
            PresentLine();
        }

        void PresentLine()
        {
            bool restored;
            while (dialogueReplay.SkipLine(out restored))
            {
                if (++line >= lines.Length) { FinishDialogue(); return; }
            }
            ShowCurrentLine(restored);
        }

        void ShowCurrentLine(bool restored)
        {
            bool thought = speaker == "Grace" && mood == Expression.Reflective;
            activeDialogue = new SpokenLine { speaker=speaker, text=lines[line], thought=thought };
            var faces = speaker switch
            {
                "Grandma" => grandmaFaces,
                "Grace" => graceFaces,
                "Dad" => storyDadFaces,
                "Mom" => momFaces,
                _ => null
            };
            hud.Dialogue(speaker,lines[line],faces == null ? null : faces[(int)mood],thought,record:!restored);
            hud.ShowHUD(false);
        }

        bool CanExplore => !BakeryOpen && !CafeWorkbenchOpen63 && !EchoOpen && !lidBoardOpen && bedroomArrival == 0 && !WaitingForBeat && lines == null && choices == null &&
            !mixing && !shaping && whenGrandmaArrives == null && chapter < Chapter.Ending;

        void LateUpdate()
        {
            PositionTray();
            bool exploring = CanExplore;
            if (studyHintWait > 0 && exploring && !mapExpanded && transition <= 0)
            {
                studyHintWait -= Time.deltaTime;
                if (studyHintWait <= 0 && !storyDemo.answeredStudyDoor)
                    Notice(null, "Grace: Something’s tapping. Is that the window or the door?", 5f);
            }
            hud.ShowHUD(exploring);
            if (exploring)
                hud.Guide(Objective(),"E",nearby == null ? "" :
                    nearby == grandmaTarget && chapter == Chapter.ReturnForGrandma ? "Offer Grandma your hand" :
                    chapter == Chapter.Cards && (nearby.Feet.x == 677 || nearby.Feet.x == 460 || nearby.Feet.x == 761)
                        ? "Inspect the picture card" : nearby.Label);
            hud.ShowRunHint(!CarryingCake && chapter!=Chapter.Escort);
            LocateKitchenTarget(exploring);
            bool needsFlourLayer = !flourOnCounter;
            UpdateKitchenCanvas();
            if (needsFlourLayer) BindRoomLayer(flourOnCounter);
            AmbientTrail(Time.deltaTime);DrawPulse(Time.deltaTime);
            DrawStoryProps();
        }

        void Advance()
        {
            if (++line < lines.Length) { PresentLine(); return; }
            FinishDialogue();
        }

        void FinishDialogue()
        {
            activeDialogue = null;
            hud.HideDialogue();
            lines = null;
            var callback = afterDialogue;
            afterDialogue = null;
            callback?.Invoke();
        }

        void PauseBeat(float seconds, Action next, Action<float> during = null, bool realTime = false)
        {
            hud.HideDialogue();
            hud.ShowHUD(false);
            motor.CanMove = false;
            motor.SetInput(Vector2.zero, false, false);
            beatTime = seconds;
            beatDuration = seconds;
            realTimeBeat = realTime;
            duringBeat = during;
            afterBeat = next;
        }

        void Play(string name, float volume) =>
            sound.PlayOneShot(Resources.Load<AudioClip>("KitchenChapter/Audio/" + name), volume);

        void PlayMusic(string name)
        {
            if(name=="RM_StoryKeepsake") { PlayBakingMusic(); return; }
            if(name=="RM_Remember")
            {
                PlayPhrase(false);
                return;
            }
            music.Volume = .32f;
            music.Play(Resources.Load<AudioClip>("KitchenChapter/Audio/" + name),fade:2.5f,repeatFade:2.5f);
        }

        void PlayRelaxMusic(bool resumed = false)
        {
            if (music.Current && music.Current.name.StartsWith("relax-part", StringComparison.Ordinal)) return;
            var intro = Act1Game.LoadSoundtrack("relax-part1");
            var loop = Act1Game.LoadSoundtrack("relax-part2");
            music.Volume = .40f;
            music.Play(intro, fade: 2.2f, repeatFade: AudioTiming57.RelaxLoopFade,
                next: loop, completeIntro: true,
                repeatFrom: AudioTiming57.RelaxRepeatFrom, repeatAt: AudioTiming57.RelaxRepeatAt);
        }

        void PlayBakingMusic()
        {
            var intro = Act1Game.LoadSoundtrack("BakingPart1");
            var loop = Act1Game.LoadSoundtrack("BakingPart2");
            // Interactive stations share this request; none may skip or restart the intro.
            music.Volume = .46f;
            music.Play(intro, fade: 1.4f, repeatFade: AudioTiming57.BakingLoopFade, next: loop,
                completeIntro: true, repeatFrom: AudioTiming57.BakingRepeatFrom);
        }

        void PlayDisplacedMusic()
        {
            music.Volume = .29f;
            music.Play(Act1Game.LoadSoundtrack("FunnelPart2"),fade:2.0f,repeatFade:2.4f);
        }

        float SingFamily(string cue)
        {
            var clip = Act1Game.LoadSoundtrack(cue);
            if (!clip || dialogueReplay.Replaying) return .1f;
            if (!familyVoice)
            {
                familyVoice = gameObject.AddComponent<AudioSource>();
                AudioPreferences.Register(familyVoice,false);
            }
            familyVoice.PlayOneShot(clip, cue == "LullabyGrace" ? .18f : .36f);
            if (verifyingRoute) Debug.Log("V72_LULLABY_PLAY: " + cue + " / " + clip.length.ToString("F2"));
            return verifyingRoute ? .25f : clip.length;
        }

        void StopFamilySong()
        {
            if (familyVoice) familyVoice.Stop();
        }

        void PlayMazeMusic(bool resumed = false)
        {
            if (!resumed && music.Current && music.Current.name is "Maze-Part1" or "Maze-Part2") return;
            var intro = Act1Game.LoadSoundtrack("Maze-Part1");
            var loop = Act1Game.LoadSoundtrack("Maze-Part2");
            music.Volume = .37f;
            music.Play(intro, fade: 2.2f, repeatFade: AudioTiming57.MazeLoopFade,
                next: loop, completeIntro: true);
        }

        void PlayChaseMusic()
        {
            var intro = Act1Game.LoadSoundtrack("chase-part1");
            var loop = Act1Game.LoadSoundtrack("chase-part2");
            // The chase master is about 10 dB louder than the baking/maze recordings.
            music.Volume = .20f;
            music.Play(intro, fade: 1.15f, repeatFade: AudioTiming57.ChaseLoopFade, next: loop,
                completeIntro: true, repeatFrom: AudioTiming57.ChaseRepeatFrom,
                repeatAt: AudioTiming57.ChaseRepeatAt, introFade: .9f);
        }

        void PositionTray()
        {
            bool graceCarries = CarryingCake;
            if(graceCarries && grace.View.CarryPoses==null){
                var sheet=LoadTexture("CarryGrace41");
                int w=sheet.width/3,h=sheet.height/5;
                var poses=new Sprite[15];
                for(int i=0;i<poses.Length;i++){
                    poses[i]=Sprite.Create(sheet,new Rect(i%3*w,(4-i/3)*h,w,h),new Vector2(.5f,0),
                        h/grace.View.Idle[0].bounds.size.y,0,SpriteMeshType.FullRect);
                    roomPropSprites.Add(poses[i]);
                }
                grace.View.CarryPoses=poses;
            }
            grace.View.HoldingPlate=graceCarries && cakePass<=.001f;
            enamel.SetFloat("_Cake",graceCarries?1:0);
            cookieTray.enabled = (graceCarries && !grace.View.HoldingPlate) || (currentRoom == Room.Parlor && serving);
            platedCookie.enabled = currentRoom == Room.Study && storyDemo.cakeDelivered && storyDemo.cafe == null;
            plateMaterial.SetFloat("_Cake",1);
            if(platedCookie.enabled){platedCookie.transform.position=World(new Vector2(529,323));platedCookie.sortingOrder=studyDesk.sortingOrder+3;}
            if (!cookieTray.enabled) return;
            bool grandmaCarries = currentRoom == Room.Parlor && serving;
            bool carried = graceCarries || (chapter > Chapter.Tray && chapter < Chapter.Ending) || grandmaCarries;
            var holder = grandmaCarries ? grandma : grace;
            Vector2 center = carried ? holder.Feet + new Vector2(18, -36) :
                currentRoom == Room.Parlor ? new Vector2(788, 292) : new Vector2(895, 212);
            if (graceCarries){
                Vector2 facing=grace.View.Forward;
                float reach=Mathf.Abs(facing.x)>.5f ? facing.x*14 : facing.y>0 ? -12 : 0;
                float handHeight=grace.Renderer.bounds.size.y*Ppu*.36f;
                Vector2 hand=holder.Feet+new Vector2(reach,-handHeight);
                center=Vector2.Lerp(hand,new Vector2(564,384),Ease(0,.48f,cakePass));
                center=Vector2.Lerp(center,new Vector2(529,323),Ease(.59f,1,cakePass));
            }
            cookieTray.transform.position = World(center);
            float width = graceCarries ? .38f : carried ? .27f : currentRoom == Room.Parlor ? .35f : .41f;
            cookieTray.transform.localScale = new Vector3(width, graceCarries ? .24f : carried ? .13f : .19f, 1);
            cookieTray.sortingOrder = graceCarries && cakePass>.1f ? Mathf.Max(holder.Renderer.sortingOrder,dadInRoom.sortingOrder)+1 :
                carried ? holder.Renderer.sortingOrder+(graceCarries && grace.View.Forward.y>.5f ? -1 : 1) : 3;
            enamel.SetFloat("_RemoveLargest", largestServed ? 1 : 0);
        }

        static int CountFinds(int bits) => (bits & 1) + ((bits >> 1) & 1) + ((bits >> 2) & 1);

        string Objective()
        {
            if (InNewStory) return StoryObjective();
            if (whenGrandmaArrives != null) return "Wait for Grandma at the doorway.";
            switch (chapter)
            {
                case Chapter.Bedroom: return "Open Grandma’s box.";
                case Chapter.MeetGrandma: return "Ask Grandma how you can help.";
                case Chapter.Ingredients:
                    if (!flourSetOut) return (ingredients & FlourBit) == 0 ?
                        "Help Grandma: find flour in the left cupboard." : "Bring the flour to the recipe book.";
                    return ingredients == AllIngredients ? "Bring the ingredients to the recipe." : "Gather the ingredients.";
                case Chapter.Cards: return cards == AllCards ? "Put Dad’s cards in order at the recipe." :
                    $"Cards {CountFinds(cards)}/3 · " + ((cards & 1) == 0 ? "Check beside the bowl." :
                    (cards & 2) == 0 ? "Check the oven counter." : "Check the fridge door.");
                case Chapter.Baking: return BakingHint();
                case Chapter.Tray: return "Pick up the blue serving tray.";
                case Chapter.FirstCollapse: return "Bring the cookies to the living room.";
                case Chapter.FindDoor: return currentRoom == Room.Kitchen ? "Try the doorway again." : "Find the living room.";
                case Chapter.ReturnForGrandma:
                    if (currentRoom == Room.Parlor) return "Go back through the doorway for Grandma.";
                    if (currentRoom == Room.Hall) return "Return to the kitchen for Grandma.";
                    return "Offer Grandma your hand.";
                case Chapter.Escort:
                    return currentRoom == Room.Kitchen ? "Lead Grandma to the hallway." : "Take Grandma to the living room.";
                case Chapter.Finished: return "Chapter complete   ·   R to replay   /   Esc for title";
                default: return "By the Blue Curtains";
            }
        }

        static void Tint(Rect rect, Color color)
        {
            Color previous = GUI.color;
            GUI.color = color;
            GUI.DrawTexture(rect, Texture2D.whiteTexture);
            GUI.color = previous;
        }

        static void Panel(Rect bounds)
        {
            var previous = GUI.color;
            GUI.color = new Color(.073f, .093f, .092f, .95f);
            GUI.DrawTexture(bounds, Texture2D.whiteTexture);
            GUI.color = new Color(.76f, .60f, .33f);
            GUI.DrawTexture(new Rect(bounds.x, bounds.y, 2f, bounds.height), Texture2D.whiteTexture);
            GUI.color = previous;
        }

        static void Label(Rect bounds, string value, int size, Color color)
        {
            var style = new GUIStyle(GUI.skin.label) {fontSize = size, wordWrap = true};
            style.normal.textColor = color;
            GUI.Label(bounds, value, style);
        }
    }
}
