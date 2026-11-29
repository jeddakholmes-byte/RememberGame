using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace RememberMe.Editor
{
    public static class GardenArtBuilder
    {
        const string Art = "Assets/Art/";
        const string Garden = Art + "GardenFinale/";
        const string Manifest = "Assets/Resources/KitchenChapter/GardenRoomArt.asset";

        [MenuItem("Remember Me/Assemble Garden Art")]
        public static void Assemble()
        {
            const string groundPath = Garden + "GardenGround.png";
            BuildGround(groundPath);
            var art = AssetDatabase.LoadAssetAtPath<GardenRoomArt>(Manifest);
            if (!art)
            {
                art = ScriptableObject.CreateInstance<GardenRoomArt>();
                AssetDatabase.CreateAsset(art, Manifest);
            }
            art.Ground = AssetDatabase.LoadAssetAtPath<Texture2D>(groundPath);
            art.PearTree = Prop("Tree");
            art.Bench = Prop("Bench");
            art.Birdbath = Prop("Birdbath");
            art.Daisies = Prop("Daisies");
            art.Lilies = Prop("Lilies");
            art.Fence = Prop("Fence");
            art.FenceSide = Prop("FenceSide");
            art.Box = Prop("Parcel");
            art.GrandmaSeated = ImportPose("GrandmaSeated");
            art.GraceSeated = ImportPose("GraceSeated");
            EditorUtility.SetDirty(art);
            AssetDatabase.SaveAssets();
        }

        static Sprite Prop(string name) => ReadSprite(Art + "Props/" + name + ".png");

        static Sprite ImportPose(string name)
        {
            string path = Garden + name + ".png";
            var importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null) throw new FileNotFoundException("Missing garden pose", path);
            if (importer.textureType != TextureImporterType.Sprite || importer.spriteImportMode != SpriteImportMode.Single)
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.mipmapEnabled = false;
                importer.alphaIsTransparency = true;
                importer.maxTextureSize = 512;
                importer.SaveAndReimport();
            }
            return ReadSprite(path);
        }

        static Sprite ReadSprite(string path) =>
            AssetDatabase.LoadAllAssetsAtPath(path).OfType<Sprite>().FirstOrDefault()
            ?? throw new FileNotFoundException("Missing garden sprite", path);

        static void BuildGround(string output)
        {
            const int width = 1152, height = 864;
            var lawn = new Texture2D(2, 2);
            var stone = new Texture2D(2, 2);
            var ground = new Texture2D(width, height, TextureFormat.RGB24, false);
            try
            {
                if (!lawn.LoadImage(File.ReadAllBytes(Art + "Ground/LawnTexture.png")) ||
                    !stone.LoadImage(File.ReadAllBytes(Art + "Ground/PathStone.png")))
                    throw new InvalidOperationException("Could not read the cemetery ground materials.");
                var lawnPixels = lawn.GetPixels32();
                var stonePixels = stone.GetPixels32();
                var pixels = new Color32[width * height];
                for (int row = 0; row < height; row++)
                for (int x = 0; x < width; x++)
                {
                    int y = height - 1 - row;
                    float offset = (x - 576) / 576f;
                    float pathCenter = 500 + 245 * Mathf.Sin(Mathf.Abs(offset) * Mathf.PI / 2);
                    float apron = 37 * Mathf.Exp(-offset * offset * 28);
                    float fringe = 12 * (Mathf.PerlinNoise(x * .07f, y * .07f) - .5f);
                    float paving = Mathf.SmoothStep(0, 1,
                        Mathf.InverseLerp(52 + apron, 33 + apron, Mathf.Abs(y - pathCenter) + fringe));
                    int grassIndex = Mirror((x + row / 5) * 2 / 3, lawn.width) +
                        Mirror((row + (width - x) / 8) * 2 / 3, lawn.height) * lawn.width;
                    int stoneIndex = Mirror(x * 3, stone.width) + Mirror(row * 3, stone.height) * stone.width;
                    Color color = Color.Lerp(lawnPixels[grassIndex], stonePixels[stoneIndex], paving);
                    float detail = Mathf.PerlinNoise(x * .012f, y * .011f);
                    float shade = (.89f + .14f * detail) * (1 - .14f * Mathf.Pow(Mathf.Abs(offset), 3));
                    shade *= Mathf.Lerp(.77f, 1, Mathf.SmoothStep(0, 1, y / 320f));
                    pixels[row * width + x] = new Color(color.r * shade, color.g * shade, color.b * shade);
                }
                ground.SetPixels32(pixels);
                ground.Apply(false);
                byte[] encoded = ground.EncodeToPNG();
                if (!File.Exists(output) || !File.ReadAllBytes(output).SequenceEqual(encoded))
                {
                    File.WriteAllBytes(output, encoded);
                    AssetDatabase.ImportAsset(output, ImportAssetOptions.ForceSynchronousImport);
                }
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(lawn);
                UnityEngine.Object.DestroyImmediate(stone);
                UnityEngine.Object.DestroyImmediate(ground);
            }
        }

        static int Mirror(int position, int length)
        {
            int offset = position % (2 * length);
            return offset < length ? offset : 2 * length - offset - 1;
        }
    }
}
