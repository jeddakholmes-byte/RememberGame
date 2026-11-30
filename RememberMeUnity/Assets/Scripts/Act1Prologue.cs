using UnityEngine;

namespace RememberMe
{
    public enum PrologueStep
    {
        // Older save slots use these numeric values to record both progress and the room.
        None, LeaveBedroom, ListenInHall, HallToParlor, ParlorToDining, DiningToKitchen, GetWater,
        KitchenToDining, DiningToParlor, ParlorToHall, ReturnToBedroom, Rest
    }

    public enum PrologueRoom { None, Bedroom, Hall, Parlor, Dining, Kitchen, Study, Foyer, InnerRoom }

    // The night route uses the same floor scale, camera and actor as the rest of Act I.
    internal sealed class Act1Prologue
    {
        internal enum Interaction { Door, Listen, Drink, Rest, Inspect, TalkToMom, TalkToDad }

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
        static readonly Vector2 MomFeet = At(613, 425);
        static readonly Vector2 DadFeet = At(944, 448);
        static readonly Rect NearExit = new(507, 666, 137, 151);
        static readonly Rect StudyDoor = new(247, 102, 137, 262);
        static readonly Spot BedroomExit = new(576, 751, NearExit, "Open the bedroom door",
            PrologueRoom.Hall, At(576, 395), Vector2.down);
        static readonly Spot HallStudy = new(318, 380, StudyDoor, "Go into the study",
            PrologueRoom.Study, At(576, 729), Vector2.up);
        static readonly Spot Listen = new(318, 380, StudyDoor, "Listen at the study door", Interaction.Listen);
        static readonly Spot HallParlor = new(575, 777, new Rect(512, 701, 129, 132), "Go into the sitting room",
            PrologueRoom.Parlor, At(852, 244), Vector2.down);
        static readonly Spot ParlorDining = new(214, 244, new Rect(150, 85, 116, 183), "Go into the dining room",
            PrologueRoom.Dining, At(575, 731), Vector2.up);
        static readonly Spot DiningKitchen = new(113, 342, new Rect(77, 252, 91, 164), "Go into the kitchen",
            PrologueRoom.Kitchen, At(576, 728), Vector2.up);
        static readonly Spot Sink = new(909, 366, new Rect(851, 207, 197, 182), "Drink a glass of water", Interaction.Drink);
        static readonly Spot KitchenDining = new(576, 751, NearExit, "Back to the dining room",
            PrologueRoom.Dining, At(156, 342), Vector2.right);
        static readonly Spot DiningParlor = new(575, 755, NearExit, "Back to the sitting room",
            PrologueRoom.Parlor, At(214, 244), Vector2.down);
        static readonly Spot ParlorHall = new(852, 244, new Rect(785, 86, 143, 174), "Back to the clock hall",
            PrologueRoom.Hall, At(575, 730), Vector2.up);
        static readonly Spot HallBedroom = new(576, 359, new Rect(505, 102, 136, 285), "Go into your bedroom",
            PrologueRoom.Bedroom, At(576, 728), Vector2.up);
        static readonly Spot StudyHall = new(576, 751, NearExit, "Back to the clock hall",
            PrologueRoom.Hall, At(318, 407), Vector2.down);
        static readonly Spot HallInner = new(835, 369, new Rect(761, 102, 148, 261), "Go into the inner room",
            PrologueRoom.InnerRoom, At(576, 742), Vector2.up);
        static readonly Spot InnerHall = new(576, 794, new Rect(505, 756, 142, 79), "Back to the clock hall",
            PrologueRoom.Hall, At(835, 406), Vector2.down);
        static readonly Spot ParlorFoyer = new(576, 751, NearExit, "Go into the foyer",
            PrologueRoom.Foyer, At(576, 767), Vector2.up);
        static readonly Spot FoyerParlor = new(576, 807, new Rect(417, 784, 319, 80), "Back to the sitting room",
            PrologueRoom.Parlor, At(576, 728), Vector2.up);
        static readonly Spot Bed = new(401, 478, new Rect(212, 246, 211, 269), "Get back into bed", Interaction.Rest);
        static readonly Spot[][] Spots =
        {
            null,
            new[] { BedroomExit, Bed, new Spot(809, 416, new Rect(727, 187, 179, 205),
                "Look at your homework", Interaction.Inspect, "I can finish it in the morning. Mom said I could leave it here tonight.") },
            new[] { HallBedroom, Listen, HallStudy, HallParlor, HallInner, new Spot(432, 370, new Rect(398, 71, 85, 132),
                "Look at the clock", Interaction.Inspect, "The clock sounds so loud when everyone’s asleep."),
                new Spot(956, 374, new Rect(894, 86, 125, 248), "Look through the courtyard door",
                    Interaction.Inspect, "Even the stone path is shining in the rain.") },
            new[] { ParlorHall, ParlorDining, ParlorFoyer, new Spot(258, 401, new Rect(188, 263, 142, 106),
                "Look at the family photograph", Interaction.Inspect, "Grandma kept this picture here so she could see it from her chair.") },
            new[] { DiningParlor, DiningKitchen, new Spot(579, 492, new Rect(427, 287, 331, 163),
                "Look at the place settings", Interaction.Inspect, "The blue plates only come out when we’re all home.") },
            new[] { KitchenDining, Sink, new Spot(532, 369, new Rect(476, 88, 118, 84),
                "Look at the kitchen photograph", Interaction.Inspect, "Grandma could always tell which one of them was Dad.") },
            new[] { StudyHall, new Spot(613, 466, new Rect(574, 316, 74, 117), "Talk to Mom", Interaction.TalkToMom),
                new Spot(944, 491, new Rect(905, 332, 79, 129), "Talk to Dad", Interaction.TalkToDad) },
            new[] { FoyerParlor, new Spot(443, 382, new Rect(333, 18, 207, 304),
                "Look through the front door", Interaction.Inspect, "I can see the rain running down the glass.") },
            new[] { InnerHall, new Spot(576, 420, new Rect(462, 48, 230, 329),
                "Check the glasshouse door", Interaction.Inspect, "The glasshouse door is latched for the storm.") }
        };
        static readonly float[] FloorTop = { 0, 330, 329, 225, 246, 338, 332, 358, 383 };
        static readonly Color MoonlitActor = new(.61f, .70f, .87f);
        static readonly Color MoonlitBed = new(.51f, .60f, .77f);

