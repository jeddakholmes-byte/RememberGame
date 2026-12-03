using System;
using System.Collections.Generic;
using UnityEngine;

namespace RememberMe
{
    // All coordinates describe the 1152 x 864 painting, measured from its top left.
    // A solid's image and ground contact belong to the same transform. Rugs have no collider.
    public static class RoomLayout59
    {
        internal const float GraceHeight = 84.48f, GrandmaHeight = 98.88f;
        internal const float ViewHalfHeight = 255f, FootRadius = 18f;
        internal readonly struct Item
        {
            internal readonly string Name, Image;
            internal readonly Rect Art, Feet;
            internal Item(string name, string image, Rect art, Rect feet = default)
            { Name = name; Image = image; Art = art; Feet = feet; }
        }
        static Item I(string name,string image,float x,float y,float w,float h,
            float fx=0,float fy=0,float fw=0,float fh=0) =>
            new(name,image,new Rect(x,y,w,h),new Rect(fx,fy,fw,fh));
        static readonly Dictionary<string, Item[]> Layouts = new()
        {
            ["MemoryHall"] = new[] {
                I("Memory hearth","MemoryHearth",347,100,180,182,347,210,180,72),
                I("Memory bookcase","MemoryBookcase",628,94,190,173,628,204,190,63),
                I("Memory window seat","MemoryWindowSeat",842,213,166,56,842,235,166,32),
                I("Memory square rug","Rug",202,410,298,205),
                I("Memory round rug","Rug",755,430,243,181)
            },
            ["Bedroom"] = new[] {
                I("Bedroom bookcase","Bookcase",113,173,97,178,119,320,85,30),
                I("Homework desk","WritingDesk",730,245,165,146,737,342,158,48),
                I("Homework chair","Chair",780,345,64,83,790,402,45,25),
                I("Bedroom wardrobe","Wardrobe",925,145,110,213,925,318,110,39),
                I("Bedroom rug","Rug",452,452,310,165),
                I("Grace's slippers","Slippers",395,616,25,19)
            },
            ["Parlor"] = new[] {
                I("Family photograph sideboard","Sideboard",196,265,132,108,200,337,124,35),
                I("Grandma's upper chair","Chair",665,263,85,105,675,337,65,30),
                I("Biscuit tea table","TeaTable",756,299,65,69,764,340,49,28),
                I("Parlor book cabinet","Cabinet",930,385,96,124,936,481,84,27),
                I("Grandma's sofa","Sofa",183,443,186,141,192,545,168,38),
                I("Window armchair","Chair",831,483,83,107,841,559,63,30),
                I("Lower tea table","TeaTable",923,523,61,67,931,563,45,26),
                I("Parlor plant","Aspidistra",970,167,61,81,984,227,34,20),
                I("Parlor rug","Rug",440,410,330,205)
            },
            ["Foyer"] = new[] {
                I("Foyer console","FoyerConsole",692,200,143,151,715,329,120,24),
                I("Foyer raincoats","FoyerCoats",89,72,132,130),
                I("Foyer linen basket","LinenBasket",975,299,68,52,985,328,46,23),
                I("Foyer shoes","Slippers",155,335,38,20),
                I("Foyer umbrella stand","MemorialVase",239,284,37,68,247,335,23,17),
                I("Foyer plant","Aspidistra",863,239,71,112,888,338,35,16)
            },
            ["Dining"] = new[] {
                I("Dining sideboard","Sideboard",178,216,151,97,183,282,141,30),
                I("Dining table","DiningTable",441,285,310,162,451,366,290,80),
                I("Left dining chair","Chair",477,415,65,95,487,484,45,27),
                I("Right dining chair","Chair",635,415,65,95,645,484,45,27),
                I("Dining fern","Aspidistra",877,211,45,68,888,261,24,17),
                I("Dining flowers","Aspidistra",949,217,43,70,960,269,23,17)
            },
            ["DeepRoom"] = new[] {
                I("Linen bench outside Grandma's room","Bench",935,389,126,61,943,431,111,19),
                I("Basket of folded blankets","LinenBasket",1022,453,57,45,1030,482,40,15),
                I("Mat by Grandma's door","Rug",826,391,112,53)
            },
            ["GrandmaBedroom"] = new[] {
                I("Grandma's bed","Bed",220,244,187,242,227,324,173,161),
                I("Grandma's bedside cabinet","ConsoleFront",422,317,67,61,427,354,57,23),
                I("Grandma's wardrobe","Wardrobe",861,177,102,180,867,326,90,30),
                I("Grandma's rug","Rug",505,455,248,130)
            },
            ["Court"] = new[] {
                I("Courtyard fern","Aspidistra",139,306,106,108,161,384,60,29),
                I("Courtyard rain barrel","RainBarrel",916,263,115,162,924,389,99,35)
            },
            ["Porch"] = new[] {
                I("Porch hydrangea","Aspidistra",229,245,66,105,243,324,38,25),
                I("Porch flowers","Aspidistra",327,279,40,71,336,331,23,18),
                I("Porch bench","Bench",550,253,237,100,561,325,215,27),
                I("Porch umbrella pot","MemorialVase",809,270,49,73,819,322,29,20)
            },
            ["Kitchen"] = new[] {
                I("Flour cupboard","FlourCupboard",174,192,218,138,180,306,208,25),
                I("Stove and preparation counter","StoveCounter",413,198,305,132,419,305,293,26),
                I("Refrigerator","Refrigerator",728,134,104,196,734,302,92,28),
                I("Serving cupboard","ServingCupboard",845,197,149,133,851,304,137,26)
            }
        };
        static readonly Dictionary<string, Sprite> Sprites = new();

