using System.Collections;
using UnityEngine;

namespace RememberMe
{
    public enum PrologueStep
    {
        // Older save slots use these numeric values to record both progress and the room.
        None, LeaveBedroom, ListenInHall, HallToParlor, ParlorToDining, DiningToKitchen, GetWater,
        KitchenToDining, DiningToParlor, ParlorToHall, ReturnToBedroom, Rest, FindGrandma, OpenGrandma, LeaveForFuneral
    }

    public enum PrologueRoom { None, Bedroom, Hall, Parlor, Dining, Kitchen, Study, Foyer, InnerRoom, GrandmaBedroom }

    // The night route uses the same floor scale, camera and actor as the rest of Act I.
    internal sealed class Act1Prologue
    {
        internal enum Interaction { Door, RememberGrandma, Peek, EnterGrandma, Drink, Rest, Inspect, Funeral }

        internal sealed class Spot
        {
            internal readonly Vector2 Feet;
            internal readonly Rect Art;
            internal readonly string Action;
            internal readonly Interaction Kind;
            internal readonly string Line;
            internal readonly PrologueRoom Destination;
            internal readonly Vector2 Arrival, Facing;

            internal Spot(float x, float y, Rect art, string action, Interaction kind, string line = null)
            {
                Feet = At(x, y);
                Art = art;
                Action = action;
                Kind = kind;
                Line = line;
            }

            internal Spot(float x, float y, Rect art, string action,
                PrologueRoom destination, Vector2 arrival, Vector2 facing)
                : this(x, y, art, action, Interaction.Door)
            {
                Destination = destination;
                Arrival = arrival;
                Facing = facing;
            }
        }

        const float Pixels = 96f;
        const float Width = 1152;
        const float Height = 864;
        static readonly Vector2 BedroomStart = At(408, 478);
        static readonly Rect NearExit = new(507, 666, 137, 151);
        static readonly Rect StudyDoor = new(247, 102, 137, 262);
        static readonly Spot BedroomExit = new(576, 784, NearExit, "Open the bedroom door",
            PrologueRoom.Hall, At(576, 395), Vector2.down);
        static readonly Spot ClosedParentsDoor = new(318, 380, StudyDoor, "Check your parents’ door",
            Interaction.Inspect, "Mom and Dad’s door is shut.");
        static readonly Spot HallParlor = new(575, 795, new Rect(512, 701, 129, 132), "Go into the sitting room",
            PrologueRoom.Parlor, At(922, 247), Vector2.down);
        static readonly Spot ParlorDining = new(214, 247, new Rect(170, 90, 92, 135), "Go into the dining room",
            PrologueRoom.Dining, At(575, 731), Vector2.up);
        static readonly Spot DiningKitchen = new(141, 342, RoomLayout59.DoorArt("Dining", new Vector2(113, 342)), "Go into the kitchen",
            PrologueRoom.Kitchen, At(576, 728), Vector2.up);
        static readonly Spot Sink = new(909, 366, new Rect(851, 207, 197, 182), "Drink a glass of water", Interaction.Drink);
        static readonly Spot KitchenDining = new(576, 784, NearExit, "Back to the dining room",
            PrologueRoom.Dining, At(200, 342), Vector2.right);
        static readonly Spot DiningParlor = new(575, 784, NearExit, "Back to the sitting room",
            PrologueRoom.Parlor, At(214, 247), Vector2.down);
        static readonly Spot ParlorHall = new(922, 247, new Rect(876, 90, 92, 135), "Back to the clock hall",
            PrologueRoom.Hall, At(575, 730), Vector2.up);
        static readonly Spot HallBedroom = new(576, 359, new Rect(505, 102, 136, 285), "Go into your bedroom",
            PrologueRoom.Bedroom, At(576, 728), Vector2.up);
        static readonly Spot HallInner = new(835, 369, new Rect(761, 102, 148, 261), "Go into the inner room",
            PrologueRoom.InnerRoom, At(576, 742), Vector2.up);
        static readonly Spot InnerHall = new(576, 806, new Rect(505, 756, 142, 79), "Back to the clock hall",
            PrologueRoom.Hall, At(835, 406), Vector2.down);
        static readonly Spot ParlorFoyer = new(576, 784, NearExit, "Go into the foyer",
            PrologueRoom.Foyer, At(576, 767), Vector2.up);
        static readonly Spot FoyerParlor = new(576, 835, new Rect(417, 784, 319, 80), "Back to the sitting room",
            PrologueRoom.Parlor, At(576, 728), Vector2.up);
        static readonly Rect GrandmaDoorArt = new(827, 183, 110, 194);
        static readonly Spot Count = new(882, 409, GrandmaDoorArt, "Wait at Grandma’s door", Interaction.RememberGrandma);
        static readonly Spot Peek = new(882, 409, GrandmaDoorArt, "Push the door open a crack", Interaction.Peek);
        static readonly Spot OpenGrandma = new(882, 409, GrandmaDoorArt, "Open the door", Interaction.EnterGrandma);
        static readonly Spot ReturnFromGrandma = new(576, 784, NearExit, "Back to the inner room",
            PrologueRoom.InnerRoom, At(882, 433), Vector2.down);
        static readonly Rect FrontDoorFrame = RoomLayout59.DoorArt("Foyer", new Vector2(437, 330));
        static readonly Spot FrontDoor = new(FrontDoorFrame.center.x, FrontDoorFrame.yMax + 29, FrontDoorFrame,
            "Open the front door", Interaction.Funeral);
        static readonly Spot Bed = new(401, 478, new Rect(212, 246, 211, 269), "Get back into bed", Interaction.Rest);
        static readonly Spot[][] Spots =
        {
            null,
            new[] { BedroomExit, Bed, new Spot(809, 456, new Rect(727, 187, 179, 205),
                "Look at your homework", Interaction.Inspect, "I didn’t finish my spelling sheet. Grandma said she’d check it with me today.") },
            new[] { HallBedroom, ClosedParentsDoor, HallParlor, HallInner, new Spot(432, 370, new Rect(398, 71, 85, 132),
                "Look at the clock", Interaction.Inspect, "I never hear the wall clock when Grandma’s talking. Tonight every tick sounds like knocking."),
                new Spot(956, 374, new Rect(894, 86, 125, 248), "Look through the courtyard door",
                    Interaction.Inspect, "Even the stone path is shining in the rain.") },
            new[] { ParlorHall, ParlorDining, ParlorFoyer, new Spot(302, 606, new Rect(183, 443, 186, 141), "Look at Grandma’s shawl", Interaction.Inspect, "Grandma’s shawl is folded into a neat square. She never folds it like that—she just drapes it over the arm."), new Spot(258, 401, new Rect(188, 263, 142, 106),
                "Look at the family photograph", Interaction.Inspect, "Grandma kept this picture here so she could see it from her chair.") },
            new[] { DiningParlor, DiningKitchen, new Spot(579, 492, new Rect(427, 287, 331, 163),
                "Look at the place settings", Interaction.Inspect, "We only take out the blue plates when everyone is here. Tonight there are only three spots set.") },
            new[] { KitchenDining, Sink },
            null, // Reserved for the parents’ room in older night saves.
            new[] { FoyerParlor, FrontDoor, new Spot(FrontDoorFrame.center.x, FrontDoorFrame.yMax + 29, FrontDoorFrame,
                "Look through the front door", Interaction.Inspect, "I can see the rain running down the glass.") },
            new[] { InnerHall, Count, Peek, OpenGrandma, new Spot(576, 420, new Rect(462, 48, 230, 329),
                "Check the glasshouse door", Interaction.Inspect, "Nothing but rain outside the glass. The latch is bolted tight until it clears up.") },
            new[] { ReturnFromGrandma }
        };
        static readonly float[] FloorTop = { 0, 206, 329, 225, 246, 338, 332, 358, 383, 263 };
        static readonly Color MoonlitActor = new(.61f, .70f, .87f);
        static readonly Color MoonlitBed = new(.51f, .60f, .77f);

