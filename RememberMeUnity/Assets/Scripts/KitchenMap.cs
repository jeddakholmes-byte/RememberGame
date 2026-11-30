using UnityEngine;
using UnityEngine.UI;

namespace RememberMe
{
    public sealed partial class KitchenPrototype
    {
        const float MapWidth = 584, MapHeight = 316;
        static readonly Color MapWall = new(.35f, .26f, .17f);
        static readonly Color MapRoom = new(.86f, .77f, .60f);
        static readonly Color MapHere = new(.97f, .79f, .44f);
        static readonly Color MapOutside = new(.64f, .76f, .69f);
        static readonly Color MapMemory = new(.90f, .70f, .53f);

        // Each box is arranged around the actual room connections, in Room enum order.
        static readonly Rect[] houseRooms =
        {
            new(18,57,90,47), new(356,55,99,52), new(241,56,91,49), new(475,99,83,42),
            Rect.zero, new(358,8,95,34), new(476,168,83,43), new(358,149,95,42),
            new(241,140,91,42), new(128,56,92,48), new(475,18,83,43), new(128,159,92,43)
        };
        static readonly string[] houseLabels =
        {
            "Kitchen", "Inner hall", "Parlor", "Grace’s room", "", "Dad’s study", "Garden",
            "Inner room", "Front hall", "Dining room", "Light well", "Front porch"
        };
        static readonly string[] mapLabels =
        {
            "Kitchen", "Inner hall", "Parlor", "Bedroom", "", "Study", "Garden",
            "Inner room", "Front hall", "Dining", "Light well", "Porch"
        };

        readonly Image[] mapRooms = new Image[houseRooms.Length];
        readonly Text[] mapNames = new Text[houseRooms.Length];
        RectTransform miniMap, mapPin;
        Text mapLocation, mapShortcut;
        RectTransform mapChaseKey;
        Button mapButton;
        bool mapExpanded;
        int mapInputFrame = -1;

        void UpdateHousePlan()
        {
            var beat = storyDemo.step;
            bool show = CanExplore && !hud.BagIsOpen && !InPassages && beat != Beat.Window &&
                beat != Beat.Maze && beat != Beat.Lamp && !waterSpace && houseRooms[(int)currentRoom].width > 0;
            if (!show)
            {
                if (miniMap) miniMap.gameObject.SetActive(false);
                if (beat == Beat.Maze) mapExpanded = false;
                return;
            }

            if (!miniMap) CreateHousePlan();
            if (Input.GetKeyDown(KeyCode.M)) ToggleHousePlan();
            miniMap.gameObject.SetActive(true);
            Rect display = hud.OverlayRoot.rect;
            float fit = Mathf.Min((display.width - 40) / MapWidth, (display.height - 64) / MapHeight);
            miniMap.localScale = Vector3.one * Mathf.Min(fit, mapExpanded ? 1f : .42f);

            bool chasing = beat == Beat.Chase;
            for (int room = 0; room < mapRooms.Length; room++)
            {
                if (!mapRooms[room]) continue;
                mapNames[room].enabled = mapExpanded;
                mapRooms[room].color = room == (int)currentRoom ? MapHere :
                    chasing && room == (int)Room.Porch ? MapOutside :
                    chasing && room == (int)Room.DeepRoom ? MapMemory : MapRoom;
            }
            Rect cell = houseRooms[(int)currentRoom];
            float u = Mathf.InverseLerp(95, 1055, grace.Feet.x);
            float v = Mathf.InverseLerp(catalog.rooms[(int)currentRoom].top, 809, grace.Feet.y);
            float size = mapExpanded ? 12 : 22;
            mapPin.sizeDelta = new Vector2(size, size);
            mapPin.anchoredPosition = new Vector2(
                Mathf.Lerp(cell.xMin + 14, cell.xMax - 14, u) - size * .5f,
                -Mathf.Lerp(cell.yMin + 9, cell.yMax - 9, v) + size * .5f);
            mapLocation.fontSize = mapExpanded ? 20 : 32;
            mapLocation.text = houseLabels[(int)currentRoom];
            mapShortcut.fontSize = mapExpanded ? 21 : 28;
            mapShortcut.text = mapExpanded ? "M  Close" : "M  Open";
            mapChaseKey.gameObject.SetActive(mapExpanded && chasing);
        }

