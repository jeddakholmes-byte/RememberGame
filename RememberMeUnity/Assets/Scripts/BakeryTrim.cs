using UnityEngine;
using UnityEngine.UI;

namespace RememberMe
{
    // One small, non-interactive foil layer per printed card. No fonts or textures
    // are needed for the selected mark, including with the Chinese typeface.
    internal sealed class BakeryTrim : MaskableGraphic
    {
        public bool Ribbon;

        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            Rect r = rectTransform.rect;
            void Stroke(Vector2 a, Vector2 b, float width, Color tint)
            {
                Vector2 normal = Vector2.Perpendicular(b - a).normalized * (width * .5f);
                int v = mesh.currentVertCount;
                mesh.AddVert(a + normal, tint, Vector2.zero);
                mesh.AddVert(b + normal, tint, Vector2.zero);
                mesh.AddVert(b - normal, tint, Vector2.zero);
                mesh.AddVert(a - normal, tint, Vector2.zero);
                mesh.AddTriangle(v, v + 1, v + 2);
                mesh.AddTriangle(v, v + 2, v + 3);
            }

            if (Ribbon)
            {
                Vector2 p = new(r.xMin, r.yMax);
                mesh.AddVert(p, color, Vector2.zero);
                mesh.AddVert(p + new Vector2(22, 0), color, Vector2.zero);
                mesh.AddVert(p + new Vector2(22, -28), color, Vector2.zero);
                mesh.AddVert(p + new Vector2(11, -22), color, Vector2.zero);
                mesh.AddVert(p + new Vector2(0, -28), color, Vector2.zero);
                mesh.AddTriangle(0, 1, 3);
                mesh.AddTriangle(1, 2, 3);
                mesh.AddTriangle(0, 3, 4);
                Color thread = new(1, .95f, .8f);
                Stroke(p + new Vector2(5, -12), p + new Vector2(10, -17), 2.5f, thread);
                Stroke(p + new Vector2(8, -17), p + new Vector2(17, -7), 2.5f, thread);
                return;
            }

            // Folded corners and a narrow highlight along the top edge.
            float inset = r.height < 60 ? 3 : 5;
            float cut = inset;
            float l = r.xMin + inset, t = r.yMax - inset, b = r.yMin + inset, h = r.xMax - inset;
            Stroke(new(l + cut, t), new(h - cut, t), 1, color);
            Stroke(new(l + cut, b), new(h - cut, b), 1, color);
            Stroke(new(l, b + cut), new(l, t - cut), 1, color);
            Stroke(new(h, b + cut), new(h, t - cut), 1, color);
            Stroke(new(l, t - cut), new(l + cut, t), 1, color);
            Stroke(new(h, t - cut), new(h - cut, t), 1, color);
            Stroke(new(l, b + cut), new(l + cut, b), 1, color);
            Stroke(new(h, b + cut), new(h - cut, b), 1, color);
            Stroke(new(r.xMin, r.yMax - 1), new(r.xMax, r.yMax - 1), 2, new Color(1, .97f, .88f, .14f));
        }
    }
}
