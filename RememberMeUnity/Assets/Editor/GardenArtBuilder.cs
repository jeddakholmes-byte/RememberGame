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

    }
}
