// Run on an isolated editor project. Copy this file to Assets/Editor, copy
// PaintedArtwork.cs to Assets, and pass -executeMethod VerifyPaint.Run -auditSource <original Assets>.
using System;
using System.IO;
using System.Collections.Generic;
using RememberMe;
using UnityEngine;
using Surface = RememberMe.PaintedArtwork.Surface;

public static class VerifyPaint
{
    public static void Run()
    {
        var args = Environment.GetCommandLineArgs();
        int arg = Array.IndexOf(args,"-auditSource");
        var root = arg < 0 ? Application.dataPath : Path.GetFullPath(args[arg+1]);
        var skip = new HashSet<string> {
            "Assets/Welcome/2d-template.png",
            "Assets/Art/GardenFinale/Reference/GardenV3.jpg", "Assets/Art/GardenFinale/Reference/WaveV3.jpg",
            "Assets/Art/SetDressing/ContactShadow.png", "Assets/Art/Props/MemoryDoorOpening65.png",
            "Assets/Resources/KitchenChapter/Art/GraceInkTime.png", "Assets/Resources/Story/InventoryGrid.png",
            "Assets/Resources/KitchenChapter/Art/HousePlan41.bytes"
        };
        var totals = new Dictionary<Surface,int>();
        long pixels = 0;
        int count = 0, imported = 0, streamed = 0;
        foreach (var file in Directory.EnumerateFiles(root, "*", SearchOption.AllDirectories))
        {
            string ext = Path.GetExtension(file).ToLowerInvariant();
            if (ext != ".png" && ext != ".jpg" && ext != ".bytes") continue;
            string path = "Assets/" + file.Substring(root.Length).TrimStart(Path.DirectorySeparatorChar).Replace('\\','/');
            if (!File.Exists(file + ".meta")) throw new Exception("Missing Unity metadata for " + path);
            Surface surface = PaintedArtwork.ForPath(path);
            if ((surface == Surface.None) != skip.Remove(path)) throw new Exception("Unexpected profile for " + path);
            var tex = new Texture2D(2,2,TextureFormat.RGBA32,false);
            try
            {
                if (!tex.LoadImage(File.ReadAllBytes(file))) throw new Exception("Cannot decode " + path);
                count++;
                if (surface == Surface.None) continue;
                totals.TryGetValue(surface,out var n);
                totals[surface] = n+1;
                var src = tex.GetPixels32();
                var dst = new Color32[src.Length];
                PaintedArtwork.Restore(src,dst,tex.width,tex.height,surface);
                bool changed = false;
                for (int i = 0; i < src.Length; ++i)
                {
                    var a = src[i]; var b = dst[i];
                    bool rgb = a.r != b.r || a.g != b.g || a.b != b.b;
                    if (a.a != b.a || (a.a == 0 && rgb)) throw new Exception("Coverage changed in " + path);
                    changed |= rgb;
                }
                if (!changed) throw new Exception("No painted pixels adjusted in " + path);
                if (ext == ".bytes" || path.Contains("/StreamingAssets/"))
                {
                    PaintedArtwork.FinishStream(tex,path);
                    if (tex.isReadable) throw new Exception("Stream retained CPU copy for " + path);
                    streamed++;
                }
                else imported++;
                pixels += src.Length;
            }
            finally { UnityEngine.Object.DestroyImmediate(tex); }
            if (count % 20 == 0) GC.Collect();
        }
        foreach (var total in totals) Debug.Log("PAINT " + total.Key + " " + total.Value);
        if (skip.Count != 0 || imported == 0 || streamed == 0)
            throw new Exception("Asset inventory is incomplete: " + string.Join(", ",skip));
        Debug.Log($"PAINT_REVIEW_PASS files={count} imported={imported} streamed={streamed} pixels={pixels}");
    }
}
