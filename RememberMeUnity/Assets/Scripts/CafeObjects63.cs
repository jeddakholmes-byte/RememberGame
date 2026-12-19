using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

namespace RememberMe
{
    public sealed partial class KitchenPrototype
    {
        readonly Dictionary<string,Texture2D> cafeTextures63=new Dictionary<string,Texture2D>();
        readonly Dictionary<string,Sprite> cafeSprites63=new Dictionary<string,Sprite>();
        GameObject orderObjects63;
        static readonly Rect[] counterPieces63={
            new(11,594,265,253),new(298,585,268,271),new(584,595,272,251),new(872,631,272,178),
            new(8,362,272,140),new(328,296,208,272),new(588,296,263,272),new(872,329,272,207),
            new(8,22,272,245),new(296,41,272,207),new(584,21,272,246),new(872,36,272,217)};
        static readonly string[] counterNames63={"Unpressed dough","Star biscuit","Crooked star biscuit","Dented oven tray",
            "Blue-rimmed plate","Paper bag","Biscuit tin","Wrapped halves","Café sign","Blue checked cloth","Button till","Scissors"};

        Texture2D CafeTexture63(string file)
        {
            if(cafeTextures63.TryGetValue(file,out var old))return old;
            cafeTextures63[file]=null;
            string path=Path.Combine(Application.streamingAssetsPath,"Cafe63",file);
            if(Application.platform==RuntimePlatform.WebGLPlayer || path.Contains("://"))
            {
                StartCoroutine(RequestCafeTexture63(file,path));return null;
            }
            try
            {
                var data = File.ReadAllBytes(path);
                var tex=new Texture2D(2,2,TextureFormat.RGBA32,false);
                if(!tex.LoadImage(data)) {Destroy(tex);cafeTextures63.Remove(file);return null;}
                return CacheCafeArt(file,tex);
            }
            catch(IOException error){cafeTextures63.Remove(file);Debug.LogWarning("Café artwork "+file+": "+error.Message);return null;}
        }
        Texture2D CacheCafeArt(string file,Texture2D tex)
        {
            PaintedArtwork.FinishStream(tex,"Assets/StreamingAssets/Cafe63/"+file);
            tex.name=file;tex.wrapMode=TextureWrapMode.Clamp;
            return cafeTextures63[file]=tex;
        }
        IEnumerator RequestCafeTexture63(string file,string url)
        {
            // The null entry coalesces simultaneous requests, never a permanent negative cache.
            for(int attempt=0;attempt<3;attempt++)
            {
                using var request=UnityWebRequestTexture.GetTexture(url.Replace("\\","/"));
                request.timeout=12;
                yield return request.SendWebRequest();
                if(request.result==UnityWebRequest.Result.Success)
                {
                    CacheCafeArt(file,DownloadHandlerTexture.GetContent(request));
                    break;
                }
                if(attempt==2 || request.responseCode==404)
                {
                    cafeTextures63.Remove(file);
                    Debug.LogWarning("Café artwork "+file+": "+request.error);
                    yield break;
                }
                yield return new WaitForSecondsRealtime(.4f*(attempt+1));
            }
            if(InCafe63)
            {
                // First WebGL request can finish while a menu or spoken line is open.
                bool busy=lines!=null || choices!=null || WaitingForBeat || CafeWorkbenchOpen63;
                if(CafeWorkbenchOpen63)PaintWorkbench63();
                while(busy && InCafe63)
                {
                    yield return null;
                    busy=lines!=null || choices!=null || WaitingForBeat || CafeWorkbenchOpen63;
                }
                if(InCafe63) ConfigureStoryRoom();
            }
        }
        Sprite OrderSprite63(string key,Texture2D tex,Rect bounds)
        {
            if(!tex)return null;
            if(cafeSprites63.TryGetValue(key,out var old))return old;
            var art=Sprite.Create(tex,bounds,new Vector2(.5f,0),Ppu,0,SpriteMeshType.FullRect);
            art.name=key;cafeSprites63[key]=art;roomPropSprites.Add(art);return art;
        }
        Sprite CounterPiece63(int index)=>OrderSprite63(counterNames63[index],CafeTexture63("Counter.png"),counterPieces63[index]);
        void BoardArt63(RectTransform parent,int index,Rect bounds)
        {
            var image=KitchenRect(parent,counterNames63[index],bounds).gameObject.AddComponent<Image>();
            image.sprite=CounterPiece63(index);image.preserveAspect=true;image.raycastTarget=false;
            if(!image.sprite)image.enabled=false;
        }
        void ClearCafeOrders63()
        {
            if(!orderObjects63)return;
            orderObjects63.SetActive(false);Destroy(orderObjects63);orderObjects63=null;
        }
        SpriteRenderer PaintProp63(string label,Sprite art,Vector2 feet,float width,float height,int depthOffset=0)
        {
            if(!art)return null;
            if(!orderObjects63){orderObjects63=new GameObject("Café order objects");orderObjects63.transform.SetParent(transform,false);}
            float scale=Mathf.Min(width/art.rect.width,height/art.rect.height);
            var piece=Prop(label,art,feet,art.rect.width*scale,art.rect.height*scale);
            if(label!="Grandpa" && label!="Mom")BindRoomLayer(piece);
            piece.transform.SetParent(orderObjects63.transform,true);
            piece.sortingOrder=ActorView.Depth(World(feet+Vector2.up*depthOffset).y);
            return piece;
        }
        void CafeProp63(int id,Vector2 feet,float width,float height,string label=null)
        {
            bool shopTable=HouseActive63 && Order63.stage>=CafeStage63.Reopen && currentRoom==ShopRoom63;
            int supportDepth=shopTable?100:(currentRoom==Room.Garden || currentRoom==Room.Dining)?68:45;
            var prop=PaintProp63(counterNames63[id],CounterPiece63(id),feet,width,height,supportDepth);
            if(!prop)return;
            if (currentRoom == Room.Kitchen && Order63.stage <= CafeStage63.CafeBake)
                prop.sortingOrder = ActorView.Depth(World(new Vector2(feet.x, 331)).y) + 1;
            if(id<=2)prop.sortingOrder+=35;
            if(currentRoom==Room.Study && studyDesk && (id==4 || id==2))
                prop.sortingOrder=studyDesk.sortingOrder+(id==4?6:7);
            if(id==9)prop.sortingOrder-=8;
            if(string.IsNullOrEmpty(label))return;
            var go=new GameObject("Hand-lettered shop name");go.transform.SetParent(orderObjects63.transform,false);
            go.transform.position=World(feet-new Vector2(0,height*.52f));
            var words=go.AddComponent<TextMesh>();words.anchor=TextAnchor.MiddleCenter;words.alignment=TextAlignment.Center;
            words.font=hud.StoryTypeface;words.fontSize=40;words.characterSize=.018f;
            words.color=new Color(.18f,.14f,.10f);words.text=label=="The Crooked Star"?"CROOKED\nSTAR":"BUTTON\nCAFÉ";
            var ink=go.GetComponent<MeshRenderer>();ink.sharedMaterial=hud.StoryTypeface.material;ink.sortingOrder=prop.sortingOrder+1;
            var box=ink.bounds.size;
            if(box.x>0 && box.y>0)
                go.transform.localScale=Vector3.one*Mathf.Min(width*.52f/(box.x*Ppu),height*.42f/(box.y*Ppu));
        }
        void DrawTablePiece63(string name,Vector2 feet,float w,float h)
        {
            var tex=Resources.Load<Texture2D>("RoomLayers59/Props/"+name);
            if(!tex)return;
            var prop=PaintProp63(name,OrderSprite63(name,tex,new Rect(0,0,tex.width,tex.height)),feet,w,h);
            if(prop && name=="TeaTable")RoomLayout59.Solid(prop,new Rect(feet.x-17,feet.y-12,34,11),Ppu,0);
        }
        void CafeChair63(Vector2 feet)=>DrawTablePiece63("Chair",feet,69,79);
        void CafeSeatedGrandpa63()
        {
            var tex=CafeTexture63("Grandpa.png");
            // His coat overlaps the seat cushion. The chair arm and parcel conceal the knees.
            var lap=OrderSprite63("Grandpa seated at the café",tex,new Rect(70,87,187,327));
            var figure=PaintProp63("Grandpa",lap,new Vector2(872,569),47,77,28);
            if(figure)CafeProp63(7,new Vector2(876,567),31,18);
        }
        void CafePerson63(string name,Vector2 feet,float height)
        {
            var tex=CafeTexture63(name+".png");
            var rect=name=="Grandpa"?new Rect(70,2,187,412):new Rect(54,4,224,410);
            PaintProp63(name,OrderSprite63(name,tex,rect),feet,height*.6f,height);
        }
        void AddCafeDisplay63(Vector2 feet,bool sign,bool tray)
        {
            var c=Order63;
            if(sign)CafeProp63(8,feet+new Vector2(-66,0),55,43,c.signName);
            if(!tray)return;
            CafeProp63(3,feet,108,40);
            int count=c.stage>=CafeStage63.CafeSeparate?Mathf.Min(c.portions,2):c.portions;
            for(int i=0;i<count;i++)
            {
                int size=i==2?23:(c.largePieces&(1<<i))!=0?19:14;
                CafeProp63((c.crookedPieces&(1<<i))!=0?2:1,feet+new Vector2(-24+23*i,-6),size,size*.76f);
            }
        }
        void AddCafeDadPlate63()
        {
            var c=Order63;
            if(currentRoom!=Room.Study || !c.biscuitDelivered || c.plateReturned)return;
            // Dad pushes the draft aside and puts the plate on the desk surface.
            deskNotes.enabled=false;
            var feet=new Vector2(522,304);
            CafeProp63(4,feet,46,20);
            CafeProp63(2,feet-new Vector2(0,6),18,12);
        }
        void DrawCafeContinuity63()
        {
            AddCafeDadPlate63();
            if(currentRoom!=Room.Dining)return;
            CafeProp63(9,DiningTable63+new Vector2(-35,6),90,33);
            AddCafeDisplay63(DiningTable63,true,true);
            CafeProp63(10,DiningTable63+new Vector2(Order63.tillPosition==2?57:-36,-9),31,16);
            if(!Order63.pickedDadPlate)
            {
                CafeProp63(4,DiningTable63+new Vector2(-113,10),54,25);
                CafeProp63(2,DiningTable63+new Vector2(-113,3),24,18);
            }
        }
    }
}
