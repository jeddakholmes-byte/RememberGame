using UnityEditor;
using UnityEngine;

namespace RememberMe.Editor
{
    public sealed class BakeryTextureImporter : AssetPostprocessor
    {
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
            settings.mipmapEnabled = false;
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
