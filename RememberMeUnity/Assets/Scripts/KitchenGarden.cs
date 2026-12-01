using UnityEngine;
using Expression = RememberMe.Act1Game.Expression;

namespace RememberMe
{
    public sealed partial class KitchenPrototype
    {
        static readonly Vector2Int GardenEntry = new Vector2Int(1038, 650);
        static readonly Vector2Int GardenBenchSpot = new Vector2Int(612, 505);
        static readonly Vector2Int GardenGateSpot = new Vector2Int(1040, 650);
        static readonly Vector2Int GrandmaSeat = new Vector2Int(558, 454);
        float benchFraming;
        GardenRoomArt gardenArt;
        GameObject gardenProps;
        SpriteRenderer gardenBox, graceAtBench, seatedGrandma57;
        Sprite[] seatedWave57;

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
                var bench = GardenProp("Garden bench", gardenArt.Bench, 597, 458, 108);
                var contact = GardenProp("Bench contact shadow", shadow, 597, 460, 22);
                contact.sortingOrder = bench.sortingOrder - 1;
                seatedGrandma57 = GardenProp("Grandma seated", gardenArt.GrandmaSeated, GrandmaSeat.x, GrandmaSeat.y, 102);
                seatedGrandma57.sortingOrder = bench.sortingOrder + 1;
                graceAtBench = GardenProp("Grace seated", gardenArt.GraceSeated, 616, 450, 84);
                graceAtBench.sortingOrder = bench.sortingOrder + 1;
                gardenBox = GardenProp("Keepsake box on the bench", gardenArt.Box, 654, 426, 28);
                gardenBox.sortingOrder = bench.sortingOrder + 2;
                GardenProp("Birdbath", gardenArt.Birdbath, 842, 444, 86);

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
            if(storyDemo.songPlayed || storyDemo.step==Beat.Goodbye) PlayMusic("Farewell41");
            else PlayRelaxMusic();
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
            AddWall(new Rect(0, 0, Width, 382));
            AddWall(new Rect(0, 0, 70, Height));
            AddWall(new Rect(1080, 0, 72, Height));
            AddWall(new Rect(0, 795, Width, 69));
            AddWall(new Rect(519, 424, 156, 32)).name = "Garden bench footprint";
            AddWall(new Rect(815, 415, 54, 28)).name = "Birdbath footprint";
        }

        void EnterGarden()
        {
            memoryFade = 0;
            storyDemo.step = Beat.Garden;
            if (currentRoom == Room.DeepRoom || currentRoom == Room.Porch)
            {
                Cross(Room.Garden);
                motor.View.Look(Vector2.up + Vector2.left);
            }
            else Travel(Room.Garden, GardenEntry.x, GardenEntry.y);
            Say("Grace", Expression.Quiet, new[] { storyDemo.leftThroughPorch && storyDemo.photos < 2
                ? "There she is by the pear tree. I’ll take her the picture Dad found."
                : "There she is by the pear tree. I’ll take the photos to her at the bench." });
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
            if(seatedWave57==null)
            {
                var sheet=LoadTexture("GrandmaWave57");
                var original=seatedGrandma57.sprite;
                int w=sheet.width/4,h=sheet.height;
                float ppu=h/original.bounds.size.y;
                seatedWave57=new Sprite[4];
                for(int i=0;i<4;i++)
                {
                    seatedWave57[i]=Sprite.Create(sheet,new Rect(i*w,0,w,h),original.pivot/original.rect.size,ppu,0,SpriteMeshType.FullRect);
                    roomPropSprites.Add(seatedWave57[i]);
                }
            }
            var rest=seatedGrandma57.sprite;
            PauseBeat(1.8f,()=>{
                seatedGrandma57.sprite=rest;
                Say("Grace", Expression.Reflective, new[] {"The same little wave she gave me at the kitchen door. I lift two fingers back."});
            },t=>seatedGrandma57.sprite=seatedWave57[t<.2f?0:t<.4f?1:t<.65f?2:t<.82f?1:3]);
        }
    }
}
