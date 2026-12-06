using UnityEngine;
using UnityEngine.UI;

namespace RememberMe
{
    public sealed partial class KitchenPrototype
    {
        const float MapWidth = 584, MapHeight = 365;
        static readonly Color MapWall = new(.35f, .26f, .17f);
        static readonly Color MapRoom = new(.86f, .77f, .60f);
        static readonly Color MapHere = new(.97f, .79f, .44f);
        static readonly Color MapOutside = new(.64f, .76f, .69f);
        static readonly Color MapMemory = new(.90f, .70f, .53f);

        // The four doors on the inner hall's far wall follow their order in the room painting.
        static readonly Rect[] houseRooms =
        {
            new(16,52,86,40), new(249,109,324,41), new(225,170,92,40), new(336,61,78,34),
            Rect.zero, new(256,61,69,34), new(425,12,72,33), new(425,61,72,34),
            new(339,202,92,34), new(122,111,85,40), new(508,61,65,34), new(456,201,85,34),
            new(502,12,70,33)
        };
        static readonly string[] houseLabels =
        {
            "Kitchen", "Inner hall", "Parlor", "Grace’s room", "", "Parents’ room", "Garden",
            "Inner room", "Front hall", "Dining room", "Light well", "Front porch", "Grandma’s room"
        };
        static readonly string[] mapLabels =
        {
            "Kitchen", "Inner hall", "Parlor", "Grace", "", "Parents", "Garden",
            "Inner room", "Front hall", "Dining", "Light well", "Porch", "Grandma"
        };

        readonly Image[] mapRooms = new Image[houseRooms.Length];
        readonly Text[] mapNames = new Text[houseRooms.Length];
        RectTransform miniMap, mapPin, mapConnections, mapThresholds;
        Passage[] drawnPassages;
        Text mapLocation, mapShortcut, mapFold63, mapHeading, mapPorchLegend, mapInnerLegend;
        bool mapChinese;
        RectTransform mapChaseKey;
        Button mapButton;
        bool mapExpanded;
        int mapInputFrame = -1;