        readonly GraceMotor grace;
        readonly Camera camera;
        readonly AudioSource effects;
        readonly GameObject[] rooms = new GameObject[FloorTop.Length];
        readonly SpriteRenderer bed;
        readonly Sprite glazedDoor;
        readonly ActorView mom, dad;
        readonly LineRenderer[] lightning;
        readonly AudioClip crying;
        readonly AudioClip water;
        readonly AudioClip door;
        PrologueRoom chamber;
        bool visible;

        internal Act1Prologue(Transform world, GraceMotor grace, Camera camera, AudioSource effects,
            ActorView momTemplate, ActorView dadTemplate)
        {
            this.grace = grace;
            this.camera = camera;
            this.effects = effects;
            BuildRoom(world, PrologueRoom.Bedroom);
            BuildRoom(world, PrologueRoom.Hall);
            BuildRoom(world, PrologueRoom.Parlor);
            BuildRoom(world, PrologueRoom.Dining);
            BuildRoom(world, PrologueRoom.Kitchen);
            BuildRoom(world, PrologueRoom.Study);
            BuildRoom(world, PrologueRoom.Foyer);
            BuildRoom(world, PrologueRoom.InnerRoom);
            var bedroom = rooms[(int)PrologueRoom.Bedroom].transform;
            bed = Paint(bedroom, "Bed", Resources.Load<Sprite>("KitchenChapter/Art/Bed"),
                300, 368, 177, 242, ActorView.Depth(At(300, 489).y));
            // Break the bolt at the crossbar so that it stays behind the window's woodwork.
            lightning = new[]
            {
                WindowBolt(bedroom, 3.2f, At(273, 96), At(260, 109), At(269, 109), At(257, 120)),
                WindowBolt(bedroom, 2.5f, At(257, 128), At(254, 139), At(250, 151)),
                WindowBolt(bedroom, 1.6f, At(261, 110), At(252, 110), At(248, 115))
            };
            Wall(bedroom, 218, 318, 379, 480);
            Wall(bedroom, 730, 250, 894, 383);
            Wall(bedroom, 925, 236, 1035, 337);
            var doorAtlas = Resources.Load<Texture2D>("KitchenChapter/Art/LightWellDoorway");
            float atlasScale = doorAtlas.width / 1774f;
            var doorFrame = new Rect(157 * atlasScale, doorAtlas.height - (12 + 862) * atlasScale,
                441 * atlasScale, 862 * atlasScale);
            glazedDoor = Sprite.Create(doorAtlas, doorFrame, Vector2.one / 2, Pixels);
            Paint(rooms[(int)PrologueRoom.Hall].transform, "Courtyard door", glazedDoor, 956, 209, 122, 246, -19)
                .color = new Color(.72f, .77f, .87f);
            var parlor = rooms[(int)PrologueRoom.Parlor].transform;
            Wall(parlor, 196, 265, 328, 373);
            Wall(parlor, 650, 265, 821, 367);
            Wall(parlor, 882, 265, 996, 370);
            Wall(parlor, 183, 443, 369, 584);
            Wall(parlor, 831, 465, 984, 590);
            var diningRoom = rooms[(int)PrologueRoom.Dining].transform;
            Wall(diningRoom, 178, 243, 329, 313);
            Wall(diningRoom, 441, 251, 751, 447);
            Wall(diningRoom, 477, 445, 524, 525);
            Wall(diningRoom, 635, 445, 685, 529);
            Wall(diningRoom, 877, 241, 922, 289);
            Wall(diningRoom, 949, 247, 994, 297);
            var study = rooms[(int)PrologueRoom.Study].transform;
            Wall(study, 658, 331, 908, 410);
            mom = PlaceParent(study, momTemplate, MomFeet, Vector2.right);
            dad = PlaceParent(study, dadTemplate, DadFeet, Vector2.left);
            dad.SetCrying(true);
            crying = Resources.Load<AudioClip>("Story/PrologueCrying");
            water = Resources.Load<AudioClip>("Story/PrologueWater");
            door = Resources.Load<AudioClip>("KitchenChapter/Audio/RM_DoorCreak");
        }

