using UnityEngine;
using UnityEngine.UI;

namespace RememberMe
{
    // A single, non-interactive mesh per sheet. All measurements are in the
    // same reference units as the text, even when the sheet is resized.
    internal sealed class AlbumLeaf : MaskableGraphic
    {
        internal float bookmarkX;
        internal bool dark;

        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            var rect = GetPixelAdjustedRect();
            float w = rect.width, h = rect.height;
            if (w < 46 || h < 48) return;

            void Vertex(float x, float y, Color shade) =>
                mesh.AddVert(new Vector3(rect.xMin + x, rect.yMin + y), shade, Vector2.zero);

            void Strip(float x, float y, float right, float top, Color lower, Color upper)
            {
                int start = mesh.currentVertCount;
                Vertex(x, y, lower);
                Vertex(x, top, upper);
                Vertex(right, top, upper);
                Vertex(right, y, lower);
                mesh.AddTriangle(start, start + 1, start + 2);
                mesh.AddTriangle(start, start + 2, start + 3);
            }

            // Keep fine rules at least one physical pixel on small screens.
            float pen = Mathf.Clamp(1f / canvas.scaleFactor, 1f, 2f);
            void Rule(float x, float y, float right, float top, Color shade)
            {
                if (Mathf.Abs(right-x) < pen) right = x + Mathf.Sign(right-x)*pen;
                if (Mathf.Abs(top-y) < pen) top = y + Mathf.Sign(top-y)*pen;
                Strip(Mathf.Min(x,right), Mathf.Min(y,top), Mathf.Max(x,right), Mathf.Max(y,top), shade, shade);
            }

            var rim = dark ? new Color(.94f,.80f,.52f,.44f) : new Color(.47f,.34f,.15f,.49f);
            var light = dark ? new Color(.41f,.64f,.57f,.11f) : new Color(1f,.99f,.92f,.40f);
            var patina = dark ? new Color(.03f,.06f,.05f,.17f) : new Color(.69f,.43f,.15f,.10f);
            Strip(0, -6, w, 0, Color.clear, new Color(.04f,.02f,.01f,.28f));
            Strip(0, 0, w, h, patina, light);
            float inset = dark ? 4 : 8;
            Rule(inset, inset, w-inset, inset+1, rim);
            Rule(inset, h-inset-1, w-inset, h-inset, rim);
            Rule(inset, inset+1, inset+1, h-inset-1, rim);
            Rule(w-inset-1, inset+1, w-inset, h-inset-1, rim);
            if (!dark)
            {
                // Small brass corner marks on the album paper.
                for (int corner = 0; corner < 4; corner++)
                {
                    float dx = (corner & 1) == 0 ? 1 : -1;
                    float dy = (corner & 2) == 0 ? 1 : -1;
                    float x = dx > 0 ? 5 : w-5;
                    float y = dy > 0 ? 5 : h-5;
                    Rule(x, y, x+dx*18, y+dy, rim);
                    Rule(x, y, x+dx, y+dy*18, rim);
                }
            }

            // The blue ribbon from Grandma's kitchen, with a pressed star.
            float center = bookmarkX > 0 ? bookmarkX : w + bookmarkX;
            float left = center-13, right = center+13;
            var blue = new Color(.16f,.34f,.47f);
            var glint = new Color(.29f,.52f,.64f);
            var thread = new Color(.79f,.88f,.87f,.58f);
            var gold = new Color(1f,.87f,.57f);
            Strip(left, h-35, right, h+1, blue, glint);
            Strip(left, h-10, right, h+1, Color.clear, new Color(.03f,.10f,.14f,.43f));
            int tail = mesh.currentVertCount;
            Vertex(left,h-35,blue);
            Vertex(center,h-35,blue);
            Vertex(right,h-35,blue);
            Vertex(left,h-44,blue);
            Vertex(right,h-44,blue);
            mesh.AddTriangle(tail,tail+1,tail+3);
            mesh.AddTriangle(tail+1,tail+2,tail+4);
            Rule(left+2,h-40,left+3,h,thread);
            Rule(right-3,h-40,right-2,h,thread);
            int star = mesh.currentVertCount;
            Vertex(center,h-21,gold);
            for (int i = 0; i < 10; i++)
            {
                float angle = i * Mathf.PI / 5 - .12f;
                float radius = i % 2 == 0 ? 8f : 3.8f;
                Vertex(center + Mathf.Sin(angle)*radius,h-21 + Mathf.Cos(angle)*radius,gold);
            }
            for (int i = 0; i < 10; i++)
                mesh.AddTriangle(star,star+1+i,star+1+(i+1)%10);
        }
    }
}