        internal static string Key(string art) => art switch {
            "VestibuleDay" => "Foyer", "DiningTable41" => "Dining", "StudyV3" => "Study",
            "HallDay" => "Hall", "DeepRoom41" => "DeepRoom", "InnerRoom" => "DeepRoom",
            "LightCourtDay" => "Court", "RainPorch" => "Porch", _ => art };
        internal static Texture2D Ground(string room) => Resources.Load<Texture2D>("RoomLayers59/" + Key(room) + "Base");
        internal static Texture2D NightGround(string room) =>
            Resources.Load<Texture2D>("RoomLayers59/" + Key(room) + "Night61") ?? Ground(room);
        internal static Sprite Image(string name)
        {
            if (Sprites.TryGetValue(name, out var cached)) return cached;
            var imported = Resources.Load<Sprite>("RoomLayers59/Props/" + name);
            if(imported) { Sprites[name]=imported;return imported; }
            var texture = Resources.Load<Texture2D>("RoomLayers59/Props/" + name);
            if (!texture) throw new InvalidOperationException("Missing independent room image: " + name);
            // Imported alpha bounds remove generator padding without distorting a furniture silhouette.
            var bounds = new Rect(0,0,texture.width,texture.height);
            if (texture.isReadable)
            {
                var pixels = texture.GetPixels32();
                int left=texture.width,right=0,bottom=texture.height,top=0;
                for(int y=0;y<texture.height;y++) for(int x=0;x<texture.width;x++)
                    if(pixels[y*texture.width+x].a>128){left=Mathf.Min(left,x);right=Mathf.Max(right,x);bottom=Mathf.Min(bottom,y);top=Mathf.Max(top,y);}
                if(right>left && top>bottom) bounds=new Rect(left,bottom,right-left+1,top-bottom+1);
            }
            var sprite = Sprite.Create(texture,bounds,Vector2.one/2,100,0,SpriteMeshType.FullRect);
            sprite.name = name;
            Sprites[name] = sprite;
            return sprite;
        }
        internal static Vector2 Point(Vector2 logical,float ppu,float originY) =>
            new(logical.x/ppu,(originY-logical.y)/ppu);

        public static GameObject Furnish(Transform parent,string room,float ppu,float originY,Material material,Color tint,
            float memoryShift = 0)
        {
            var root=new GameObject("Independent room objects · "+room);
            root.transform.SetParent(parent,false);
            if(!Layouts.TryGetValue(Key(room),out var items)) return root;
            foreach(var item in items)
            {
                float shift = item.Image is "Rug" or "Chair" or "Aspidistra" or "LinenBasket" ? memoryShift : 0;
                Rect art = item.Art;
                Rect feet = item.Feet;
                art.x += shift;
                feet.x += shift;
                var renderer=new GameObject(item.Name).AddComponent<SpriteRenderer>();
                renderer.transform.SetParent(root.transform,false);
                renderer.sprite=Image(item.Image);
                renderer.sharedMaterial=material;
                renderer.color=tint;
                renderer.transform.position=Point(art.center,ppu,originY);
                renderer.transform.localScale=new Vector3(item.Art.width/ppu/renderer.sprite.bounds.size.x,
                    item.Art.height/ppu/renderer.sprite.bounds.size.y,1);
                renderer.sortingOrder=item.Feet.width>0?ActorView.Depth(Point(new Vector2(0,item.Feet.yMax),ppu,originY).y):1;
                if(feet.width>0) Solid(renderer,feet,ppu,originY);
            }
            return root;
        }
        public static BoxCollider2D Solid(SpriteRenderer renderer,Rect footprint,float ppu,float originY)
        {
            var collider=renderer.GetComponent<BoxCollider2D>();
            if(!collider) collider=renderer.gameObject.AddComponent<BoxCollider2D>();
            renderer.gameObject.layer=8;
            collider.offset=renderer.transform.InverseTransformPoint(Point(footprint.center,ppu,originY));
            collider.size=new Vector2(footprint.width/ppu/Mathf.Abs(renderer.transform.lossyScale.x),
                footprint.height/ppu/Mathf.Abs(renderer.transform.lossyScale.y));
            return collider;
        }
        internal static Vector2 CameraCenter(Vector2 feet,float halfWidth) => new(
            halfWidth>=576?576:Mathf.Clamp(feet.x,halfWidth,1152-halfWidth),
            Mathf.Clamp(feet.y-26.88f,ViewHalfHeight,864-ViewHalfHeight));
        internal static float FigureScale(string room) => Key(room) switch {
            "Hall"=>1.6f, "Foyer"=>1.49f, "DeepRoom"=>1.35f, "Porch"=>1.4f,
            "Kitchen"=>1.15f, _=>1f };
        internal static Vector2 CameraCenter(Vector2 feet,float halfWidth,float halfHeight) => new(
            halfWidth>=576?576:Mathf.Clamp(feet.x,halfWidth,1152-halfWidth),
            halfHeight>=432?432:Mathf.Clamp(feet.y-26.88f,halfHeight,864-halfHeight));