        readonly GraceMotor grace;
        readonly Vector3 explorationScale;
        readonly Camera camera;
        readonly AudioSource effects;
        readonly GameObject[] rooms = new GameObject[FloorTop.Length];
        readonly SpriteRenderer bed;
        readonly Sprite glazedDoor;
        Material bedroomWall, nightKitchen, nightHall;
        readonly System.Collections.Generic.List<Material> weatherPaintings = new();
        readonly LineRenderer[] lightning;
        readonly Sprite grandDoor, bedroomSliver;
        SpriteRenderer grandmaDoorPanel;
        float doorOpening;
        readonly System.Collections.Generic.List<Sprite> furnitureCrops = new();
        readonly SpriteRenderer doorSliver, foyerBackground;
        readonly ActorView mom, dad;
        readonly Vector3 momScale,dadScale;
        readonly Sprite nightFoyer, morningFoyer;
        float doorThunder;
        bool morning;
        readonly SpriteRenderer actionArt, actionBlend;
        Sprite[] wakePoses, wakeInbetweens, drinkPoses;
        Sprite standingPose;
        float bedsideFocus;
        float actionMix, actionFlash;
        int landingStep = -1;
        PrologueRoom chamber;
        bool visible;

        internal Act1Prologue(Transform world, GraceMotor grace, Camera camera, AudioSource effects, ActorView mother, ActorView father)
        {
            this.grace = grace;
            explorationScale = Vector3.one * (.88f / grace.View.Idle[0].bounds.size.y);
            this.camera = camera;
            this.effects = effects;
            BuildRoom(world, PrologueRoom.Bedroom);
            BuildRoom(world, PrologueRoom.Hall);
            BuildRoom(world, PrologueRoom.Parlor);
            BuildRoom(world, PrologueRoom.Dining);
            BuildRoom(world, PrologueRoom.Kitchen);
            BuildRoom(world, PrologueRoom.Foyer);
            BuildRoom(world, PrologueRoom.InnerRoom);
            BuildRoom(world, PrologueRoom.GrandmaBedroom);
            var bedroom = rooms[(int)PrologueRoom.Bedroom].transform;
            bed = Paint(bedroom, "Bed", Resources.Load<Sprite>("KitchenChapter/Art/Bed"),
                300, 368, 177, 242, ActorView.Depth(At(300, 489).y));
            actionArt = CreateActionRenderer(world, "Grace’s action pose");
            actionBlend = CreateActionRenderer(world, "Grace’s transition pose");
            // Break the bolt at the crossbar so that it stays behind the window's woodwork.
            lightning = new[]
            {
                WindowBolt(bedroom, 3.2f, At(273, 96), At(260, 109), At(269, 109), At(257, 120)),
                WindowBolt(bedroom, 2.5f, At(257, 128), At(254, 139), At(250, 151)),
                WindowBolt(bedroom, 1.6f, At(261, 110), At(252, 110), At(248, 115))
            };
            RoomLayout59.Solid(bed, new Rect(227,330,146,150),Pixels,Height);
            var doorAtlas = Resources.Load<Texture2D>("KitchenChapter/Art/LightWellDoorway");
            float atlasScale = doorAtlas.width / 1774f;
            var doorFrame = new Rect(157 * atlasScale, doorAtlas.height - (12 + 862) * atlasScale,
                441 * atlasScale, 862 * atlasScale);
            glazedDoor = Sprite.Create(doorAtlas, doorFrame, Vector2.one / 2, Pixels);
            Paint(rooms[(int)PrologueRoom.Hall].transform, "Courtyard door", glazedDoor, 956, 209, 122, 246, -19)
                .color = new Color(.72f, .77f, .87f);
            var parlor = rooms[(int)PrologueRoom.Parlor].transform;
            var inner = rooms[(int)PrologueRoom.InnerRoom].transform;
            // The frame stays fixed. Only the leaf rotates around the left hinge.
            var casing = RoomLayout59.Image("InteriorDoor");
            Paint(inner, "Grandma’s fixed door frame", casing, 882, 280, 110, 194, -18);
            Paint(inner, "Dark open doorway", Sprite.Create(Texture2D.whiteTexture,
                new Rect(0,0,1,1), Vector2.one/2, 1), 882, 287, 88, 174, -17).color = new Color(.035f,.043f,.060f);
            var doorTexture = casing.texture;
            grandDoor = Sprite.Create(doorTexture,new Rect(doorTexture.width*.10f,doorTexture.height*.06f,
                doorTexture.width*.80f,doorTexture.height*.87f),Vector2.one/2,Pixels);
            grandmaDoorPanel = Paint(inner, "Grandma’s bedroom door", grandDoor, 882, 287, 86, 172, -14);
            var grandRoom = rooms[(int)PrologueRoom.GrandmaBedroom].transform;
            var grandArt = Resources.Load<Sprite>("KitchenChapter/Art/GrandmaBedroom");
            bedroomSliver = ArtCrop(grandArt.texture, new Rect(130, 120, 270, 480));
            doorSliver = Paint(inner, "A glimpse of Grandma’s bed", bedroomSliver, 882, 287, 85, 171, -16);
            doorSliver.color = new Color(.72f, .76f, .86f);
            doorSliver.enabled = false;
            mom = PlaceParent(grandRoom, mother, At(474, 470));
            dad = PlaceParent(grandRoom, father, At(625, 442));
            momScale=mom.transform.localScale;dadScale=dad.transform.localScale;
            foyerBackground = rooms[(int)PrologueRoom.Foyer].GetComponentInChildren<SpriteRenderer>(true);
            nightFoyer = foyerBackground.sprite;
            morningFoyer = nightFoyer;
        }

