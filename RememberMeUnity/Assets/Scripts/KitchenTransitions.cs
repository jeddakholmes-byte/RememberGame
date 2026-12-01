using UnityEngine;
using UnityEngine.UI;
using Expression = RememberMe.Act1Game.Expression;

namespace RememberMe
{
    public sealed partial class KitchenPrototype
    {
        CanvasGroup insert;
        float reunionFocus;
        bool revealingDad;
        static readonly Vector2 DadRestingPlace = new Vector2(690,495);

        static float Ease(float from, float to, float t) =>
            Mathf.SmoothStep(0,1,Mathf.InverseLerp(from,to,t));

        void BeginInsert(string label)
        {
            var layer=new GameObject(label,typeof(RectTransform),typeof(CanvasGroup));
            var rect=(RectTransform)layer.transform;
            rect.SetParent(hud.OverlayRoot,false);
            rect.anchorMin=Vector2.zero; rect.anchorMax=Vector2.one;
            rect.offsetMin=rect.offsetMax=Vector2.zero;
            var backing=layer.AddComponent<Image>();
            backing.color=new Color(.065f,.12f,.11f,1);
            backing.raycastTarget=false;
            insert=layer.GetComponent<CanvasGroup>();
            insert.blocksRaycasts=false;
            insert.interactable=false;
            if(verifyingRoute) Debug.Log("STORY_INSERT_BEGIN: "+label);
        }

        RawImage PlacePainting(string name)
        {
            var painting=new GameObject(name,typeof(RectTransform),typeof(RawImage),typeof(AspectRatioFitter));
            var rect=(RectTransform)painting.transform;
            rect.SetParent(insert.transform,false);
            var image=painting.GetComponent<RawImage>();
            image.texture=LoadTexture(name);
            image.raycastTarget=false;
            var fit=painting.GetComponent<AspectRatioFitter>();
            fit.aspectRatio=image.texture.width/(float)image.texture.height;
            fit.aspectMode=AspectRatioFitter.AspectMode.FitInParent;
            return image;
        }

        static void FramePainting(RawImage painting, Vector2 subject, Vector2 screenPoint, float scale)
        {
            float side=1/scale;
            Vector2 corner=subject-screenPoint*side;
            painting.uvRect=new Rect(Mathf.Clamp(corner.x,0,1-side),Mathf.Clamp(corner.y,0,1-side),side,side);
        }

        void EndInsert()
        {
            if(verifyingRoute) Debug.Log("STORY_INSERT_END: "+insert.name);
            insert.gameObject.SetActive(false);
            Destroy(insert.gameObject);
            insert=null;
        }

        void StampTransition()
        {
            PlayBakingMusic();
            if (verifyingRoute && (!music.Current || music.Current.name != "BakingPart1"))
                throw new System.InvalidOperationException("The stamp lift did not begin Baking Part 1.");
            BeginInsert("Star stamp");
            var stamp=PlacePainting("Stamp41");
            var press=PlacePainting("Press41");
            press.color=Color.clear;
            hud.Picture(null);
            var anchor=new Vector2(.62f,.41f);
            var stampFace=new Vector2(.655f,.423f);
            var pressFace=new Vector2(.584f,.379f);
            var flour=new Image[10];
            if(!glow) glow=GlowSprite();
            for(int i=0;i<flour.Length;i++){
                var mote=KitchenFill(press.rectTransform,"Flour",new Rect(0,0,3+i%3,3+i%3),Color.clear);
                mote.sprite=glow; flour[i]=mote;
            }
            PauseBeat(3.15f,()=>{
                EnterKitchenMemory();
                transition=0;
                PauseBeat(.92f,()=>{
                    EndInsert();
                    RecognizeGrandma();
                },t=>insert.alpha=1-Ease(0,1,t));
            },t=>{
                FramePainting(stamp,stampFace,anchor,Mathf.Lerp(1,1.28f,Ease(0,.64f,t)));
                FramePainting(press,pressFace,anchor,Mathf.Lerp(1.28f,1.13f,Ease(.55f,1,t)));
                float mix=Ease(.31f,.76f,t);
                press.color=new Color(1,1,1,mix);
                for(int i=0;i<flour.Length;i++){
                    float phase=Mathf.Clamp01((t-.13f-i*.022f)*2.1f);
                    var mote=flour[i];
                    var pos=anchor+new Vector2((i%5-2)*.012f+.012f*Mathf.Sin(phase*3+i),.10f*phase+(i/5)*.009f);
                    mote.rectTransform.anchorMin=mote.rectTransform.anchorMax=pos;
                    mote.rectTransform.anchoredPosition=Vector2.zero;
                    mote.color=new Color(1,.94f,.82f,.54f*Mathf.Sin(phase*Mathf.PI));
                }
            });
        }

        void BakeBiscuitInsert(System.Action finished)
        {
            BeginInsert("Bake Grandma’s star biscuit");
            hud.Picture(null);
            var painting=PlacePainting("BiscuitBake41");
            var material=new Material(Resources.Load<Shader>("KitchenChapter/Art/BiscuitBake"));
            material.SetTexture("_PressTex",LoadTexture("Press41"));
            painting.material=material;
            insert.alpha=0;
            bool stamped=false, ovenStarted=false;
            PauseBeat(AudioTiming57.BakeInsertSeconds,()=>{
                EndInsert();
                Destroy(material);
                Say("Grandma", Expression.Warm, new[]{"Oops, my thumb slipped! Perfect—when your dad was four, he swore the crooked ones tasted better."}, finished);
            },t=>{
                material.SetFloat("_Progress",t);
                insert.alpha=Ease(0,.045f,t)*(1-Ease(.945f,1,t));
                if(!stamped && t>=.14f){stamped=true;Play("RM_StoryTap",.19f);}
                // The bell is 3.4 seconds into the clip. It lands just as the rack starts sliding out:
                // .26 * 8.4 + 3.4 = 5.58 seconds, matching the tray at .664 * 8.4.
                if(!ovenStarted && t>=AudioTiming57.OvenCueAt){
                    ovenStarted=true;
                    var oven=Act1Game.LoadSoundtrack("oven");
                    if(oven) sound.PlayOneShot(oven,.42f);
                }
            });
        }

        void TraceName(System.Action finished)
        {
            Play("RM_StoryTap",.16f);
            StoryPainting57("WriteGrace57",3f,()=>{
                // Match the G directly against the same box painting used in Act I.
                hud.Picture(Plate41("HandoffV1"));
                PauseBeat(1f,()=>{hud.Picture(null);finished();});
            });
        }

        void LeaveGarden()
        {
            PauseBeat(.85f,()=>{
                Play("Key",.16f);
                storyDemo.step=Beat.Photograph;
                Travel(Room.Bedroom,574,588);
                transition=0;
                PlayMusic("Farewell41");
                PauseBeat(.9f,()=>{
                    hud.Fade(0);
                    Say("Grace",Expression.Quiet,new[]{"The song’s stopped. I can hear the rain at my window again."});
                },t=>hud.Fade(1-t));
            },hud.Fade);
        }
    }
}
