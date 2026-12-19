using UnityEditor;
using UnityEngine;

namespace RememberMe.Editor
{
    sealed class PaintedArtworkImporter : AssetPostprocessor
    {
        public override uint GetVersion() => 2;

        void OnPostprocessTexture(Texture2D texture)
        {
            if (!(assetImporter is TextureImporter importer) || !importer.sRGBTexture) return;
            PaintedArtwork.Restore(texture, PaintedArtwork.ForPath(assetPath), false);
        }
    }
}
