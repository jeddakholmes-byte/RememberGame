using UnityEngine;
using Expression = RememberMe.Act1Game.Expression;

namespace RememberMe
{
    public sealed partial class KitchenPrototype
    {
        static readonly Vector2Int GardenEntry = new Vector2Int(156, 693);
        static readonly Vector2Int GardenBenchSpot = new Vector2Int(612, 505);
        static readonly Vector2Int GardenGateSpot = new Vector2Int(1008, 714);
        static readonly Vector2Int GrandmaSeat = new Vector2Int(558, 451);
        GardenRoomArt gardenArt;
        GameObject gardenProps;
        SpriteRenderer gardenBox, graceAtBench;

        Texture2D GardenGround()
        {
            if (!gardenArt) gardenArt = Resources.Load<GardenRoomArt>("KitchenChapter/GardenRoomArt");
            if (!gardenArt || !gardenArt.Ground)
                throw new System.InvalidOperationException("Assemble the garden art before building the game.");
            return gardenArt.Ground;
        }

        void ConfigureGarden()
        {
            if (currentRoom != Room.Garden)
            {
                if (gardenProps) gardenProps.SetActive(false);
                grace.Renderer.enabled = true;
                return;
            }

            if (!gardenProps)
            {
                gardenProps = new GameObject("Garden props and seated characters");
                gardenProps.transform.SetParent(transform, false);
                GardenProp("Pear tree", gardenArt.PearTree, 455, 422, 287);
                var bench = GardenProp("Garden bench", gardenArt.Bench, 597, 458, 108);
                var contact = GardenProp("Bench contact shadow", shadow, 597, 460, 22);
                contact.sortingOrder = bench.sortingOrder - 1;
                GardenProp("Grandma seated", gardenArt.GrandmaSeated, GrandmaSeat.x, GrandmaSeat.y, 122)
                    .sortingOrder = bench.sortingOrder + 1;
                graceAtBench = GardenProp("Grace seated", gardenArt.GraceSeated, 618, 438, 91);
                graceAtBench.sortingOrder = bench.sortingOrder + 1;
                gardenBox = GardenProp("Keepsake box on the bench", gardenArt.Box, 651, 427, 33);
                gardenBox.sortingOrder = bench.sortingOrder + 2;
                GardenProp("Birdbath", gardenArt.Birdbath, 842, 444, 100);
                GardenProp("Daisies near the tree", gardenArt.Daisies, 367, 447, 56);
                GardenProp("Daisies near the fence", gardenArt.Daisies, 905, 361, 52).flipX = true;
                GardenProp("Lilies near the path", gardenArt.Lilies, 865, 660, 56);
                GardenProp("Daisies in the foreground", gardenArt.Daisies, 448, 734, 57);
                for (int i = 0; i < 14; i++)
                    GardenProp("Back fence " + (i + 1), gardenArt.Fence, 44 + i * 84, 259, 57);
                GardenProp("Gate upper fence", gardenArt.FenceSide, 1057, 667, 100);
                GardenProp("Gate lower fence", gardenArt.FenceSide, 1057, 837, 100).flipX = true;
            }
            gardenProps.SetActive(true);
            gardenBox.enabled = !storyDemo.copied;
            SetGardenSeating(storyDemo.step == Beat.Name || storyDemo.step == Beat.LastSong);
            // An earlier save can overlap a prop or the boundary of the new layout.
            if (Physics2D.OverlapCircle(motor.Body.position, motor.Feet.bounds.extents.x, 1 << 8))
            {
                grace.Feet = storyDemo.step == Beat.Goodbye ? GardenBenchSpot : GardenEntry;
                motor.Place(World(grace.Feet));
            }
            PlayMusic("RM_StoryKeepsake");
        }

        SpriteRenderer GardenProp(string name, Sprite sprite, int x, int y, float height)
        {
            float width = height * sprite.bounds.size.x / sprite.bounds.size.y;
            var prop = Prop(name, sprite, new Vector2(x, y), width, height);
            prop.transform.SetParent(gardenProps.transform, true);
            prop.transform.position -= Vector3.Scale(
                new Vector3(sprite.bounds.center.x, sprite.bounds.min.y, 0), prop.transform.localScale);
            return prop;
        }

        void SetGardenSeating(bool seated)
        {
            graceAtBench.enabled = seated;
            grace.Renderer.enabled = !seated;
        }

        void AddGardenWalls()
        {
            doorwayPassage = default;
            AddWall(new Rect(0, 0, Width, 259));
            AddWall(new Rect(0, 0, 70, Height));
            AddWall(new Rect(1080, 0, 72, Height));
            AddWall(new Rect(0, 795, Width, 69));
            AddWall(new Rect(425, 391, 61, 31)).name = "Pear tree trunk";
            AddWall(new Rect(519, 424, 156, 32)).name = "Garden bench footprint";
            AddWall(new Rect(815, 415, 54, 28)).name = "Birdbath footprint";
        }

        void EnterGarden()
        {
            memoryFade = 0;
            storyDemo.step = Beat.Garden;
            Travel(Room.Garden, GardenEntry.x, GardenEntry.y);
        }

        void StartGardenPreview()
        {
            bedroomArrival = 0;
            hud.Fade(0);
            chapter = Chapter.Ingredients;
            storyDemo.cakeDelivered = true;
            storyDemo.photos = MemoryPhotos.Names.Length;
            EnterGarden();
        }

        void LookBackFromGarden()
        {
            storyDemo.lookedBack = true;
            motor.LookAt(World(GrandmaSeat));
            Say("Grace", Expression.Reflective, new[] {"She’s still there, under the pear tree."});
        }
    }
}
