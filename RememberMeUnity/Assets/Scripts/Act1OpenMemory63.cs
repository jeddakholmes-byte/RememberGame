using System;
using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.Networking;

namespace RememberMe
{
    public sealed partial class Act1Game
    {
        Texture2D memoryCoatSheet63;
        Sprite memoryCoat63;

        IEnumerator HangChildhoodCoat63(SpriteRenderer hook)
        {
            string path = Path.Combine(Application.streamingAssetsPath,"Cafe63","SearchProps63.png").Replace('\\','/');
            string url = path.Contains("://") ? path : new Uri(path).AbsoluteUri;
            using (var request = UnityWebRequestTexture.GetTexture(url))
            {
                yield return request.SendWebRequest();
                if (!hook || request.result != UnityWebRequest.Result.Success) yield break;
                memoryCoatSheet63 = DownloadHandlerTexture.GetContent(request);
            }
            PaintedArtwork.FinishStream(memoryCoatSheet63, "Assets/StreamingAssets/Cafe63/SearchProps63.png");
            // The upper middle tile is the small coat that reappears on Eleanor's lap.
            int w = memoryCoatSheet63.width/3;
            int h = memoryCoatSheet63.height/2;
            memoryCoat63 = Sprite.Create(memoryCoatSheet63,new Rect(w,h,w,h),new Vector2(.5f,.12f),96);
            hook.sprite = memoryCoat63;
            hook.transform.localScale = Vector3.one * (.80f/memoryCoat63.bounds.size.x);
        }

        void PrepareOpenMemory63()
        {
            room.Grandma.transform.position = new Vector2(5.94f,5.04f);
            room.Grandma.Look(Vector2.down);
            var footprint = room.Grandma.GetComponentInChildren<BoxCollider2D>();
            if (!footprint)
            {
                var feet = new GameObject("Grandma’s foot collision") { layer = 9 };
                feet.transform.SetParent(room.Grandma.transform, false);
                float scale = room.Grandma.transform.lossyScale.x;
                footprint = feet.AddComponent<BoxCollider2D>();
                footprint.size = new Vector2(.25f, .19f) / scale;
                footprint.offset = new Vector2(0f, .035f) / scale;
            }
            room.Dad.transform.position = new Vector2(7.2f,5.12f);
            room.Dad.Look(Vector2.left);
            flashMom.gameObject.SetActive(true);
            flashMom.transform.position = new Vector2(5.97f,1.65f);
            flashMom.Look(Vector2.up);
            room.Door.sprite = room.ClosedDoor;
            room.Door.enabled = true;
            if (Array.Exists(room.Targets,t => t.Id == TargetId.MemoryDoor63)) return;

            // Generated scenes and earlier player scenes share these same world anchors.
            SpriteRenderer ObjectAt(string label, Sprite sprite, Vector2 feet, float width)
            {
                var item = new GameObject(label);
                item.transform.SetParent(room.transform, false);
                item.transform.position = feet;
                var art = item.AddComponent<SpriteRenderer>();
                art.sprite = sprite;
                item.transform.localScale = Vector3.one * (width / sprite.bounds.size.x);
                art.color = new Color(.82f,.86f,.91f);
                art.sortingOrder = ActorView.Depth(feet.y) + 1;
                return art;
            }
            Act1Target Make(TargetId id, string label, Vector2 feet, SpriteRenderer art, ActorView speaker = null)
            {
                var point = new GameObject(label);
                point.transform.SetParent(room.transform, false);
                point.transform.position = feet;
                var target = point.AddComponent<Act1Target>();
                target.Id = id;
                target.Label = label;
                target.Approach = feet;
                target.Radius = .80f;
                target.FocusArt = art;
                target.Speaker = speaker;
                return target;
            }
            var coat = ObjectAt("The small coat", RoomLayout59.Image("FoyerCoats"), new Vector2(1.40f,6.34f), .78f);
            StartCoroutine(HangChildhoodCoat63(coat));
            var print = ObjectAt("Muddy boots photograph", MemoryPrint(MemoryPhotos.Names[0]), new Vector2(7.88f,5.6f), .38f);
            room.Targets = new[] {
                Make(TargetId.MemoryGrandma63,"Speak to Grandma",new Vector2(5.85f,4.68f),room.Grandma.Renderer,room.Grandma),
                Make(TargetId.MemoryPhoto63,"Turn over the photograph",new Vector2(7.8f,4.94f),print),
                Make(TargetId.MemoryCoat63,"Look at the little coat",new Vector2(1.60f,5.75f),coat),
                Make(TargetId.MemoryMom63,"Go to Mom",new Vector2(5.97f,2.05f),flashMom.Renderer,flashMom),
                Make(TargetId.MemoryDoor63,"Help Grandma at the front door",new Vector2(6f,6.1f),room.Door)
            };
            room.Targets[0].Footprint = footprint;
        }
    }
}