        internal static Vector2 At(float x, float y) => new(x / Pixels, (Height - y) / Pixels);

        void BuildRoom(Transform world, PrologueRoom id)
        {
            var root = new GameObject("Night · " + id);
            root.transform.SetParent(world, false);
            rooms[(int)id] = root;
            var art = Resources.Load<Sprite>("Story/Night/" + id);
            Paint(root.transform, id.ToString(), art, Width / 2, Height / 2, Width, Height, -20);
            Wall(root.transform, 0, 0, Width, FloorTop[(int)id]);
            if (id == PrologueRoom.Dining)
            {
                Wall(root.transform, 0, 0, 128, 275);
                Wall(root.transform, 0, 275, 91, 405);
                Wall(root.transform, 0, 405, 128, Height + 32);
            }
            bool wide = id == PrologueRoom.Hall || id == PrologueRoom.Foyer || id == PrologueRoom.InnerRoom;
            if (id != PrologueRoom.Dining) Wall(root.transform, 0, 0, wide ? 45 : 106, Height + 32);
            Wall(root.transform, wide ? 1107 : 1043, 0, Width, Height + 32);
            if (id == PrologueRoom.Hall) Wall(root.transform, 0, 817, Width, Height + 32);
            else if (id == PrologueRoom.Foyer) NearWall(root.transform, 800, 438, 715, 857);
            else if (id == PrologueRoom.InnerRoom) NearWall(root.transform, 761, 506, 644, 828);
            else NearWall(root.transform, 675, 516, 635, 798);
            root.SetActive(false);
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

        static ActorView PlaceParent(Transform room, ActorView source, Vector2 feet, Vector2 facing)
        {
            var parent = Object.Instantiate(source, room);
            parent.transform.localPosition = feet;
            parent.Renderer.color = new Color(.79f, .69f, .63f);
            parent.Look(facing);
            return parent;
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
            story.Prologue = (int)story.Prologue >= (int)PrologueStep.KitchenToDining ? PrologueStep.Rest :
                story.Prologue == PrologueStep.LeaveBedroom ? PrologueStep.LeaveBedroom : PrologueStep.GetWater;
            Show(destination, entry, facing, savedFeet);
        }

        internal void Travel(Act1Story story, Spot door)
        {
            story.NightRoom = door.Destination;
            if (story.Prologue == PrologueStep.LeaveBedroom) story.Prologue = PrologueStep.GetWater;
            Show(door.Destination, door.Arrival, door.Facing);
        }

        void Show(PrologueRoom destination, Vector2 entry, Vector2 facing, Vector2? savedFeet = null)
        {
            if (visible) rooms[(int)chamber].SetActive(false);
            chamber = destination;
            visible = true;
            rooms[(int)chamber].SetActive(true);
            grace.gameObject.SetActive(true);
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
            grace.View.Renderer.enabled = true;
            grace.View.Renderer.color = Color.white;
            effects.Stop();
        }

        internal void Release() => Object.Destroy(glazedDoor);

        internal Vector2 ObjectiveFeet(Act1Story story)
        {
            if (story.Prologue == PrologueStep.Rest)
            {
                return chamber switch
                {
                    PrologueRoom.Bedroom => Bed.Feet,
                    PrologueRoom.Hall => HallBedroom.Feet,
                    PrologueRoom.Study => StudyHall.Feet,
                    PrologueRoom.Foyer => FoyerParlor.Feet,
                    PrologueRoom.InnerRoom => InnerHall.Feet,
                    PrologueRoom.Parlor => ParlorHall.Feet,
                    PrologueRoom.Dining => DiningParlor.Feet,
                    _ => KitchenDining.Feet
                };
            }
            return chamber switch
            {
                PrologueRoom.Bedroom => BedroomExit.Feet,
                PrologueRoom.Hall => story.NightHeardParents ? HallParlor.Feet : Listen.Feet,
                PrologueRoom.Study => StudyHall.Feet,
                PrologueRoom.Foyer => FoyerParlor.Feet,
                PrologueRoom.InnerRoom => InnerHall.Feet,
                PrologueRoom.Parlor => ParlorDining.Feet,
                PrologueRoom.Dining => DiningKitchen.Feet,
                _ => Sink.Feet
            };
        }

        internal static string Objective(PrologueStep step) => step switch
        {
            PrologueStep.LeaveBedroom => "Leave your bedroom",
            PrologueStep.Rest => "Go back to bed",
            _ => "Get a glass of water"
        };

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
                    spot == Sink && story.Prologue == PrologueStep.Rest ||
                    spot == Listen && story.NightHeardParents ||
                    spot == HallStudy && !story.NightHeardParents ||
                    clicked.HasValue && !spot.Art.Contains(clicked.Value))
                    continue;
                float distance = (grace.Body.position - spot.Feet).sqrMagnitude;
                if (distance > reach || Physics2D.Linecast(grace.Body.position, spot.Feet, 1 << 8)) continue;
                best = spot;
                reach = distance;
            }
            return best;
        }

        internal void Face(Spot spot)
        {
            if (spot.Kind == Interaction.TalkToMom || spot.Kind == Interaction.TalkToDad)
            {
                var actor = spot.Kind == Interaction.TalkToMom ? mom : dad;
                actor.SetCrying(false);
                actor.Look(grace.Body.position - (Vector2)actor.transform.position);
                grace.LookAt(actor.transform.position);
                return;
            }
            Vector2 art = At(spot.Art.center.x, spot.Art.center.y);
            grace.LookAt(grace.Body.position + art - spot.Feet);
        }

        internal void PlayDoor() => Play(door, .53f);
        internal void PlayCrying() => Play(crying, .86f);
        internal void PlayWater() => Play(water, .71f);

        void Play(AudioClip clip, float volume)
        {
            if (clip) effects.PlayOneShot(clip, volume);
        }

        internal void Draw(float pulse = 0)
        {
            float flash = .46f * pulse;
            bed.color = Color.Lerp(MoonlitBed, new Color(.86f, .92f, 1f), flash);
            grace.View.Renderer.color = Color.Lerp(MoonlitActor, new Color(.84f, .88f, 1), flash);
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
            camera.orthographicSize = Mathf.Max(Height / Pixels / 2, Width / Pixels / 2 / camera.aspect);
            camera.transform.position = new Vector3(Width / Pixels / 2, Height / Pixels / 2, -10);
        }
    }
}