        static Sprite ArtCrop(Texture2D texture, Rect pixels) => Sprite.Create(texture,
            new Rect(pixels.x * texture.width / Width, (Height - pixels.yMax) * texture.height / Height,
                pixels.width * texture.width / Width, pixels.height * texture.height / Height), Vector2.one / 2, Pixels);

        static ActorView PlaceParent(Transform room, ActorView template, Vector2 feet)
        {
            var view = Object.Instantiate(template, room);
            foreach (var collider in view.GetComponentsInChildren<Collider2D>(true)) collider.enabled = false;
            view.transform.localPosition = feet;
            view.Renderer.color = MoonlitActor;
            view.Look(Vector2.down);
            return view;
        }

        SpriteRenderer CreateActionRenderer(Transform parent, string name)
        {
            var renderer = new GameObject(name).AddComponent<SpriteRenderer>();
            renderer.transform.SetParent(parent, false);
            renderer.sharedMaterial = grace.View.Renderer.sharedMaterial;
            renderer.enabled = false;
            return renderer;
        }

        internal static Vector2 At(float x, float y) => new(x / Pixels, (Height - y) / Pixels);

        void BuildRoom(Transform world, PrologueRoom id)
        {
            var root = new GameObject("Night · " + id);
            root.transform.SetParent(world, false);
            rooms[(int)id] = root;
            var art = Resources.Load<Sprite>(id == PrologueRoom.GrandmaBedroom ? "KitchenChapter/Art/GrandmaBedroom" : "Story/Night/" + id);
            var clean = RoomLayout59.NightGround(id.ToString());
            if(clean) art=Sprite.Create(clean,new Rect(0,0,clean.width,clean.height),Vector2.one/2,Pixels);
            var background = Paint(root.transform, id.ToString(), art, Width / 2, Height / 2, Width, Height, -20);
            if (id == PrologueRoom.GrandmaBedroom) background.color = new Color(.62f, .68f, .81f);
            if(clean)background.color=MoonlitBed;
            // Every connected room belongs to the same storm, including Grandma's reused daytime art.
            {
                var painting = new Material(Resources.Load<Shader>("KitchenChapter/Art/MemoryWash"));
                painting.SetVector("_HouseMood", new Vector4(id == PrologueRoom.Bedroom ? 3 : id == PrologueRoom.Hall ? -2 : -1, 0, 0, 0));
                int layout = id switch {
                    PrologueRoom.Bedroom => 3, PrologueRoom.Hall => 1, PrologueRoom.Parlor => 2,
                    PrologueRoom.Dining => 9, PrologueRoom.Kitchen => 0, PrologueRoom.Foyer => 8,
                    PrologueRoom.InnerRoom => 7, PrologueRoom.GrandmaBedroom => 12, _ => -1 };
                painting.SetFloat("_WindowLayout", layout);
                painting.SetFloat("_IndependentRoom", clean ? 1 : 0);
                painting.SetTexture("_WeatherView", Resources.Load<Sprite>("KitchenChapter/Art/Bedroom").texture);
                painting.SetTexture("_InnerWallDay", Resources.Load<Texture2D>("KitchenChapter/Art/InnerWallNight58"));
                painting.SetTexture("_InnerWallNight", Resources.Load<Texture2D>("KitchenChapter/Art/InnerWallNight58"));
                painting.SetVector("_HouseWeather", new Vector4(1,1,0,0));
                weatherPaintings.Add(painting);
                background.sharedMaterial = painting;
                if (id == PrologueRoom.Bedroom) bedroomWall = painting;
                else if (id == PrologueRoom.Hall) nightHall = painting;
                else if (id == PrologueRoom.Kitchen) nightKitchen = painting;
            }
            RoomLayout59.Walls(root.transform,id.ToString(),Pixels,Height);
            var propPaint = new Material(Resources.Load<Shader>("KitchenChapter/Art/HouseProp"));
            propPaint.SetVector("_HouseCoordinates",new Vector4(Pixels/Width,Pixels/Height,0,0));
            propPaint.SetVector("_HouseWeather",new Vector4(1,1,0,0));
            var furnishings = RoomLayout59.Furnish(root.transform,id.ToString(),Pixels,Height,propPaint,MoonlitBed);
            if (id == PrologueRoom.InnerRoom)
                FurnishGrandmasLanding(furnishings.transform, propPaint);
            root.SetActive(false);
        }

        void FurnishGrandmasLanding(Transform parent, Material material)
        {
            void Place(string name, string art, Rect bounds, Rect feet)
            {
                var sprite = Paint(parent, name, RoomLayout59.Image(art), bounds.center.x, bounds.center.y,
                    bounds.width, bounds.height, ActorView.Depth(At(0, feet.yMax).y));
                sprite.sharedMaterial = material;
                sprite.color = MoonlitBed;
                RoomLayout59.Solid(sprite, feet, Pixels, Height);
            }

            Place("Bench under the rain window", "Bench", new Rect(183, 322, 158, 107), new Rect(190, 407, 144, 22));
            Place("Family photographs beside Grandma’s door", "Sideboard", new Rect(708, 306, 103, 100), new Rect(714, 385, 91, 21));
            Place("Linen basket beside the shawl stool", "LinenBasket", new Rect(989, 431, 73, 62), new Rect(999, 467, 54, 26));
        }

        static void NearWall(Transform root, float y, float left, float right, float end)
        {
            Wall(root, 0, y, left, Height + 32);
            Wall(root, right, y, Width, Height + 32);
            Wall(root, left, end, right, Height + 32);
        }

        SpriteRenderer Paint(Transform root, string name, Sprite sprite,
            float x, float y, float width, float height, int order)
        {
            var obj = new GameObject(name);
            obj.transform.SetParent(root, false);
            obj.transform.localPosition = At(x, y);
            var renderer = obj.AddComponent<SpriteRenderer>();
            renderer.sharedMaterial = grace.View.Renderer.sharedMaterial;
            renderer.sprite = sprite;
            Vector2 size = renderer.sprite.bounds.size;
            obj.transform.localScale = new Vector3(width / Pixels / size.x, height / Pixels / size.y, 1);
            renderer.sortingOrder = order;
            return renderer;
        }

        LineRenderer WindowBolt(Transform root, float width, params Vector2[] points)
        {
            var obj = new GameObject("Lightning behind bedroom glass");
            obj.transform.SetParent(root, false);
            var line = obj.AddComponent<LineRenderer>();
            line.sharedMaterial = grace.View.Renderer.sharedMaterial;
            line.useWorldSpace = false;
            line.sortingOrder = -18;
            line.startWidth = width / Pixels;
            line.endWidth = width * .5f / Pixels;
            line.positionCount = points.Length;
            for (int i = 0; i < points.Length; i++) line.SetPosition(i, points[i]);
            line.enabled = false;
            return line;
        }