        void UpdateHousePlan()
        {
            var beat = storyDemo.step;
            bool hallConversation = currentRoom == Room.Hall && lines != null && !WaitingForBeat;
            bool show = (CanExplore || hallConversation) && !hud.BagIsOpen && !InPassages && beat != Beat.Displaced65 &&
                !waterSpace && houseRooms[(int)currentRoom].width > 0;
            if (!show)
            {
                if (miniMap) miniMap.gameObject.SetActive(false);
                if (beat == Beat.Maze) mapExpanded = false;
                return;
            }

            if (!miniMap) CreateHousePlan();
            if (mapChinese != StoryText.Chinese)
            {
                mapChinese = StoryText.Chinese;
                mapHeading.font = mapPorchLegend.font = mapInnerLegend.font = mapFold63.font = hud.StoryTypeface;
                mapHeading.text = StoryText.Display("House plan");
                mapPorchLegend.text = StoryText.Display("Porch exit");
                mapInnerLegend.text = StoryText.Display("Grandma’s inner room");
            }
            if (CanExplore && Input.GetKeyDown(KeyCode.M)) ToggleHousePlan();
            miniMap.gameObject.SetActive(true);
            mapButton.interactable = CanExplore;
            var passages = HouseActive63 ? CafeMap63() : ActiveHousePassages;
            if (drawnPassages != passages) DrawMapPassages(passages);
            Rect display = hud.OverlayRoot.rect;
            float fit = Mathf.Min((display.width - 40) / MapWidth, (display.height - 190) / MapHeight);
            miniMap.localScale = Vector3.one * Mathf.Min(fit, mapExpanded ? 1f : .42f);

            bool chasing = beat == Beat.Chase;
            for (int room = 0; room < mapRooms.Length; room++)
            {
                if (!mapRooms[room]) continue;
                mapNames[room].enabled = mapExpanded;
                mapNames[room].font = hud.StoryTypeface;
                mapNames[room].text = StoryText.Display(room == (int)Room.DeepRoom && InCafe63 ? "Glasshouse" : mapLabels[room]);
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
            mapLocation.font = mapShortcut.font = hud.StoryTypeface;
            mapLocation.text = StoryText.Display(InCafe63 && currentRoom==Room.DeepRoom ? "Inner room · Glasshouse" : houseLabels[(int)currentRoom]);
            mapShortcut.fontSize = mapExpanded ? 21 : 28;
            mapShortcut.text = StoryText.Display(mapExpanded ? "M  Close" : "M  Open");
            mapChaseKey.gameObject.SetActive(mapExpanded && chasing);
            mapFold63.gameObject.SetActive(mapExpanded && HouseActive63);
            if (mapExpanded && HouseActive63) mapFold63.text = StoryText.Display(FoldMapLabel63());
        }

        void CreateHousePlan()
        {
            miniMap = KitchenFrame(hud.OverlayRoot, "House plan", new Rect(0, 0, MapWidth, MapHeight), false);
            miniMap.anchorMin = miniMap.anchorMax = miniMap.pivot = Vector2.up;
            miniMap.anchoredPosition = new Vector2(24, -105);
            mapChinese = StoryText.Chinese;
            mapHeading = KitchenText(miniMap, "Map heading", new Rect(21, 8, 380, 37), "House plan", 29, FolioInk,
                TextAnchor.MiddleLeft, true);
            KitchenFill(miniMap, "Map heading rule", new Rect(21, 46, MapWidth - 42, 1), Brass);

            var sketch = KitchenRect(miniMap, "Room diagram", new Rect(2, 53, 574, 263));
            mapConnections = KitchenRect(sketch, "Door connections", new Rect(0, 0, 574, 263));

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
            mapThresholds = KitchenRect(sketch, "Door thresholds", new Rect(0, 0, 574, 263));
            mapPin = KitchenOvalShape(sketch, "Grace’s location", new Rect(0, 0, 12, 12), FolioInk, Color.white, .21f).rectTransform;
            KitchenFill(miniMap, "Map footer rule", new Rect(21, 319, MapWidth - 42, 1), Brass);
            mapLocation = KitchenText(miniMap, "Current room", new Rect(22, 322, 219, 36), "", 20, FolioInk,
                TextAnchor.MiddleLeft, true);
            mapFold63 = KitchenText(miniMap, "Marked doorway", new Rect(238, 322, 324, 36), "", 15, FolioMuted, TextAnchor.MiddleRight);
            mapChaseKey = KitchenRect(miniMap, "Pursuit destinations", new Rect(260, 322, 302, 36));
            KitchenOvalShape(mapChaseKey, "Porch color", new Rect(10, 12, 12, 12), MapWall, MapOutside, .12f);
            mapPorchLegend = KitchenText(mapChaseKey, "Porch exit", new Rect(28, 0, 81, 36), "Porch exit", 16, FolioMuted, TextAnchor.MiddleLeft);
            KitchenOvalShape(mapChaseKey, "Reunion color", new Rect(116, 12, 12, 12), MapWall, MapMemory, .12f);
            mapInnerLegend = KitchenText(mapChaseKey, "Grandma’s room", new Rect(134, 0, 168, 36), "Grandma’s inner room", 16,
                FolioMuted, TextAnchor.MiddleLeft);
            KitchenFill(miniMap, "Shortcut badge", new Rect(423, 8, 139, 34), MapWall);
            mapShortcut = KitchenText(miniMap, "Map control", new Rect(425, 8, 135, 34), "", 22, FolioPaper);
            mapButton = KitchenButton(miniMap, "Toggle the house plan", new Rect(0, 0, MapWidth, MapHeight), ToggleHousePlan);
            mapButton.GetComponent<Image>().color = Color.clear;
        }

        void DrawMapPassages(Passage[] passages)
        {
            drawnPassages = passages;
            foreach (RectTransform layer in new[] { mapConnections, mapThresholds })
                for (int i = layer.childCount - 1; i >= 0; i--)
                {
                    var child = layer.GetChild(i).gameObject;
                    child.SetActive(false);
                    Destroy(child);
                }

            foreach (var passage in passages)
            {
                // The porch is an outdoor exit. Grace reaches the garden from there in a later scene.
                if (!InCafe63 && passage.a == Room.Porch && passage.b == Room.Garden) continue;
                var (a, aFacing) = MapDoor(passage.a, passage.atA);
                var (b, bFacing) = MapDoor(passage.b, passage.atB);
                Vector2 first = a + aFacing * 7, last = b + bFacing * 7;
                MapStroke(a, first);
                if (aFacing.x == 0 && bFacing.x == 0)
                {
                    float y = aFacing.y > 0 && bFacing.y > 0 ? Mathf.Max(first.y, last.y) :
                        aFacing.y < 0 && bFacing.y < 0 ? Mathf.Min(first.y, last.y) : (first.y + last.y) * .5f;
                    Vector2 corner = new(first.x, y), nextCorner = new(last.x, y);
                    MapStroke(first, corner);
                    MapStroke(corner, nextCorner);
                    MapStroke(nextCorner, last);
                }
                else
                {
                    Vector2 corner = new(last.x, first.y);
                    MapStroke(first, corner);
                    MapStroke(corner, last);
                }
                MapStroke(last, b);
                KitchenFill(mapThresholds, "Door at " + houseLabels[(int)passage.a], new Rect(a.x - 3, a.y - 3, 6, 6), Brass);
                KitchenFill(mapThresholds, "Door at " + houseLabels[(int)passage.b], new Rect(b.x - 3, b.y - 3, 6, 6), Brass);
            }

            void MapStroke(Vector2 a, Vector2 b)
            {
                const float line = 3;
                if (Mathf.Abs(a.x - b.x) > .1f)
                    KitchenFill(mapConnections, "Room connection", new Rect(Mathf.Min(a.x, b.x), a.y - line / 2,
                        Mathf.Abs(a.x - b.x), line), MapWall);
                else if (Mathf.Abs(a.y - b.y) > .1f)
                    KitchenFill(mapConnections, "Room connection", new Rect(a.x - line / 2, Mathf.Min(a.y, b.y),
                        line, Mathf.Abs(a.y - b.y)), MapWall);
            }
        }

        static (Vector2 position, Vector2 outside) MapDoor(Room room, Vector2 threshold)
        {
            Rect cell = houseRooms[(int)room];
            float x = Mathf.Lerp(cell.xMin + 8, cell.xMax - 8, Mathf.InverseLerp(100, 1040, threshold.x));
            float y = Mathf.Lerp(cell.yMin + 6, cell.yMax - 6, Mathf.InverseLerp(246, 792, threshold.y));
            if (threshold.x < 140) return (new Vector2(cell.xMin, y), Vector2.left);
            if (room == Room.Garden) return (new Vector2(cell.xMax, y), Vector2.right);
            if (threshold.y > 665) return (new Vector2(x, cell.yMax), Vector2.up);
            return (new Vector2(x, cell.yMin), Vector2.down);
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
