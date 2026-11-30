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
            var feet = grace.Feet;
            var light = new Vector4(feet.x / Width, 1 - feet.y / Height, maze ? 1 : 0, lanternTime > 0 ? 1 : 0);
            float alarm = maze ? Mathf.Max(houseShock, failing ? .65f : 0) : 0;
            var mood = new Vector4((int)currentRoom, failing ? 1 : 0, alarm, 0);
            PaintRoomLayer(roomMaterial, light, mood);
            PaintRoomLayer(housePropMaterial, light, mood);
            if (currentRoom == Room.Study) PaintRoomLayer(deskPlateMaterial, light, mood);
        }

        static void PaintRoomLayer(Material material, Vector4 light, Vector4 mood)
        {
            material.SetVector(HouseDark, light);
            material.SetVector(HouseMood, mood);
        }
    }
}