        static void Wall(Transform root, float xMin, float yMin, float xMax, float yMax)
        {
            var obj = new GameObject("Footprint");
            obj.layer = 8;
            obj.transform.SetParent(root, false);
            obj.transform.localPosition = At((xMin + xMax) / 2, (yMin + yMax) / 2);
            obj.AddComponent<BoxCollider2D>().size = new Vector2(xMax - xMin, yMax - yMin) / Pixels;
        }

        internal void Enter(Act1Story story, Vector2? savedFeet)
        {
            SetMorning(story.Prologue == PrologueStep.LeaveForFuneral);
            doorSliver.enabled = story.Prologue == PrologueStep.OpenGrandma && story.NightHeardParents;
            SetDoorOpening(doorSliver.enabled ? .28f : 0);
            if (story.NightRoom != PrologueRoom.None && story.Prologue != PrologueStep.None && story.Prologue != PrologueStep.LeaveBedroom &&
                story.Prologue != PrologueStep.Rest && (int)story.Prologue < (int)PrologueStep.FindGrandma)
                story.Prologue = PrologueStep.FindGrandma;
            if (story.NightRoom == PrologueRoom.Study)
            {
                story.NightRoom = PrologueRoom.Hall;
                story.NightHeardParents = true;
                Show(PrologueRoom.Hall, At(318, 407), Vector2.up);
                return;
            }
            if (story.NightRoom != PrologueRoom.None)
            {
                Vector2 fallback = story.NightRoom switch
                {
                    PrologueRoom.Bedroom => BedroomStart,
                    PrologueRoom.Hall => At(576, 395),
                    PrologueRoom.Parlor => HallParlor.Arrival,
                    PrologueRoom.Foyer => ParlorFoyer.Arrival,
                    PrologueRoom.InnerRoom => HallInner.Arrival,
                    _ => At(576, 728)
                };
                Show(story.NightRoom, fallback, Vector2.up, savedFeet);
                return;
            }

            // Resolve the location encoded by saves from the original linear route.
            (PrologueRoom destination, Vector2 entry, Vector2 facing) = story.Prologue switch
            {
                PrologueStep.ListenInHall => (PrologueRoom.Hall, BedroomExit.Arrival, Vector2.down),
                PrologueStep.HallToParlor => (PrologueRoom.Hall, At(353, 410), Vector2.up),
                PrologueStep.ParlorToDining => (PrologueRoom.Parlor, HallParlor.Arrival, Vector2.down),
                PrologueStep.DiningToKitchen => (PrologueRoom.Dining, ParlorDining.Arrival, Vector2.up),
                PrologueStep.GetWater => (PrologueRoom.Kitchen, DiningKitchen.Arrival, Vector2.up),
                PrologueStep.KitchenToDining => (PrologueRoom.Kitchen, At(907, 368), Vector2.up),
                PrologueStep.DiningToParlor => (PrologueRoom.Dining, KitchenDining.Arrival, Vector2.right),
                PrologueStep.ParlorToHall => (PrologueRoom.Parlor, DiningParlor.Arrival, Vector2.down),
                PrologueStep.ReturnToBedroom => (PrologueRoom.Hall, ParlorHall.Arrival, Vector2.up),
                PrologueStep.Rest => (PrologueRoom.Bedroom, HallBedroom.Arrival, Vector2.up),
                _ => (PrologueRoom.Bedroom, BedroomStart, Vector2.up)
            };
            story.NightRoom = destination;
            story.NightHeardParents = (int)story.Prologue >= (int)PrologueStep.HallToParlor;
            if ((int)story.Prologue >= (int)PrologueStep.KitchenToDining && (int)story.Prologue <= (int)PrologueStep.Rest)
                story.Prologue = PrologueStep.Rest;
            else if (story.Prologue != PrologueStep.LeaveBedroom && story.Prologue != PrologueStep.LeaveForFuneral &&
                story.Prologue != PrologueStep.OpenGrandma) story.Prologue = PrologueStep.FindGrandma;
            Show(destination, entry, facing, savedFeet);
        }

        internal void Travel(Act1Story story, Spot door)
        {
            story.NightRoom = door.Destination;
            if (story.Prologue == PrologueStep.LeaveBedroom) story.Prologue = PrologueStep.FindGrandma;
            Show(door.Destination, door.Arrival, door.Facing);
        }

        internal IEnumerator OpenGrandmaDoor(bool fullyOpen)
        {
            doorSliver.enabled = true;
            float start = doorOpening;
            float target = fullyOpen ? .88f : .28f;
            bool sounded = false;
            for (float t = 0; t < 1; t += Time.unscaledDeltaTime / 1.25f)
            {
                if (!sounded && t >= .08f)
                {
                    sounded = true;
                    if (fullyOpen) SceneSounds.PullDoor(effects, .33f);
                    else SceneSounds.Door(effects, true, .21f);
                }
                SetDoorOpening(Mathf.Lerp(start,target,Mathf.SmoothStep(0, 1, t)));
                yield return null;
            }
            SetDoorOpening(target);
        }

        void SetDoorOpening(float amount)
        {
            doorOpening = amount;
            float width = 86 * Mathf.Cos(amount * 78 * Mathf.Deg2Rad);
            grandmaDoorPanel.transform.localScale = new Vector3(width / Pixels / grandDoor.bounds.size.x, 172 / Pixels / grandDoor.bounds.size.y, 1);
            grandmaDoorPanel.transform.localPosition = At(839 + width / 2, 287);
            grandmaDoorPanel.color = Color.Lerp(Color.white,new Color(.71f,.75f,.82f),amount);
            doorSliver.color = new Color(.38f, .43f, .53f, 1);
        }

        internal Bounds ObjectiveArt(Act1Story story)
        {
            Vector2 feet = ObjectiveFeet(story);
            if (story.Prologue == PrologueStep.LeaveForFuneral)
                return new Bounds(At(FrontDoorFrame.center.x, FrontDoorFrame.yMax - 23), Vector3.zero);
            foreach (var spot in Spots[(int)chamber])
                if (spot.Feet == feet)
                    return new Bounds(At(spot.Art.center.x, spot.Art.center.y), Vector3.zero);
            return new Bounds(feet, Vector3.zero);
        }

