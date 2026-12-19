using System;
using System.IO;
using UnityEngine;

namespace RememberMe
{
    // One palette per material or light source, applied in sRGB before sprite packing.
    // Use the same profile on adjacent atlas frames: no per-frame exposure adjustments.
    public static class PaintedArtwork
    {
        public enum Surface { None, Room, Figure, Portrait, Object, Garden, Night, Oven, Photograph, Story, Dawn }

        // Accept a Unity project path, including for assets that bypass the texture importer.
        public static Surface ForPath(string path)
        {
            string name = Path.GetFileNameWithoutExtension(path);
            if (path.Contains("/Reference/") || path.Contains("/Welcome/") ||
                name == "ContactShadow" || name == "GraceInkTime" || name == "InventoryGrid" ||
                name == "MemoryDoorOpening65" || name == "HousePlan41") return Surface.None;
            if (path.Contains("/Actors/")) return Surface.Figure;
            if (path.Contains("/Portraits/") || path.Contains("/ExpressionSheets/")) return Surface.Portrait;
            if (path.Contains("/Cafe63/"))
                return name == "Counter" || name == "SearchProps63" ? Surface.Object : Surface.Figure;
            if (path.Contains("/FamilyFilms/")) return name == "SleeplessDawn68" ? Surface.Dawn : Surface.Story;
            if (path.Contains("/Bakery64/"))
            {
                if (name == "Kitchen" || name == "Food" || name == "Stir" || name == "BakerySetup67" ||
                    name == "BowlHandoff67" || name == "PointToTin") return Surface.Oven;
                return name.Contains("Bust") ? Surface.Portrait : Surface.Figure;
            }
            if (path.Contains("/GardenFinale/")) return name == "GardenGround" ? Surface.Garden : Surface.Figure;
            if (path.Contains("/Props/") || path.Contains("/SetDressing/")) return Surface.Object;
            if (path.Contains("/Ground/"))
            {
                if (name.Contains("Rain")) return Surface.Night;
                return name == "Flashback" || name == "Hall" || name == "Study" ? Surface.Room : Surface.Garden;
            }
            if (path.Contains("/RoomLayers59/"))
                return name.Contains("Night") || name.Contains("Rain") ? Surface.Night : Surface.Room;
            if (path.Contains("/Story/Night/") || name == "TitleWindowRain72" || name == "WalkHomeInRain")
                return Surface.Night;
            if (path.Contains("/Story/"))
            {
                if (name == "TitleWindowMorning72") return Surface.Dawn;
                if (name.StartsWith("TitleMusic") || name.StartsWith("TitleWinding") ||
                    name == "GuideButterfly" || name == "BagMedallion") return Surface.Object;
                return Surface.Story;
            }
            if (path.Contains("/Story65/"))
            {
                if (name.StartsWith("Happy")) return Surface.Portrait;
                if (name == "GreenhouseFarewell" || name == "WindAtHome72") return Surface.Dawn;
                return name == "PantryIngredients" ? Surface.Oven : Surface.Story;
            }
            if (!path.Contains("/KitchenChapter/Art/")) return Surface.None;
            switch (name)
            {
                case "Boy41": case "Bench41": case "Baking41": case "BakingPhoto57":
                case "Photograph": case "LivingRoomPhoto": case "PhotoCornerBent57": return Surface.Photograph;
                case "Bed": case "Quilt": case "ChairV3": case "Parcel": case "NotesV3":
                case "StarSeal41": case "Stamp41": case "RecipeFold41": case "CompassV3":
                case "CollarV3": case "Card0": case "Card1": case "Card2": return Surface.Object;
                case "BiscuitBake41": case "PantryLinen41": case "Press41": case "IngredientArtwork":
                case "StirringAtlas": case "PantryCrocks": case "Kitchen": return Surface.Oven;
                case "Grace": case "GraceDiagonal": case "Grandma": case "GrandmaFourStep":
                case "MomStride": case "FatherV3": case "FatherRemembered": case "FatherStride":
                case "FamilyMotion57": case "FamilyEscort": case "FamilyDoorActions": return Surface.Figure;
                case "InnerWallNight58": case "RainPorch": case "CareNight68": case "Hall": return Surface.Night;
                case "Bedroom": case "DiningRoom": case "GrandmaBedroom": case "HallDay": case "StudyV3":
                case "Parlor": case "InnerWallDay58": case "LightCourt": case "LightCourtDay":
                case "LightWellDoorway": case "Vestibule": case "VestibuleDay": return Surface.Room;
                case "SofaTogether67": case "SofaEnding57": case "SofaPhotoView67": return Surface.Dawn;
                default: return Surface.Story;
            }
        }

