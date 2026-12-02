using System.IO;
using UnityEditor;
using UnityEngine;

namespace RememberMe.Editor
{
    public static class RoomBuild59
    {
        public static void Prepare()
        {
            PlayerSettings.bundleVersion="63.0";
            const string folder="Assets/Resources/RoomLayers59/Props/";
            var atlas=AssetDatabase.LoadAssetAtPath<Texture2D>(folder+"KitchenUnitsAtlas.png");
            var names=new[]{"FlourCupboard","StoveCounter","Refrigerator","ServingCupboard"};
            var cuts=new[]{0,620,1370,1710,2172};
            for(int i=0;i<names.Length;i++)
            {
                int left=Mathf.RoundToInt(cuts[i]*atlas.width/2172f);
                int right=Mathf.RoundToInt(cuts[i+1]*atlas.width/2172f);
                var texture=new Texture2D(right-left,atlas.height,TextureFormat.RGBA32,false);
                texture.SetPixels(atlas.GetPixels(left,0,right-left,atlas.height));
                texture.Apply();
                File.WriteAllBytes(folder+names[i]+".png",texture.EncodeToPNG());
                Object.DestroyImmediate(texture);
            }
            var memory=AssetDatabase.LoadAssetAtPath<Texture2D>(folder+"MemoryBuiltinsAtlas.png");
            var memoryNames=new[]{"MemoryHearth","MemoryBookcase","MemoryWindowSeat"};
            var memoryCuts=new[]{0,730,1520,2172};
            for(int i=0;i<memoryNames.Length;i++)
            {
                int left=Mathf.RoundToInt(memoryCuts[i]*memory.width/2172f);
                int right=Mathf.RoundToInt(memoryCuts[i+1]*memory.width/2172f);
                int bottom=i==2?Mathf.RoundToInt(107*memory.height/724f):0;
                int top=i==2?Mathf.RoundToInt(287*memory.height/724f):memory.height;
                var texture=new Texture2D(right-left,top-bottom,TextureFormat.RGBA32,false);
                texture.SetPixels(memory.GetPixels(left,bottom,right-left,top-bottom));texture.Apply();
                File.WriteAllBytes(folder+memoryNames[i]+".png",texture.EncodeToPNG());
                Object.DestroyImmediate(texture);
            }
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            foreach(var path in Directory.GetFiles(folder,"*.png"))
            {
                if(path.EndsWith("Atlas.png"))continue;
                AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceSynchronousImport|ImportAssetOptions.ForceUpdate);
                var source=AssetDatabase.LoadAssetAtPath<Texture2D>(path);
                var pixels=source.GetPixels32();
                int left=source.width,right=0,bottom=source.height,top=0;
                for(int y=0;y<source.height;y++)for(int x=0;x<source.width;x++)
                    if(pixels[y*source.width+x].a>128){left=Mathf.Min(left,x);right=Mathf.Max(right,x);bottom=Mathf.Min(bottom,y);top=Mathf.Max(top,y);}
                left=Mathf.Max(0,left-2);right=Mathf.Min(source.width-1,right+2);
                bottom=Mathf.Max(0,bottom-2);top=Mathf.Min(source.height-1,top+2);
                if(left==0 && right==source.width-1 && bottom==0 && top==source.height-1)continue;
                var trimmed=new Texture2D(right-left+1,top-bottom+1,TextureFormat.RGBA32,false);
                trimmed.SetPixels(source.GetPixels(left,bottom,trimmed.width,trimmed.height));trimmed.Apply();
                File.WriteAllBytes(path,trimmed.EncodeToPNG());Object.DestroyImmediate(trimmed);
            }
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            Debug.Log("V59_ROOM_IMAGES_READY: separate PNGs for each physical room object.");
        }
        public static void Windows(){Prepare();Act1Builder.Build();}
        public static void Web(){Prepare();WebBuild.Build();}
    }
}
