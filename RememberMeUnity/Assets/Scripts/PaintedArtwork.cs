using System;
using UnityEngine;

namespace RememberMe
{
    // Input is sRGB artwork. Sprite coverage, data maps and lettering masks are separate.
    public static class PaintedArtwork
    {
        public enum Surface { Room, Figure, Photograph }
        public static void Restore(Color32[] source, Color32[] result, int width, int height, Surface surface)
        {
            if (result == source || source.Length != width * height || source.Length != result.Length)
                throw new ArgumentException("Artwork needs separate input and output buffers of equal size.");
            int castStrength = surface == Surface.Room ? 42 : surface == Surface.Figure ? 24 : 16;
            for (int y = 0, i = 0; y < height; ++y)
            for (int x = 0; x < width; ++x, ++i)
            {
                var p = source[i];
                if (p.a == 0) { result[i] = p; continue; }
                int r = p.r, g = p.g, b = p.b;
                // Reduce stipple only within a patch of similar paint. At a contour or a cutout
                // keep the source pixel, including the coloured fringe of an antialiased sprite.
                if (x > 0 && x + 1 < width && y > 0 && y + 1 < height && p.a == 255)
                {
                    var left = source[i-1]; var right = source[i+1];
                    var up = source[i-width]; var down = source[i+width];
                    if (Near(p,left) && Near(p,right) && Near(p,up) && Near(p,down))
                    {
                        r = (4*r + left.r + right.r + up.r + down.r + 4)/8;
                        g = (4*g + left.g + right.g + up.g + down.g + 4)/8;
                        b = (4*b + left.b + right.b + up.b + down.b + 4)/8;
                    }
                }
                // Select yellow-brown casts: grays, blue ribbons and red flowers retain their hues.
                int amber = Math.Max(0, Math.Min(r-b, 2*(g-b)));
                int balance = (Math.Min(amber,104)*castStrength + 128)/256;
                result[i] = new Color32((byte)Math.Max(0,r-balance), (byte)g,
                    (byte)Math.Min(255,b+balance), p.a);
            }
        }

        static bool Near(Color32 p, Color32 q) => q.a == 255 && Math.Abs(p.r-q.r) <= 12 &&
            Math.Abs(p.g-q.g) <= 12 && Math.Abs(p.b-q.b) <= 12;

        public static void Restore(Texture2D texture, Surface surface, bool discardPixels)
        {
            var source = texture.GetPixels32();
            var result = new Color32[source.Length];
            Restore(source, result, texture.width, texture.height, surface);
            texture.SetPixels32(result);
            texture.Apply(texture.mipmapCount > 1, discardPixels);
        }
    }
}
