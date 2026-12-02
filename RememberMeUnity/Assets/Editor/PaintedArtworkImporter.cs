using UnityEditor;
using UnityEngine;

namespace RememberMe.Editor
{
    sealed class PaintedArtworkImporter : AssetPostprocessor
    {
        public override uint GetVersion() => 1;
        void OnPostprocessTexture(Texture2D texture)
        {
            if (!(assetImporter is TextureImporter importer) || !importer.sRGBTexture) return;
            bool artwork = assetPath.StartsWith("Assets/Art/") || assetPath.StartsWith("Assets/Resources/ExpressionSheets/") ||
                assetPath.StartsWith("Assets/Resources/KitchenChapter/Art/") || assetPath.StartsWith("Assets/Resources/Story/");
            // Act I story plates are individually painted masters. Other exclusions carry coverage,
            // layout or animation timing rather than pigment.
            if (!artwork || assetPath.StartsWith("Assets/Art/Story/") || assetPath.Contains("/Reference/") ||
                assetPath.EndsWith("/ContactShadow.png") || assetPath.EndsWith("/GraceInkTime.png") ||
                assetPath.EndsWith("/InventoryGrid.png") || assetPath.EndsWith("/MemoryDoorOpening65.png")) return;
            bool figure = assetPath.Contains("/Actors/") || assetPath.Contains("/Portraits/") ||
                assetPath.Contains("/ExpressionSheets/") || assetPath.Contains("Grace") ||
                assetPath.Contains("Grandma") || assetPath.Contains("Father") || assetPath.Contains("Family");
            PaintedArtwork.Restore(texture, figure ? PaintedArtwork.Surface.Figure : PaintedArtwork.Surface.Room, false);
        }
    }
}
