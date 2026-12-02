using UnityEditor;
using UnityEngine;

namespace RememberMe.Editor
{
    public sealed class RoomArt59Importer : AssetPostprocessor
    {
        void OnPreprocessTexture()
        {
            if(!assetPath.StartsWith("Assets/Resources/RoomLayers59/"))return;
            var importer=(TextureImporter)assetImporter;
            importer.textureType=TextureImporterType.Sprite;
            importer.spriteImportMode=SpriteImportMode.Single;
            importer.spritePixelsPerUnit=100;
            var settings=new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            bool memoryGround=assetPath.EndsWith("MemoryHallBase.png") || assetPath.EndsWith("MemoryHallRainBase.png") ||
                assetPath.EndsWith("MemoryHall65.png");
            settings.spriteAlignment=(int)SpriteAlignment.Custom;
            settings.spritePivot=memoryGround?new Vector2(.5f,0):new Vector2(.5f,.5f);
            settings.spriteMeshType=SpriteMeshType.FullRect;
            importer.SetTextureSettings(settings);
            if(memoryGround)importer.spritePixelsPerUnit=96;
            importer.isReadable=assetPath.Contains("/Props/");
            importer.alphaIsTransparency=true;
            importer.mipmapEnabled=false;
            importer.wrapMode=TextureWrapMode.Clamp;
            importer.filterMode=FilterMode.Bilinear;
            importer.maxTextureSize=4096;
            importer.textureCompression=TextureImporterCompression.Uncompressed;
        }
    }
}