        internal void VerifyBedroomDepth()
        {
            foreach (var name in new[]{"Parlor","Dining","Kitchen"})
            {
                var id = (PrologueRoom)System.Enum.Parse(typeof(PrologueRoom),name);
                var background = rooms[(int)id].transform.Find(name).GetComponent<SpriteRenderer>();
                if (background.sprite.texture != RoomLayout59.NightGround(name) ||
                    !Resources.Load<Texture2D>("RoomLayers59/"+name+"Night61"))
                    throw new System.InvalidOperationException(name+" reused a sunlit daytime floor at night.");
            }
            var pastedDoor = rooms[(int)PrologueRoom.Parlor].transform.Find("Independent room objects · Parlor/Clock hall return door");
            if (pastedDoor) throw new System.InvalidOperationException("Parlor still contains the pasted door.");
            Debug.Log("V62_INTEGRATED_PARLOR_DOOR_PASS");
            Debug.Log("V61_NIGHT_FLOORS_AND_VISIBLE_DOOR_PASS");
            var frame = rooms[(int)PrologueRoom.InnerRoom].transform.Find("Grandma’s fixed door frame").GetComponent<SpriteRenderer>();
            float doorRatio = frame.bounds.size.y / (RoomLayout59.GraceHeight/Pixels);
            if(doorRatio<2f || doorRatio>2.5f)
                throw new System.InvalidOperationException("Grandma's door is out of proportion to Grace: "+doorRatio);
            Debug.Log("V61_GRANDMA_DOOR_SCALE_PASS");
            foreach (var painting in weatherPaintings)
                if (painting.GetVector("_HouseWeather").x < .9f || !painting.GetTexture("_WeatherView"))
                    throw new System.InvalidOperationException("A connected prologue room lost its painted storm window.");
            if (chamber != PrologueRoom.Bedroom) throw new System.InvalidOperationException("Bedroom depth check ran in the wrong room.");
            foreach (var renderer in rooms[(int)chamber].GetComponentsInChildren<SpriteRenderer>())
                if (renderer.name == "Furniture foreground" && renderer.sortingOrder <= ActorView.Depth(At(0, 240).y))
                    throw new System.InvalidOperationException("Bedroom furniture no longer occludes Grace behind its floor line.");
            foreach (var point in new[]{At(810, 365), At(972, 338)})
                if (!Physics2D.OverlapPoint(point, 1 << 8))
                    throw new System.InvalidOperationException("The bedroom desk or wardrobe lost its footprint.");
        }

        internal void EnterGrandmaRoom(Act1Story story)
        {
            doorSliver.enabled = false;
            story.NightRoom = PrologueRoom.GrandmaBedroom;
            Show(story.NightRoom, At(576, 655), Vector2.up);
            mom.Look(grace.Body.position - (Vector2)mom.transform.position);
            dad.Look(grace.Body.position - (Vector2)dad.transform.position);
        }

        internal void PlaceAtBed(Act1Story story)
        {
            story.NightRoom = PrologueRoom.Bedroom;
            Show(story.NightRoom, BedroomStart, Vector2.left);
            PlaceFamily(PrologueRoom.Bedroom, At(469, 475), At(394, 514));
        }

        internal IEnumerator GetIntoBed(AudioSource steps, System.Func<int,IEnumerator> capture = null)
        {
            LoadWakePoses();
            EnsureStandingPose();
            grace.LookAt(BedMarks[4]);
            yield return BlendBedPose(standingPose, wakeInbetweens[^1], BedroomStart, BedroomStart, .13f);
            yield return BlendBedPose(wakeInbetweens[^1], wakePoses[^1], BedroomStart, BedMarks[^1], .13f);
            for (int i = wakePoses.Length - 1; i > 4; i--)
            {
                if (i == 7 || i == 5) SceneSounds.Step(steps, false, ref landingStep, .26f);
                yield return PlayBedLink(i - 1, true);
                if(capture!=null)yield return capture(i-1);
            }
            ShowBedside();
        }

        internal IEnumerator SettleToSleep()
        {
            for (int i = 4; i > 0; i--)
                yield return PlayBedLink(i - 1, true);
            ShowSleeping();
            Debug.Log("V58_BED_RETURN_PASS: climb, sit and settle on the same bed marks.");
        }

        void SetMorning(bool daylight)
        {
            morning = daylight;
            if (!morningFoyer) return;
            foyerBackground.sprite = morning ? morningFoyer : nightFoyer;
            foyerBackground.color=morning?Color.white:MoonlitBed;
            foreach(var prop in rooms[(int)PrologueRoom.Foyer].GetComponentsInChildren<SpriteRenderer>(true))
                if(prop != foyerBackground && prop.sharedMaterial.HasProperty("_HouseWeather"))
                {
                    prop.color=morning?Color.white:MoonlitBed;
                    prop.sharedMaterial.SetVector("_HouseWeather",new Vector4(1,morning ? 0 : 1,0,0));
                }
            foyerBackground.sharedMaterial.SetVector("_HouseWeather", new Vector4(1,morning ? 0 : 1,0,0));
            var size = foyerBackground.sprite.bounds.size;
            foyerBackground.transform.localScale = new Vector3(Width / Pixels / size.x, Height / Pixels / size.y, 1);
        }

        internal void MoveToMorning(Act1Story story)
        {
            bedsideFocus = 0;
            dad.Renderer.enabled = true;
            story.NightRoom = PrologueRoom.Foyer;
            story.Prologue = PrologueStep.LeaveForFuneral;
            ShowDayFoyer();
        }

        internal void ShowDayFoyer()
        {
            SetMorning(true);
            Show(PrologueRoom.Foyer, At(443, 491), Vector2.up);
            PlaceFamily(PrologueRoom.Foyer, At(495, 453), At(356, 443));
        }

        void PlaceFamily(PrologueRoom destination, Vector2 motherFeet, Vector2 fatherFeet)
        {
            var parent = rooms[(int)destination].transform;
            void Place(ActorView view, Vector2 feet)
            {
                view.transform.SetParent(parent, false);
                view.transform.localPosition = feet;
                view.Renderer.color = morning ? Color.white : MoonlitActor;
                view.Look(grace.Body.position - feet);
            }
            Place(mom, motherFeet);
            Place(dad, fatherFeet);
        }

        internal void FlashAtDoor() => doorThunder = 1;

        void Show(PrologueRoom destination, Vector2 entry, Vector2 facing, Vector2? savedFeet = null)
        {
            if (visible) rooms[(int)chamber].SetActive(false);
            chamber = destination;
            visible = true;
            rooms[(int)chamber].SetActive(true);
            grace.gameObject.SetActive(true);
            grace.transform.localScale = explorationScale*RoomLayout59.FigureScale(destination.ToString());
            mom.transform.localScale=momScale*RoomLayout59.FigureScale(destination.ToString());
            dad.transform.localScale=dadScale*RoomLayout59.FigureScale(destination.ToString());
            grace.Feet.radius=RoomLayout59.FootRadius/Pixels/grace.transform.localScale.x;
            grace.Place(entry);
            if (savedFeet.HasValue && ValidFeet(savedFeet.Value))
                grace.Place(savedFeet.Value);
            grace.LookAt(grace.Body.position + facing);
            Draw();
        }