        void CreateHousePlan()
        {
            miniMap = KitchenFrame(hud.OverlayRoot, "House plan", new Rect(0, 0, MapWidth, MapHeight), false);
            miniMap.anchorMin = miniMap.anchorMax = miniMap.pivot = Vector2.one;
            miniMap.anchoredPosition = new Vector2(-18, -22);
            KitchenText(miniMap, "Map heading", new Rect(21, 8, 380, 37), "House plan", 29, FolioInk,
                TextAnchor.MiddleLeft, true);
            KitchenFill(miniMap, "Map heading rule", new Rect(21, 46, MapWidth - 42, 1), Brass);

            var sketch = KitchenRect(miniMap, "Room diagram", new Rect(2, 53, 574, 218));
            foreach (var passage in floorplan)
            {
                // The porch exit completes a separate route, and has no door straight into the greenhouse.
                if (passage.a == Room.Porch && passage.b == Room.Garden) continue;
                Vector2 from = houseRooms[(int)passage.a].center, to = houseRooms[(int)passage.b].center;
                float turn = (from.x + to.x) * .5f;
                MapStroke(from, new Vector2(turn, from.y));
                MapStroke(new Vector2(turn, from.y), new Vector2(turn, to.y));
                MapStroke(new Vector2(turn, to.y), to);
            }

            for (int room = 0; room < houseRooms.Length; room++)
            {
                Rect cell = houseRooms[room];
                if (cell.width <= 0) continue;
                KitchenFill(sketch, houseLabels[room] + " outline", cell, MapWall);
                mapRooms[room] = KitchenFill(sketch, houseLabels[room] + " tile",
                    new Rect(cell.x + 2, cell.y + 2, cell.width - 4, cell.height - 4), MapRoom);
                mapNames[room] = KitchenText(sketch, houseLabels[room] + " label",
                    new Rect(cell.x + 2, cell.y + 1, cell.width - 4, cell.height - 2), mapLabels[room], 16, FolioInk);
            }
            mapPin = KitchenOvalShape(sketch, "Grace’s location", new Rect(0, 0, 12, 12), FolioInk, Color.white, .21f).rectTransform;
            KitchenFill(miniMap, "Map footer rule", new Rect(21, 270, MapWidth - 42, 1), Brass);
            mapLocation = KitchenText(miniMap, "Current room", new Rect(22, 273, 219, 36), "", 20, FolioInk,
                TextAnchor.MiddleLeft, true);
            mapChaseKey = KitchenRect(miniMap, "Pursuit destinations", new Rect(260, 273, 302, 36));
            KitchenOvalShape(mapChaseKey, "Porch color", new Rect(10, 12, 12, 12), MapWall, MapOutside, .12f);
            KitchenText(mapChaseKey, "Porch exit", new Rect(28, 0, 81, 36), "Porch exit", 16, FolioMuted, TextAnchor.MiddleLeft);
            KitchenOvalShape(mapChaseKey, "Reunion color", new Rect(116, 12, 12, 12), MapWall, MapMemory, .12f);
            KitchenText(mapChaseKey, "Grandma’s room", new Rect(134, 0, 168, 36), "Grandma’s inner room", 16,
                FolioMuted, TextAnchor.MiddleLeft);
            KitchenFill(miniMap, "Shortcut badge", new Rect(423, 8, 139, 34), MapWall);
            mapShortcut = KitchenText(miniMap, "Map control", new Rect(425, 8, 135, 34), "", 22, FolioPaper);
            mapButton = KitchenButton(miniMap, "Toggle the house plan", new Rect(0, 0, MapWidth, MapHeight), ToggleHousePlan);
            mapButton.GetComponent<Image>().color = Color.clear;

            void MapStroke(Vector2 a, Vector2 b)
            {
                const float line = 3;
                if (Mathf.Abs(a.x - b.x) > .1f)
                    KitchenFill(sketch, "Room connection", new Rect(Mathf.Min(a.x, b.x), a.y - line / 2,
                        Mathf.Abs(a.x - b.x), line), MapWall);
                else if (Mathf.Abs(a.y - b.y) > .1f)
                    KitchenFill(sketch, "Room connection", new Rect(a.x - line / 2, Mathf.Min(a.y, b.y),
                        line, Mathf.Abs(a.y - b.y)), MapWall);
            }
        }

        void ToggleHousePlan()
        {
            if (mapInputFrame == Time.frameCount) return;
            mapInputFrame = Time.frameCount;
            mapExpanded = !mapExpanded;
        }

        bool CloseHousePlan()
        {
            if (!mapExpanded || !miniMap || !miniMap.gameObject.activeInHierarchy) return false;
            mapExpanded = false;
            return true;
        }
    }
}
