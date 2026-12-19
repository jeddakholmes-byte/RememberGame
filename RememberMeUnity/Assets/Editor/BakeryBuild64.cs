using UnityEditor;
using UnityEngine;

namespace RememberMe.Editor
{
    public sealed class BakeryTextureImporter : AssetPostprocessor
    {
        public override uint GetVersion() => 1;

        void OnPreprocessTexture()
        {
            if (!assetPath.StartsWith("Assets/Resources/Bakery64/", System.StringComparison.Ordinal) &&
                !assetPath.StartsWith("Assets/Resources/Story65/", System.StringComparison.Ordinal)) return;
            var settings = (TextureImporter)assetImporter;
            settings.textureType = TextureImporterType.Default;
            settings.alphaIsTransparency = true;
            settings.wrapMode = TextureWrapMode.Clamp;
            settings.npotScale = TextureImporterNPOTScale.None;
            settings.maxTextureSize = 4096;
            // These painted icons are sampled at as little as 30–50 screen pixels.
            // Keep character sheets and close-up panels at their original settings.
            bool ingredients = assetPath == "Assets/Resources/Bakery64/Food.png" ||
                assetPath == "Assets/Resources/Story65/PantryIngredients.png";
            settings.mipmapEnabled = ingredients;
            if (ingredients)
            {
                settings.mipmapFilter = TextureImporterMipFilter.BoxFilter;
                settings.filterMode = FilterMode.Trilinear;
                settings.mipMapBias = -.35f;
            }
            settings.textureCompression = TextureImporterCompression.Uncompressed;
        }
    }

    public static class BakeryBuild64
    {
        const string Version = "77.0";

        public static void Web()
        {
            PlayerSettings.bundleVersion = Version;
            KitchenFlowCheck.Verify();
            WebBuild.Build();
        }

        public static void Windows()
        {
            PlayerSettings.bundleVersion = Version;
            KitchenFlowCheck.Verify();
            Act1Builder.Build();
        }
    }
}