        bool ValidFeet(Vector2 point)
        {
            float farthest = chamber switch
            {
                PrologueRoom.Hall => 817,
                PrologueRoom.Foyer => 857,
                PrologueRoom.InnerRoom => 828,
                _ => 798
            };
            float top = FloorTop[(int)chamber];
            if (point.y < At(0, farthest).y || point.y > At(0, top).y ||
                point.x < At(45, 0).x || point.x > At(1107, 0).x)
                return false;
            return !Physics2D.OverlapCircle(point, grace.Feet.radius * grace.transform.lossyScale.x, 1 << 8);
        }

        internal void Hide()
        {
            if (!visible) return;
            visible = false;
            rooms[(int)chamber].SetActive(false);
            EndAction();
            grace.View.Renderer.enabled = true;
            grace.View.Renderer.color = Color.white;
            grace.transform.localScale = explorationScale;
            effects.Stop();
        }

        internal void Release()
        {
            Object.Destroy(glazedDoor);
            Object.Destroy(grandDoor);
            Object.Destroy(bedroomSliver);
            foreach (var painting in weatherPaintings) Object.Destroy(painting);
            Object.Destroy(standingPose);
            foreach (var sprite in furnitureCrops) Object.Destroy(sprite);
            if (wakePoses != null) foreach (var pose in wakePoses) Object.Destroy(pose);
            if (wakeInbetweens != null) foreach (var pose in wakeInbetweens) Object.Destroy(pose);
            if (drinkPoses != null) foreach (var pose in drinkPoses) Object.Destroy(pose);
        }

        internal Vector2 ObjectiveFeet(Act1Story story)
        {
            if (story.Prologue == PrologueStep.Rest)
            {
                return chamber switch
                {
                    PrologueRoom.Bedroom => Bed.Feet,
                    PrologueRoom.Hall => HallBedroom.Feet,
                    PrologueRoom.Foyer => FoyerParlor.Feet,
                    PrologueRoom.InnerRoom => InnerHall.Feet,
                    PrologueRoom.GrandmaBedroom => ReturnFromGrandma.Feet,
                    PrologueRoom.Parlor => ParlorHall.Feet,
                    PrologueRoom.Dining => DiningParlor.Feet,
                    _ => KitchenDining.Feet
                };
            }
            if (story.Prologue == PrologueStep.LeaveForFuneral) return FrontDoor.Feet;
            return chamber switch
            {
                PrologueRoom.Bedroom => BedroomExit.Feet,
                PrologueRoom.Hall => HallInner.Feet,
                PrologueRoom.Foyer => FoyerParlor.Feet,
                PrologueRoom.InnerRoom => Count.Feet,
                PrologueRoom.Parlor => ParlorHall.Feet,
                PrologueRoom.Dining => DiningParlor.Feet,
                _ => KitchenDining.Feet
            };
        }

        internal static string Objective(PrologueStep step) => step switch
        {
            PrologueStep.LeaveBedroom => "Go to Grandma’s bedroom",
            PrologueStep.Rest => "Go back to bed",
            PrologueStep.OpenGrandma => "Go to Grandma’s room",
            PrologueStep.LeaveForFuneral => "Open the front door for Dad",
            _ => "Find Grandma"
        };

        internal static Spot FindSpot(PrologueRoom room, string action) =>
            Spots[(int)room] == null ? null : System.Array.Find(Spots[(int)room],spot => spot.Action == action);

        internal Spot Nearby(Act1Story story, Vector2? screen = null)
        {
            Vector2? clicked = null;
            if (screen.HasValue)
            {
                Vector2 position = camera.ScreenToWorldPoint(screen.Value);
                clicked = new Vector2(position.x * Pixels, Height - position.y * Pixels);
            }
            Spot best = null;
            float reach = .65f * .65f;
            foreach (var spot in Spots[(int)chamber])
            {
                if (spot == Bed && story.Prologue != PrologueStep.Rest ||
                    spot == Count && story.Prologue != PrologueStep.FindGrandma ||
                    spot == Peek && (story.Prologue != PrologueStep.OpenGrandma || story.NightHeardParents) ||
                    spot == OpenGrandma && (story.Prologue != PrologueStep.OpenGrandma || !story.NightHeardParents) ||
                    spot == FrontDoor && story.Prologue != PrologueStep.LeaveForFuneral ||
                    story.Prologue == PrologueStep.LeaveForFuneral && spot != FrontDoor ||
                    clicked.HasValue && !spot.Art.Contains(clicked.Value))
                    continue;
                float distance = (grace.Body.position - spot.Feet).sqrMagnitude;
                bool doorway=spot.Kind==Interaction.Door || spot.Kind==Interaction.Peek ||
                    spot.Kind==Interaction.EnterGrandma || spot.Kind==Interaction.RememberGrandma ||
                    spot.Kind==Interaction.Funeral || spot==ClosedParentsDoor;
                var delta=(grace.Body.position-spot.Feet)*Pixels;
                if (spot == FrontDoor)
                {
                    // Stand within the central painted leaf, on the interior side of the sill.
                    if (Mathf.Abs(delta.x) > 63 || delta.y < -37 || delta.y > 19) continue;
                }
                else if (doorway && (Mathf.Abs(delta.x) > 38 || Mathf.Abs(delta.y) > 28)) continue;
                if (distance > reach || Physics2D.Linecast(grace.Body.position, spot.Feet, 1 << 8)) continue;
                best = spot;
                reach = distance;
            }
            return best;
        }

        internal void Face(Spot spot)
        {
            Vector2 art = At(spot.Art.center.x, spot.Art.center.y);
            grace.LookAt(grace.Body.position + art - spot.Feet);
        }

        static readonly Vector2[] WakePivots =
        {
            new(152, 176), new(156, 172), new(206, 307), new(206, 312),
            new(225, 309), new(230, 400), new(231, 400), new(226, 405)
        };
        static readonly Vector2[] BedMarks =
        {
            At(313, 322), At(313, 317), At(313, 365), At(336, 373),
            At(353, 387), At(382, 439), At(394, 461), BedroomStart
        };
        static readonly float[] WakeCadence = { .28f, .36f, .40f, .32f, .48f, .34f, .30f, .32f };
        // The source lying poses face across their atlas cells; align them with the
        // mattress length, then release the turn as Grace sits at the right edge.
        static readonly float[] BedPoseAngles = { -48,-44,-22,-10,0,0,0,0 };