        readonly struct Palette
        {
            public readonly int cast, detail;
            public readonly int[] red, green, blue;
            // Offsets peak in the shadow and light washes. Preserve paper white and ink black.
            public Palette(int amber, int relief, int sr, int sg, int sb, int hr, int hg, int hb)
            {
                cast = amber;
                detail = relief;
                red = new int[256]; green = new int[256]; blue = new int[256];
                for (int l = 0; l < 256; l++)
                {
                    double t = l / 255.0;
                    double shade = 6.75 * t * (1-t) * (1-t), light = 6.75 * (1-t) * t * t;
                    red[l] = (int)Math.Round(sr*shade + hr*light);
                    green[l] = (int)Math.Round(sg*shade + hg*light);
                    blue[l] = (int)Math.Round(sb*shade + hb*light);
                }
            }
        }

        static Palette PaletteFor(Surface surface)
        {
            // Cooler wood shadows, quieter skin highlights, richer foliage. The lamp on
            // the box and the edges of the key must agree throughout the cover dissolve.
            switch (surface)
            {
                case Surface.Figure:     return new Palette(19, 4, -3, 0, 4, 5, 2, 0);
                case Surface.Portrait:   return new Palette(14, 3, -2, 0, 4, 6, 3, 1);
                case Surface.Garden:     return new Palette(32, 3, -6, 2, 5, 6, 5, -3);
                case Surface.Night:      return new Palette(10, 3, 1, 5, 10, 6, 2, -3);
                case Surface.Oven:       return new Palette(19, 4, -5, 0, 5, 10, 5, -3);
                case Surface.Photograph: return new Palette(5,  2,  4, 3, 3, 5, 1, -5);
                case Surface.Story:      return new Palette(15, 3, -4, 0, 6, 7, 3, -2);
                case Surface.Dawn:       return new Palette(9,  3, -3, 5, 8, 10, 7, 1);
                case Surface.Object:     return new Palette(22, 5, -5, 0, 4, 6, 4, -1);
                default:                 return new Palette(34, 4, -6, 0, 5, 7, 4, -2);
            }
        }

        static int Value(Color32 p) => (54*p.r + 183*p.g + 19*p.b + 128) >> 8;
        static byte Channel(int c) => (byte)(c < 0 ? 0 : c > 255 ? 255 : c);
        static Color32 Wash(Color32 p, int l, int edge, in Palette palette)
        {
            int amber = Math.Max(0, Math.Min(p.r-p.b, 2*(p.g-p.b)));
            int correction = (Math.Min(amber,104)*palette.cast + 128) >> 8;
            return new Color32(Channel(p.r + palette.red[l] - correction + edge),
                Channel(p.g + palette.green[l] + edge),
                Channel(p.b + palette.blue[l] + correction + edge), p.a);
        }

        public static void Restore(Color32[] source, Color32[] result, int width, int height, Surface surface)
        {
            if (result == source || source.Length != width * height || source.Length != result.Length)
                throw new ArgumentException("Artwork needs separate input and output buffers of equal size.");
            if (surface == Surface.None) { Array.Copy(source, result, source.Length); return; }
            var palette = PaletteFor(surface);
            for (int y = 0, i = 0; y < height; ++y)
            for (int x = 0; x < width; ++x, ++i)
            {
                var p = source[i];
                if (p.a == 0) { result[i] = p; continue; }
                int l = Value(p), edge = 0;
                if (x > 0 && x + 1 < width && y > 0 && y + 1 < height && p.a == 255)
                {
                    var a = source[i-1]; var b = source[i+1];
                    var c = source[i-width]; var d = source[i+width];
                    // Never sample a transparent neighbour. Recover small brush contours
                    // without ringing along eyes, window frames or atlas boundaries.
                    if ((a.a & b.a & c.a & d.a) == 255)
                    {
                        int da = l-Value(a), db = l-Value(b), dc = l-Value(c), dd = l-Value(d);
                        int span = Math.Max(Math.Max(Math.Abs(da),Math.Abs(db)),Math.Max(Math.Abs(dc),Math.Abs(dd)));
                        int high = da + db + dc + dd;
                        if (span < 9) edge = -high/12;
                        else if (span < 76) edge = Math.Max(-6, Math.Min(6, high*palette.detail/64));
                    }
                }
                result[i] = Wash(p, l, edge, in palette);
            }
        }

        public static void Restore(Texture2D texture, Surface surface, bool discardPixels)
        {
            if (surface == Surface.None) return;
            var source = texture.GetPixels32();
            var result = new Color32[source.Length];
            Restore(source, result, texture.width, texture.height, surface);
            texture.SetPixels32(result);
            texture.Apply(texture.mipmapCount > 1, discardPixels);
        }

        // Streamed plates are already at presentation resolution. Apply the palette once
        // in-place, without allocating a second image or sharpening across film panels.
        public static void FinishStream(Texture2D texture, string assetPath)
        {
            var surface = ForPath(assetPath);
            if (surface != Surface.None)
            {
                var palette = PaletteFor(surface);
                var pixels = texture.GetPixels32();
                for (int i = 0; i < pixels.Length; ++i)
                {
                    var p = pixels[i];
                    if (p.a != 0) pixels[i] = Wash(p, Value(p), 0, in palette);
                }
                texture.SetPixels32(pixels);
            }
            texture.Apply(texture.mipmapCount > 1, true);
        }
    }
}