        // Standing marks allow room for the character's feet; cues belong to the painted opening.
        internal static Rect DoorArt(string room, Vector2 standing)
        {
            room=Key(room);
            if(room=="Dining" && standing.x<140)return new Rect(77,252,51,164);
            if(room=="Porch" && standing.x<140)return new Rect(76,351,49,95);
            if(room=="Garden")return new Rect(1010,600,60,100);
            if(standing.y>650) {
                if(room=="Foyer")return new Rect(438,800,277,57);
                if(room=="DeepRoom")return new Rect(506,761,138,67);
                if(room=="Court")return new Rect(500,760,152,78);
                if(room=="Hall")return new Rect(512,720,129,97);
                return new Rect(516,675,119,131);
            }
            if(room=="Parlor")return new Rect(standing.x-46,90,92,135);
            if(room=="Hall")return new Rect(standing.x-61,86,122,243);
            if(room=="DeepRoom" && standing.x>750)return new Rect(827,183,110,194);
            if(room=="DeepRoom")return new Rect(462,48,230,329);
            if(room=="Foyer")return new Rect(333,18,207,311);
            if(room=="Porch")return new Rect(885,86,102,230);
            return new Rect(standing.x-48,standing.y-150,96,130);
        }
        internal static Vector2 DoorSill(string room,Vector2 standing)
        {
            var art=DoorArt(room,standing);
            if((Key(room)=="Dining" || Key(room)=="Porch") && standing.x<140)
                return new Vector2(art.xMin,standing.y);
            return new Vector2(art.center.x,art.yMax);
        }

        public static void Walls(Transform root,string room,float ppu,float originY)
        {
            void Box(float x,float y,float w,float h) {
                var obj=new GameObject("Wall · "+room);obj.layer=8;obj.transform.SetParent(root,false);
                obj.transform.position=Point(new Vector2(x+w/2,y+h/2),ppu,originY);
                obj.AddComponent<BoxCollider2D>().size=new Vector2(w,h)/ppu;
            }
            void Front(float y,float left,float right,float end) {
                Box(0,y,left,900-y);Box(right,y,1152-right,900-y);Box(left,end,right-left,900-end);
            }
            void Polygon(params Vector2[] points) {
                var obj=new GameObject("Sloping wall · "+room);obj.layer=8;obj.transform.SetParent(root,false);
                var collider=obj.AddComponent<PolygonCollider2D>();
                var world=new Vector2[points.Length];
                for(int i=0;i<points.Length;i++)world[i]=Point(points[i],ppu,originY);
                collider.points=world;
            }
            room=Key(room);
            if(room=="Court") {
                Box(-40,-40,1232,436);
                Polygon(new(-40,396),new(116,396),new(28,838),new(-40,900));
                Polygon(new(1036,396),new(1192,396),new(1192,900),new(1124,838));
                Box(0,838,1152,62);return;
            }
            if(room=="Study") {
                Box(-40,-40,1232,352);
                Polygon(new(-40,312),new(145,312),new(99,654),new(-40,900));
                Polygon(new(1010,312),new(1192,312),new(1192,900),new(1054,654));
                Front(654,516,635,806);return;
            }
            float top=room switch {"Bedroom"=>206,"Parlor"=>225,"Dining"=>246,"Kitchen"=>330,
                "Study"=>330,"Hall"=>329,"DeepRoom"=>383,"Foyer"=>329,"GrandmaBedroom"=>293,
                "Court"=>387,"Porch"=>310,"MemoryHall"=>224,"MemoryStudy"=>306,_=>280};
            Box(-40,-40,1232,top+40);
            if(room=="Dining") {Box(-40,0,168,276);Box(-40,276,131,128);Box(-40,404,168,496);Box(1025,0,167,900);Front(666,518,629,805);}
            else if(room=="Porch") {Box(-40,310,165,41);Box(-40,351,116,95);Box(-40,446,165,454);Box(1078,310,114,590);Box(0,673,1152,227);}
            else {
                float left=room switch {"Hall"=>24,"Foyer"=>24,"DeepRoom"=>45,"Court"=>58,"Bedroom"=>106,"GrandmaBedroom"=>106,_=>127};
                float right=room=="Bedroom"||room=="GrandmaBedroom"?1043:room=="Parlor"?1029:1152-left;
                Box(-40,top,left+40,900-top);Box(right,top,1192-right,900-top);
                if(room=="Hall")Box(0,817,1152,83);
                else if(room=="Court")Box(0,838,1152,62);
                else if(room=="Foyer")Front(800,438,715,857);
                else if(room=="DeepRoom")Front(761,506,644,828);
                else Front(675,516,635,806);
            }
        }
    }
}