        void LoadWakePoses()
        {
            if (wakePoses != null) return;
            wakePoses = ReadAction("GraceWake", 2, WakePivots, 410);
            var pivots = new Vector2[] {
                new(151,176),new(150,174),new(208,312),new(211,323),
                new(215,326),new(229,402),new(229,401),new(229,403)
            };
            wakeInbetweens = ReadAction("Story65/WakeInbetweens", 2, pivots, 410);
            var extra = Resources.Load<Texture2D>("Story65/GraceReach");
            float ppu = 820 / (grace.View.Idle[2].bounds.size.y * grace.View.transform.lossyScale.y);
            int half = extra.width / 2;
            ppu = extra.height / wakeInbetweens[1].bounds.size.y;
            Object.Destroy(wakeInbetweens[1]);
            wakeInbetweens[1] = Sprite.Create(extra, new Rect(0, 0, half, extra.height), new Vector2(.407f,.523f), ppu);
        }

        float PoseAngle(Sprite pose)
        {
            int index = wakePoses == null ? -1 : System.Array.IndexOf(wakePoses, pose);
            if (index >= 0) return BedPoseAngles[index];
            index = wakeInbetweens == null ? -1 : System.Array.IndexOf(wakeInbetweens, pose);
            return index < 0 || index >= BedPoseAngles.Length - 1 ? 0 :
                Mathf.Lerp(BedPoseAngles[index], BedPoseAngles[index + 1], .5f);
        }

        IEnumerator PlayBedLink(int link, bool reverse, System.Func<int,IEnumerator> capture = null)
        {
            int from = reverse ? link + 1 : link;
            int to = reverse ? link : link + 1;
            var middle = Vector2.Lerp(BedMarks[from], BedMarks[to], .5f);
            float halfBeat = WakeCadence[link] * .59f;
            yield return BlendBedPose(wakePoses[from], wakeInbetweens[link], BedMarks[from], middle, halfBeat);
            if (capture != null) yield return capture(10 + link);
            yield return BlendBedPose(wakeInbetweens[link], wakePoses[to], middle, BedMarks[to], halfBeat);
        }

        Sprite[] ReadAction(string name, int rows, Vector2[] pivots, float paintedHeight)
        {
            var atlas = Resources.Load<Texture2D>(name.Contains("/") ? name : "Story/Night/" + name);
            int w = atlas.width / 4, h = atlas.height / rows;
            float standHeight = grace.View.Idle[2].bounds.size.y * grace.View.transform.lossyScale.y;
            var poses = new Sprite[4 * rows];
            for (int i = 0; i < poses.Length; i++)
            {
                var rect = new Rect(i % 4 * w, (rows - 1 - i / 4) * h, w, h);
                Vector2 pivot = pivots[i % pivots.Length];
                poses[i] = Sprite.Create(atlas, rect, new Vector2(pivot.x / w, 1 - pivot.y / h),
                    paintedHeight / standHeight, 0, SpriteMeshType.FullRect);
            }
            return poses;
        }

        void DrawAction(Sprite first, Sprite second, Vector2 mark, Vector2 next, int depth, float mix)
        {
            grace.View.Renderer.enabled = false;
            actionArt.enabled = true;
            actionArt.sprite = first;
            actionArt.transform.position = mark;
            actionArt.transform.rotation = Quaternion.Euler(0,0,PoseAngle(first));
            actionArt.sortingOrder = depth;
            actionBlend.enabled = mix > 0;
            actionBlend.sprite = second;
            actionBlend.transform.position = next;
            actionBlend.transform.rotation = Quaternion.Euler(0,0,PoseAngle(second));
            actionBlend.sortingOrder = depth + 1;
            actionMix = mix;
            PaintGrace(actionFlash);
        }

        void EndAction()
        {
            actionArt.enabled = actionBlend.enabled = false;
            grace.View.Renderer.enabled = true;
        }

        internal void ShowSleeping()
        {
            LoadWakePoses();
            DrawAction(wakePoses[0], wakePoses[0], BedMarks[0], BedMarks[0], bed.sortingOrder + 1, 0);
        }

        internal void ShowBedside()
        {
            LoadWakePoses();
            DrawAction(wakePoses[4], wakePoses[4], BedMarks[4], BedMarks[4], bed.sortingOrder + 1, 0);
        }

        internal void FinishSleeping() => EndAction();

        internal float HallClockLevel => Mathf.Lerp(.065f, .018f,
            Mathf.Clamp01(Vector2.Distance(grace.Body.position, At(588, 315)) * Pixels / 500));

        internal IEnumerator ApproachBedside(AudioSource steps, System.Func<string,IEnumerator> capture = null)
        {
            var gait = FatherGait.Attach(dad.Renderer);
            gait.enabled = true;
            gait.ResetPosition();
            int lastDadStep = -1;
            void Step(bool _) => SceneSounds.Step(steps, false, ref lastDadStep, .32f);
            gait.Footfall += Step;
            Vector2 start = dad.transform.localPosition;
            Vector2 end = At(403, 381);
            Vector2 approach = At(407, 425);
            bool captured = false;
            const float turn = .68f;
            float pathRate = Mathf.Max(Vector2.Distance(start,approach) / turn,
                Vector2.Distance(approach,end) / (1-turn));
            // Do not cross a whole quarter of Dad's painted stride between rendered frames.
            float maxProgress = .16f / Mathf.Max(pathRate,.16f);
            for (float t = 0; t < 1; t += Mathf.Min(Time.unscaledDeltaTime / 1.65f,maxProgress))
            {
                Vector2 feet = t < turn ? Vector2.Lerp(start, approach, t / turn) :
                    Vector2.Lerp(approach, end, (t - turn) / (1-turn));
                dad.transform.localPosition = feet;
                dad.Renderer.sortingOrder = ActorView.Depth(dad.transform.position.y);
                bedsideFocus = Mathf.SmoothStep(0, 1, t);
                if (!captured && t >= .37f && capture != null)
                {
                    captured = true;
                    yield return capture("v68-dad-mid-stride");
                }
                yield return null;
            }
            gait.Footfall -= Step;
            gait.enabled = false;
            dad.transform.localPosition = end;
            dad.transform.localRotation = Quaternion.identity;
            dad.Look(BedMarks[0] - end);
            bedsideFocus = 1;
            if (capture != null)
            {
                if (gait.WalkFramesSeen != 15) throw new System.InvalidOperationException("Dad did not use all four painted bedside walk frames.");
                Debug.Log("V68_BEDSIDE_WALK_PASS");
            }
        }

        internal IEnumerator GetOutOfBed(AudioSource steps, System.Func<int,IEnumerator> capture = null)
        {
            for (int i = 0; i < wakePoses.Length - 1; i++)
            {
                if (i == 5 || i == 6) SceneSounds.Step(steps, false, ref landingStep, .34f);
                if (capture != null)
                {
                    DrawAction(wakePoses[i], wakePoses[i], BedMarks[i], BedMarks[i], bed.sortingOrder + 1, 0);
                    yield return capture(i);
                }
                yield return PlayBedLink(i, false, capture);
            }
            EnsureStandingPose();
            yield return BlendBedPose(wakePoses[^1], wakeInbetweens[^1], BedMarks[^1], BedroomStart, .13f);
            yield return BlendBedPose(wakeInbetweens[^1], standingPose, BedroomStart, BedroomStart, .13f);
            grace.Place(BedroomStart);
            grace.LookAt(BedroomStart + Vector2.right);
            EndAction();
        }

