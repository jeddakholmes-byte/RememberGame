using UnityEngine;

namespace RememberMe
{
    public sealed partial class KitchenPrototype
    {
        static readonly int HouseDark = Shader.PropertyToID("_HouseDark");
        static readonly int HouseMood = Shader.PropertyToID("_HouseMood");
        static readonly int HouseCoordinates = Shader.PropertyToID("_HouseCoordinates");
        Material housePropMaterial, deskPlateMaterial;

        void InitializeRoomLayers()
        {
            var coordinates = new Vector4(Ppu / Width, Ppu / Height, 0, 1);
            housePropMaterial = new Material(Resources.Load<Shader>("KitchenChapter/Art/HouseProp"));
            housePropMaterial.SetVector(HouseCoordinates, coordinates);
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
                    BindRoomLayer(lightWellDoor);
                    BindRoomLayer(lightWellSill);
                    break;
                case Room.Court:
                    BindRoomLayer(lightWellDoor);
                    BindRoomLayer(lightWellSill);
                    break;
                case Room.Parlor:
                    BindRoomLayer(eastDoor);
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
            bool maze = IsHouseMaze;
            bool failing = maze && storyDemo.tintRoom != 0;
            bool evening = storyDemo.shortHouse && (maze || storyDemo.step == Beat.Lamp || storyDemo.step == Beat.Chase) &&
                currentRoom != Room.Porch && currentRoom != Room.Foyer;
            var feet = grace.Feet;
            var light = new Vector4(feet.x / Width, 1 - feet.y / Height, maze ? 1 : 0, lanternTime > 0 ? 1 : 0);
            float alarm = maze ? Mathf.Max(houseShock, failing ? .65f : 0) : 0;
            var mood = new Vector4((int)currentRoom, failing ? 1 : 0, alarm, evening ? 1 : 0);
            PaintRoomLayer(roomMaterial, light, mood);
            PaintRoomLayer(housePropMaterial, light, mood);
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
    }
}
