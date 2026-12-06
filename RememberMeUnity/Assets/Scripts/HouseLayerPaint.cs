using UnityEngine;

namespace RememberMe
{
    public sealed partial class KitchenPrototype
    {
        static readonly int HouseDark = Shader.PropertyToID("_HouseDark");
        static readonly int HouseMood = Shader.PropertyToID("_HouseMood");
        static readonly int HouseCoordinates = Shader.PropertyToID("_HouseCoordinates");
        static readonly int HouseWeather = Shader.PropertyToID("_HouseWeather");
        static readonly int WindowLayout = Shader.PropertyToID("_WindowLayout");
        Material housePropMaterial, deskPlateMaterial, glazedDoorMaterial;
        readonly Texture2D[] stormPaintings = new Texture2D[13];
        float houseRain, weatherUpdatedAt = -1;
        bool weatherInitialized;
        // Audio reads this same envelope; evaluating it twice in one frame never advances it twice.
        float StoryStorm57 => RoomWeather().x;

        // Weather follows the story, rather than the unrelated skies baked into each room painting.
        Vector4 RoomWeather()
        {
            bool reality = !InNewStory && currentRoom == Room.Bedroom;
            bool epilogue = storyDemo.step == Beat.Photograph || storyDemo.step == Beat.Sit || storyDemo.step == Beat.End;
            bool storm = CafeDrizzle63 || RainAtCafe63 || IsHouseMaze || storyDemo.step == Beat.Displaced65 ||
                InPassages || storyDemo.step == Beat.Lamp || storyDemo.step == Beat.Chase;
            float target = reality ? .75f : epilogue ? (storyDemo.step == Beat.Photograph ? .32f : .16f) : CafeDrizzle63 ? .25f : storm ? 1 : 0;
            if (!weatherInitialized)
            {
                houseRain = target;
                weatherInitialized = true;
            }
            // BeginHouseMaze opens the return-route parlor: let its daylight cloud over in view.
            if (weatherUpdatedAt != Time.unscaledTime)
            {
                houseRain = Mathf.MoveTowards(houseRain, target, Time.unscaledDeltaTime / 3f);
                weatherUpdatedAt = Time.unscaledTime;
            }
            // A room change cannot resurrect a sunny window during the storm. The first parlor
            // transition alone blends; all later connected rooms inherit the established rain.
            if (storm && (currentRoom != Room.Parlor || storyDemo.houseMazePhase > 0 || storyDemo.step != Beat.Maze))
                houseRain = target;
            if (!storm && !epilogue && storyDemo.step != Beat.Exit) houseRain = target;
            float dim = reality ? .16f : epilogue ? .08f : houseRain * .20f;
            return new Vector4(houseRain, 0, dim, epilogue ? 1 : 0);
        }

        void InitializeRoomLayers()
        {
            var coordinates = new Vector4(Ppu / Width, Ppu / Height, 0, 1);
            housePropMaterial = new Material(Resources.Load<Shader>("KitchenChapter/Art/HouseProp"));
            roomMaterial.SetTexture("_WeatherView", LoadTexture("Bedroom"));
            roomMaterial.SetTexture("_SunnyView", LoadTexture("InnerWallDay58"));
            roomMaterial.SetTexture("_InnerWallDay",LoadTexture("InnerWallDay58"));
            roomMaterial.SetTexture("_InnerWallNight",LoadTexture("InnerWallNight58"));
            foreach (var room in new[] { Room.Kitchen, Room.Hall, Room.Parlor, Room.Bedroom, Room.Study, Room.Foyer, Room.Dining })
                stormPaintings[(int)room] = Resources.Load<Sprite>("Story/Night/" + room)?.texture;
            stormPaintings[(int)Room.DeepRoom] = Resources.Load<Sprite>("Story/Night/InnerRoom")?.texture;
            for(int i=0;i<stormPaintings.Length;i++) {
                var clean=RoomLayout59.NightGround(((Room)i).ToString());
                if(clean)stormPaintings[i]=clean;
            }
            housePropMaterial.SetVector(HouseCoordinates, coordinates);
            glazedDoorMaterial = new Material(housePropMaterial);
            glazedDoorMaterial.SetFloat("_GlazedDoor",1);
            glazedDoorMaterial.SetTexture("_SunnyView",LoadTexture("InnerWallDay58"));
            glazedDoorMaterial.SetTexture("_WeatherView",LoadTexture("Bedroom"));
            deskPlateMaterial = new Material(plateMaterial);
            deskPlateMaterial.SetVector(HouseCoordinates, coordinates);
            deskPlateMaterial.SetFloat("_Cake", 1);
            deskPlateMaterial.SetFloat("_PaintOnDesk", 1);
            platedCookie.sharedMaterial = deskPlateMaterial;
        }

        void BindRoomLayer(SpriteRenderer sprite)
        {
            if (sprite) sprite.sharedMaterial = housePropMaterial;
        }

        void BindRoomLayers()
        {
            // Only the painted environment moves. Characters and doorway guides keep their input alignment.
            switch (currentRoom)
            {
                case Room.Kitchen:
                    BindRoomLayer(table);
                    BindRoomLayer(tableShadow);
                    BindRoomLayer(familyFrame);
                    BindRoomLayer(flourOnCounter);
                    foreach (var card in counterCards) BindRoomLayer(card);
                    break;
                case Room.Bedroom:
                    BindRoomLayer(bed);
                    BindRoomLayer(keepsake);
                    break;
                case Room.Hall:
                    BindRoomLayer(hallDesk);
                    BindRoomLayer(windingBox);
                    BindRoomLayer(hallBench);
                    if(lightWellDoor) lightWellDoor.sharedMaterial=glazedDoorMaterial;
                    BindRoomLayer(lightWellSill);
                    break;
                case Room.Court:
                    BindRoomLayer(lightWellDoor);
                    BindRoomLayer(lightWellSill);
                    break;
                case Room.Study:
                    BindRoomLayer(parentsBed);
                    BindRoomLayer(studyDesk);
                    BindRoomLayer(studyRug);
                    BindRoomLayer(storyChair);
                    BindRoomLayer(notebook);
                    BindRoomLayer(deskNotes);
                    BindRoomLayer(photoOnShelf);
                    BindRoomLayer(boxOnTable);
                    BindRoomLayer(waitingBox);
                    if (draftScraps != null)
                        foreach (var scrap in draftScraps) BindRoomLayer(scrap);
                    break;
            }
        }