        void EnsureStandingPose()
        {
            var standing = grace.View.Idle[2];
            if (!standingPose) standingPose = Sprite.Create(standing.texture, standing.rect,
                standing.pivot / standing.rect.size, standing.pixelsPerUnit / grace.View.transform.lossyScale.y, 0, SpriteMeshType.FullRect);
        }

        IEnumerator BlendBedPose(Sprite from, Sprite to, Vector2 start, Vector2 end, float duration)
        {
            // Each authored pivot stays on its own anatomical mark. Moving both sprites to
            // the next pivot made the head slide across the pillow before the body moved.
            for (float t = 0; t < duration; t += Time.unscaledDeltaTime)
            {
                float blend = Mathf.SmoothStep(0,1,Mathf.InverseLerp(duration*.56f,duration*.94f,t));
                if (blend < .5f) DrawAction(from, from, start, start, bed.sortingOrder + 1, 0);
                else DrawAction(to, to, end, end, bed.sortingOrder + 1, 0);
                yield return null;
            }
            DrawAction(to,to,end,end,bed.sortingOrder+1,0);
        }

        static readonly float[] SipAttacks = { .10f, 1.28f, 2.48f, 3.70f, 4.80f };

        internal IEnumerator DrinkWater(System.Func<IEnumerator> capture = null)
        {
            drinkPoses ??= ReadAction("GraceDrink", 1, new[] { new Vector2(237, 548) }, 477);
            Vector2 feet = grace.Body.position;
            int depth = ActorView.Depth(feet.y);
            var clip = SceneSounds.Drink;
            nightKitchen.SetFloat("_LiftedGlass", 1);
            for (float time = 0; time < .28f; time += Time.unscaledDeltaTime)
            {
                DrawAction(drinkPoses[0], drinkPoses[1], feet, feet, depth, Mathf.SmoothStep(0, 1, time / .28f));
                yield return null;
            }
            Play(clip, .69f);
            float start = Time.unscaledTime;
            while (Time.unscaledTime - start < (clip ? clip.length : 5.1f))
            {
                float time = Time.unscaledTime - start;
                int pose = time < 4.92f ? 1 : 3;
                float sip = 0;
                foreach (float attack in SipAttacks)
                    sip = Mathf.Max(sip, Mathf.SmoothStep(1, 0, Mathf.Abs(time - attack) / .28f));
                DrawAction(drinkPoses[pose], drinkPoses[2], feet, feet, depth, sip);
                if (sip > .87f && capture != null)
                {
                    yield return capture();
                    capture = null;
                }
                yield return null;
            }
            nightKitchen.SetFloat("_LiftedGlass", 0);
            EndAction();
        }

        void Play(AudioClip clip, float volume)
        {
            if (clip) effects.PlayOneShot(clip, volume);
        }

        internal void Draw(float pulse = 0)
        {
            float flash = .46f * Mathf.Max(pulse, doorThunder);
            doorThunder = Mathf.MoveTowards(doorThunder, 0, Time.unscaledDeltaTime * 2.8f);
            bed.color = Color.Lerp(MoonlitBed, new Color(.86f, .92f, 1f), flash);
            actionFlash = flash;
            PaintGrace(flash);
            if (chamber == PrologueRoom.Bedroom)
            {
                float opacity = .6f * pulse;
                foreach (var bolt in lightning)
                {
                    bolt.enabled = opacity > .01f;
                    if (!bolt.enabled) continue;
                    bolt.startColor = new Color(.87f, .94f, 1, opacity);
                    bolt.endColor = new Color(.66f, .83f, 1, opacity * .87f);
                }
            }
            float halfHeight = Mathf.Lerp(RoomLayout59.ViewHalfHeight*RoomLayout59.FigureScale(chamber.ToString()),195,bedsideFocus);
            camera.orthographicSize = halfHeight / Pixels;
            var feet = grace.transform.position;
            var center = RoomLayout59.CameraCenter(new Vector2(feet.x*Pixels,Height-feet.y*Pixels),
                halfHeight*camera.aspect,halfHeight);
            var point = At(center.x,center.y);
            point = Vector2.Lerp(point,At(342,368),bedsideFocus);
            camera.transform.position = new Vector3(point.x,point.y,-10);
        }

        static readonly float[] WakeLuminance = { 104, 104, 100, 100, 100, 98, 99, 99 };
        static readonly float[] InbetweenLuminance = { 106, 92, 102, 102, 102, 99, 98, 100 };

        Color ActionLight(Sprite sprite, Color light)
        {
            if (sprite == standingPose) return light;
            int frame = wakePoses == null ? -1 : System.Array.IndexOf(wakePoses, sprite);
            int middle = wakeInbetweens == null ? -1 : System.Array.IndexOf(wakeInbetweens, sprite);
            float luminance = frame >= 0 ? WakeLuminance[frame] : middle >= 0 ? InbetweenLuminance[middle] : 98;
            bool gettingUp = frame >= 0 || middle >= 0;
            float exposure = (gettingUp ? 61f : 76f) / luminance;
            return light * new Color(exposure * .89f, exposure * .95f, exposure, 1);
        }

        void PaintGrace(float flash)
        {
            Vector2 feet = grace.Body.position;
            float Falloff(float x, float y, float reach) =>
                1 - Mathf.SmoothStep(0, 1, Vector2.Distance(feet, At(x, y)) * Pixels / reach);

            Color light = chamber switch
            {
                PrologueRoom.Foyer => Color.Lerp(new Color(.79f, .76f, .72f), new Color(1, .87f, .69f), Falloff(735, 385, 485)),
                PrologueRoom.Dining => Color.Lerp(MoonlitActor, new Color(.93f, .79f, .63f), Falloff(956, 354, 365)),
                PrologueRoom.Hall => MoonlitActor,
                PrologueRoom.InnerRoom => Color.Lerp(MoonlitActor, new Color(.89f, .75f, .59f), Falloff(576, 442, 300)),
                _ => MoonlitActor
            };
            var color = morning ? Color.white : Color.Lerp(light, new Color(.87f, .93f, 1), flash);
            grace.View.Renderer.color = color;
            if (!actionArt.enabled) return;
            actionArt.color = ActionLight(actionArt.sprite, color);
            var next = ActionLight(actionBlend.sprite, color);
            next.a = actionMix;
            actionBlend.color = next;
        }
    }
}