        void PaintRoomLayers()
        {
            bool maze = IsHouseMaze || storyDemo.step == Beat.Displaced65;
            bool failing = maze && storyDemo.tintRoom != 0;
            bool anomaly = storyDemo.shortHouse && ((maze && storyDemo.houseMazePhase > 0) ||
                storyDemo.step == Beat.Lamp || (storyDemo.step == Beat.Chase && !storyDemo.dadCalmed));
            bool evening = storyDemo.shortHouse && (maze || storyDemo.step == Beat.Lamp || storyDemo.step == Beat.Chase) &&
                currentRoom != Room.Porch && currentRoom != Room.Foyer;
            var feet = grace.Feet;
            var light = new Vector4(feet.x / Width, 1 - feet.y / Height, maze ? 1 : 0, lanternTime > 0 ? 1 : 0);
            float alarm = maze ? Mathf.Max(houseShock, failing ? .65f : 0) : 0;
            float distortion = storyDemo.step == Beat.Displaced65 ? Mathf.Lerp(.43f, .81f, Mathf.Clamp01(houseShock)) :
                FoldUnease63 ? .16f : failing ? 1 : anomaly ? (currentRoom == Room.Study ? 1 : .52f) : maze ? .20f : 0;
            var mood = new Vector4((int)currentRoom, distortion, alarm, evening ? 1 : 0);
            var weather = RoomWeather();
            roomMaterial.SetVector(HouseWeather, weather);
            roomMaterial.SetFloat(WindowLayout, (int)currentRoom);
            bool epilogue = storyDemo.step == Beat.Photograph || storyDemo.step == Beat.Sit || storyDemo.step == Beat.End;
            roomMaterial.SetFloat("_DreamDay", InNewStory && !epilogue ? 1 : 0);
            var stormArt = stormPaintings[(int)currentRoom];
            bool storm = CafeDrizzle63 || RainAtCafe63 || maze || storyDemo.step == Beat.Lamp || storyDemo.step == Beat.Chase || storyDemo.step == Beat.Exit;
            roomMaterial.SetTexture("_StormRoom", stormArt ? stormArt : backdrop.sprite.texture);
            roomMaterial.SetFloat("_StormBlend", storm && stormArt ? weather.x : 0);
            housePropMaterial.SetVector(HouseWeather, weather);
            glazedDoorMaterial.SetVector(HouseWeather, weather);
            deskPlateMaterial.SetVector(HouseWeather, weather);
            PaintRoomLayer(roomMaterial, light, mood);
            PaintRoomLayer(housePropMaterial, light, mood);
            PaintRoomLayer(glazedDoorMaterial, light, mood);
            if (currentRoom == Room.Study) PaintRoomLayer(deskPlateMaterial, light, mood);

            Color FigureLight(Vector2 point)
            {
                if (evening)
                    return Color.Lerp(new Color(.76f, .81f, .93f), new Color(.98f, .87f, .73f),
                        Mathf.SmoothStep(0, 1, Mathf.InverseLerp(340, 990, point.x)));
                if (maze)
                    return Color.Lerp(new Color(.70f, .76f, .86f), new Color(.96f, .91f, .81f),
                        lanternTime > 0 ? 1 - Mathf.SmoothStep(0, 1, Vector2.Distance(feet, point) / 310) : .18f);
                return currentRoom switch
                {
                    Room.Foyer => Color.Lerp(new Color(.92f, .94f, 1), new Color(1, .91f, .77f),
                        1 - Mathf.SmoothStep(0, 1, Vector2.Distance(point, new Vector2(742, 394)) / 410)),
                    Room.Porch or Room.Court => new Color(.89f, .95f, 1),
                    Room.Garden => new Color(1, .93f, .85f),
                    _ => Color.white
                };
            }

            grace.Renderer.color = FigureLight(feet);
            if (grandma.Renderer.enabled) grandma.Renderer.color = FigureLight(grandma.Feet);
            if (currentRoom == Room.Garden && graceAtBench)
                graceAtBench.color = FigureLight(GardenBenchSpot);
        }

        static void PaintRoomLayer(Material material, Vector4 light, Vector4 mood)
        {
            material.SetVector(HouseDark, light);
            material.SetVector(HouseMood, mood);
        }

        void VerifyStoryWeather57(string label, float minimumRain, float maximumRain, bool distorted)
        {
            PaintRoomLayers();
            var weather = roomMaterial.GetVector(HouseWeather);
            var mood = roomMaterial.GetVector(HouseMood);
            if (weather.x < minimumRain || weather.x > maximumRain ||
                (mood.y > .001f) != distorted || !roomMaterial.GetTexture("_WeatherView") ||
                roomMaterial.GetFloat(WindowLayout) != (int)currentRoom)
                throw new System.InvalidOperationException("Story weather mismatch at " + label +
                    ": rain=" + weather.x + ", distortion=" + mood.y + ", room=" + currentRoom);
            Debug.Log("STORY_WEATHER_PASS: " + label + " rain=" + weather.x + " distortion=" + mood.y);
        }
    }
}
