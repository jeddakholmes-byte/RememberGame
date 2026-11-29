using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Expression = RememberMe.Act1Game.Expression;

namespace RememberMe
{
    public sealed partial class KitchenPrototype
    {
        static readonly Room[] chaseRooms={Room.Parlor,Room.Hall,Room.DeepRoom};
        static readonly Vector2[] entrances={new Vector2(575,640),new Vector2(246,583),new Vector2(576,640)};
        static readonly Vector2[] prints={new Vector2(397,558),new Vector2(832,409),new Vector2(509,532)};
        static readonly Vector2[] exits={new Vector2(836,405),new Vector2(573,390),new Vector2(581,475)};
        static readonly string[] PhotoArt={"Boy41","Bench41","Baking41"};
        static readonly string[] PhotoTitles={"Dad as a little boy","Grandma on the bench","Our star biscuit"};
        static readonly string[] photoLines={"Dad was little enough to fit on her knee. She had this one at the door.",
            "Her music box is open on her lap. That’s the bench under the pear tree.",
            "Flour on both our sleeves! That’s the one we saved for Dad."};
        readonly Dictionary<string,Sprite> plates=new Dictionary<string,Sprite>();
        SpriteRenderer shadowDad, loosePrint, trailLight;
        Sprite glow;
        AudioSource directional;
        Vector2 shadowFeet;
        Vector3 shadowScale;
        float deskQuiet, gracePeriod,stun,toastLeft, noteClock,lookTime;
        bool requiredChoice, walkStarted;
        RectTransform toast;
        RawImage toastArt;
        Text toastText;
        int ChaseRoom => Array.IndexOf(chaseRooms,currentRoom);
        Sprite Plate41(string name)
        {
            if(!plates.TryGetValue(name,out var plate)){plate=StoryPlate(name);plates.Add(name,plate);}
            return plate;
        }
        void Required(string title,string[] options,Action<int> after)
        { Offer(title,options,after);requiredChoice=true; }

        void KitchenChoice()
        {
            Say("Grandma",Expression.Concern,new[]{"Is the tray next, or do I press the stars first?"},()=>
            Required("Grandma holds the stamp over the dough.",new[]{"Point to the card","Offer to finish the tray"},i=>{
                if(string.IsNullOrEmpty(storyDemo.firstChoice))storyDemo.firstChoice=i==0?"coop":"takeover";
                if(i==0) Say("Grace",Expression.Warm,new[]{"Here’s the star on your card. Shall I hold the tray?"},()=>
                    Say("Grandma",Expression.Warm,new[]{"You hold it steady. I know how hard to press."},BakeTogether));
                else Say("Grace",Expression.Concern,new[]{"You can sit down. I’ll finish the whole tray."},()=>
                    Say("Grandma",Expression.Quiet,new[]{"Oh. I rather wanted to make that last one."},()=>
                    Say("Grace",Expression.Reflective,new[]{"Will you show me how? Mine keep sticking."},()=>
                    Say("Grandma",Expression.Warm,new[]{"Come here, then. A little flour on the stamp first."},BakeTogether))));
            }));
        }
        void StampTransition()
        {
            var board=KitchenRect(kitchenCanvas,"One star, two rooms",new Rect(0,0,Width,Height));
            var cool=KitchenFill(board,"Rain",new Rect(0,0,Width,Height),new Color(.10f,.13f,.14f,1));
            var first=KitchenRect(board,"On blue cloth",new Rect(212,68,728,728)).gameObject.AddComponent<RawImage>();
            first.texture=Story41Art.Load("Stamp41");
            var second=KitchenRect(board,"On the kitchen board",new Rect(212,68,728,728)).gameObject.AddComponent<RawImage>();
            second.texture=Story41Art.Load("Press41");second.color=new Color(1,1,1,0);
            var flour=new Image[14];
            for(int i=0;i<flour.Length;i++){
                var x=474+(i*37)%195;var y=376+(i*83)%130;
                flour[i]=KitchenFill(board,"Grain",new Rect(x,y,3+i%4,3+i%4),Color.clear);
                if(!glow)glow=GlowSprite();flour[i].sprite=glow;flour[i].raycastTarget=false;
            }
            PlayPhrase(false);
            PauseBeat(2.5f,()=>{Destroy(board.gameObject);hud.Picture(null); EnterKitchenMemory();},t=>{
                float mix=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.23f,.85f,t));
                second.color=new Color(1,1,1,mix);
                cool.color=Color.Lerp(new Color(.10f,.13f,.14f),new Color(.24f,.19f,.13f),mix);
                for(int i=0;i<flour.Length;i++){
                    flour[i].rectTransform.anchoredPosition=new Vector2(474+(i*37)%195+10*Mathf.Sin(i+t*4),-376-(i*83)%130+t*(50+i*3));
                    flour[i].color=new Color(1,.89f,.65f,.8f*Mathf.Sin(t*Mathf.PI));
                }
            });
        }
        void BakeTogether()
        {
            Required("Her hand steadies yours.",new[]{"Press the star"},_=>{
                hud.Picture(Plate41("Press41"));Play("RM_StoryTap",.23f);handCue=1.2f;
                PauseBeat(.8f,()=>Say("Grandma",Expression.Warm,new[]{"The first taste belongs to the helper."},()=>
                Required("The small biscuit is just cool enough.",new[]{"Take a bite"},n=>{
                    Say("Grace",Expression.Warm,new[]{"Butter! The little points are crunchy."},()=>
                    Say("Grandma",Expression.Warm,new[]{"Save the biggest one for your dad. I’ll stay here and finish the next tray."},()=>{
                        storyDemo.step=Beat.Cookies;ConfigureStoryRoom();
                    }));
                })));
            });
        }
        void CallFromParlor()
        {
            if(storyDemo.called)return;
            storyDemo.called=true;
            RingFromRight();
            Say("Grandma",Expression.Tense,new[]{"Grace? Is anybody there? The door won't open. I can’t find my way back."},()=>
            Say("Grace",Expression.Surprise,new[]{"Grandma? Dad’s cookie can wait here by the lamp. I’m coming."},ConfigureStoryRoom));
        }
        void RingFromRight()
        {
            directional.panStereo=.7f;directional.volume=.50f;
            directional.PlayOneShot(Resources.Load<AudioClip>("KitchenChapter/Audio/Call41"));
            Notice(null,"From the right  ›   Grandma is calling.",3.5f);
        }
        void StartChase(Room room)
        {
            storyDemo.step=Beat.Chase;
            int n=Array.IndexOf(chaseRooms,room);
            Travel(room,(int)entrances[n].x,(int)entrances[n].y);
            if(n==0){
                PlayMusic("Night41");
                Say("Grace",Expression.Concern,new[]{"Her chair is empty. Those are her photographs on the floor.","Something moved in the doorway behind me."});
            }
        }
        void ChaseTargets(List<Target> list)
        {
            int n=ChaseRoom;if(n<0)return;
            if(storyDemo.step==Beat.Exit){
                list.Add(Spot(580,467,"Follow Grandma into the garden",()=>{
                    Play("RM_DoorCreak",.21f);PauseBeat(1.25f,()=>{
                        memoryFade=0;storyDemo.step=Beat.Garden;Travel(Room.Garden,428,585);PlayMusic("RM_StoryKeepsake");
                    },t=>memoryFade=.4f*Mathf.Sin(t*Mathf.PI));
                }));return;
            }
            if(storyDemo.photos==n)list.Add(Spot((int)prints[n].x,(int)prints[n].y,"Pick up the photograph",()=>PickPhoto(n)));
            list.Add(Spot((int)exits[n].x,(int)exits[n].y,n==2?"Go to Grandma":"Follow Grandma’s voice",()=>{
                if(storyDemo.photos<=n){Notice(null,"A photograph is catching the light nearby.",2.5f);return;}
                if(n<2) StartChase(chaseRooms[n+1]);else Reunite();
            }));
        }
        void PlaceShade(Vector2 feet)
        {
            shadowFeet=feet;
            shadowDad.transform.position=World(feet);
            shadowDad.sortingOrder=ActorView.Depth(shadowDad.transform.position.y);
        }
        void ConfigureChaseProps()
        {
            if(!shadowDad){
                shadowDad=RoomProp("Footsteps behind Grace","FatherV3",Vector2.zero,77,135);
                shadowScale=shadowDad.transform.localScale;
                loosePrint=Prop("A dropped photograph",Plate41("Boy41"),Vector2.zero,50,41);
                loosePrint.transform.rotation=Quaternion.Euler(0,0,9);
                glow=GlowSprite();
                trailLight=Prop("Gold light in the doorway",glow,Vector2.zero,81,40);
                trailLight.sortingOrder=3;
                directional=gameObject.AddComponent<AudioSource>();
                directional.playOnAwake=false;
            }
            bool chasing=storyDemo.step==Beat.Chase;
            shadowDad.enabled=chasing;
            loosePrint.enabled=chasing && storyDemo.photos==ChaseRoom;
            if(chasing){
                int n=ChaseRoom;
                PlaceShade(entrances[n]+new Vector2(n==1?-90:105,-15));
                gracePeriod=2.1f;stun=0;shadowDad.transform.localScale=shadowScale;
                shadowDad.color=Color.Lerp(new Color(.075f,.065f,.11f,.93f),new Color(.58f,.52f,.51f,.97f),storyDemo.photos/3f);
                loosePrint.sprite=Plate41(PhotoArt[n]);loosePrint.transform.position=World(prints[n]-new Vector2(0,6));
                loosePrint.sortingOrder=ActorView.Depth(World(prints[n]).y)-1;
            }
            trailLight.enabled=chasing || storyDemo.step==Beat.Maze || storyDemo.step==Beat.Lamp || storyDemo.step==Beat.Exit || (storyDemo.step==Beat.Search && storyDemo.called);
            if(storyDemo.step==Beat.Search)deskQuiet=0;
            if(storyDemo.step==Beat.Exit){
                dadInRoom.transform.position=World(new Vector2(690,495));
                dadInRoom.sortingOrder=ActorView.Depth(dadInRoom.transform.position.y);
            }
        }
        Sprite GlowSprite()
        {
            var texture=new Texture2D(64,64,TextureFormat.RGBA32,false);
            var dots=new Color[4096];
            for(int y=0;y<64;y++)for(int x=0;x<64;x++){
                float d=Vector2.Distance(new Vector2(x+.5f,y+.5f),new Vector2(32,32))/32;
                dots[y*64+x]=new Color(1,1,1,Mathf.Pow(Mathf.Max(0,1-d*d),3));
            }
            texture.SetPixels(dots);texture.Apply();texture.wrapMode=TextureWrapMode.Clamp;
            return InventorySprite(texture,new Rect(0,0,64,64));
        }
        void Notice(string art,string message,float seconds)
        {
            if(!toast){
                if(!kitchenCanvas) CreateKitchenCanvas();
                toast=KitchenFrame(kitchenCanvas,"Memory caption",new Rect(265,93,621,91),true);
                toastArt=KitchenRect(toast,"Print",new Rect(12,8,78,75)).gameObject.AddComponent<RawImage>();toastArt.raycastTarget=false;
                toastText=KitchenText(toast,"Caption",new Rect(103,6,501,79),"",20,FolioInk,TextAnchor.MiddleLeft);
                foreach(var graphic in toast.GetComponentsInChildren<Graphic>())graphic.raycastTarget=false;
            }
            toastArt.gameObject.SetActive(art!=null);if(art!=null)toastArt.texture=Plate41(art).texture;
            toastText.text=message;toastLeft=seconds;toast.gameObject.SetActive(true);
        }
        void AmbientTrail(float dt)
        {
            if(toastLeft>0){toastLeft-=dt;if(toastLeft<=0)toast.gameObject.SetActive(false);}
            if(!trailLight || !trailLight.enabled)return;
            Vector2 point;
            bool maze=storyDemo.step==Beat.Maze;
            if(maze) point=Sills[ClearDoor[storyDemo.crossing]];
            else if(storyDemo.step==Beat.Chase)point=storyDemo.photos==ChaseRoom?prints[ChaseRoom]:exits[ChaseRoom];
            else point=storyDemo.step==Beat.Search?new Vector2(909,477):new Vector2(580,443);
            float time=Time.time;
            trailLight.transform.position=World(point+new Vector2(0,3*Mathf.Sin(time*1.7f)));
            float gain=maze && storyDemo.wrongHere>=2?1.4f:1;
            trailLight.color=new Color(1,.77f,.38f,(.51f+.11f*Mathf.Sin(time*2.2f))*gain);
            if(maze && lines==null && choices==null && !WaitingForBeat){
                float near=Mathf.Clamp01(1-Vector2.Distance(point,grace.Feet)/460);
                directional.volume=.06f+.42f*near*near;
                directional.panStereo=Mathf.Clamp((point.x-grace.Feet.x)/410,-.82f,.82f);
                noteClock-=dt;
                if(noteClock<=0){noteClock=4.2f;directional.PlayOneShot(Resources.Load<AudioClip>("KitchenChapter/Audio/PhraseV3"));}
            }
        }
        bool TickStory41(float dt)
        {
            if(!InNewStory)return false;
            if(storyDemo.step==Beat.Search && !storyDemo.called && (deskQuiet+=dt)>12f){CallFromParlor();return true;}
            if(storyDemo.step==Beat.Goodbye && !storyDemo.lookedBack){
                if(grace.Feet.x<537)walkStarted=true;
                if(walkStarted && (motor.Motion.sqrMagnitude<.000006f || motor.Motion.x>.010f))lookTime+=dt; else lookTime=0;
                if(lookTime>.68f){storyDemo.lookedBack=true;Notice(null,"Grandma lifts her hand.  “Take your time, love.”",3);}
            }
            if(storyDemo.step!=Beat.Chase || ChaseRoom<0 || !shadowDad.enabled)return false;
            if((gracePeriod-=dt)>0 || (stun-=dt)>0)return false;
            if(storyDemo.photos==3){
                if(Vector2.Distance(grace.Feet,exits[2])<58){Reunite();return true;}
                return false;
            }
            Vector2 delta=grace.Feet-shadowFeet;
            if(delta.magnitude<24){
                storyDemo.touches++;
                PauseBeat(1.2f,()=>{
                    int n=ChaseRoom;Travel(currentRoom,(int)entrances[n].x,(int)entrances[n].y);
                    memoryFade=0;Notice(null,storyDemo.photos==0?"A breath. Her voice is still ahead.":"The photograph is still in your hand.",2.4f);
                },t=>memoryFade=.42f*Mathf.Sin(t*Mathf.PI));
                return true;
            }
            Vector2 goal=grace.Feet;
            if(!ClearSegment(shadowFeet,goal)){
                if(Time.time>=nextPath){shadowWaypoint=FirstWaypoint(shadowFeet,goal);nextPath=Time.time+.23f;}
                goal=shadowWaypoint;
            }
            float speed=motor.RunSpeed*Ppu*.72f*(storyDemo.touches>=2?.8f:1f);
            PlaceShade(Vector2.MoveTowards(shadowFeet,goal,speed*dt));
            return false;
        }
        float nextPath;
        Vector2 shadowWaypoint;
        void PickPhoto(int n)
        {
            if(storyDemo.photos!=n)return;
            storyDemo.photos++;Play("RM_Chime",.32f);loosePrint.enabled=false;
            Notice(PhotoArt[n],photoLines[n],2.5f);
            stun=storyDemo.touches>=2?4.6f:3.0f;
            var away=(shadowFeet-grace.Feet).normalized;
            var end=shadowFeet+away*64;
            if(ClearSegment(shadowFeet,end))PlaceShade(end);
            shadowDad.color=Color.Lerp(new Color(.075f,.065f,.11f,.93f),new Color(.64f,.58f,.55f),storyDemo.photos/3f);
            var list=new List<Target>();ChaseTargets(list);targets=list.ToArray();nearby=null;
            directional.panStereo=(exits[n].x-grace.Feet.x)/580;directional.volume=.22f+.08f*n;
            directional.PlayOneShot(Resources.Load<AudioClip>("KitchenChapter/Audio/Call41"));
            pulseAt=prints[n];pulseTime=1;
        }
        SpriteRenderer pulse;
        Vector2 pulseAt;
        float pulseTime;
        void DrawPulse(float dt)
        {
            if(pulseTime<=0){if(pulse)pulse.enabled=false;return;}
            if(!pulse)pulse=Prop("Warmth from the photograph",glow,pulseAt,40,25);
            pulse.enabled=true;pulse.sortingOrder=4;pulse.transform.position=World(pulseAt);
            pulseTime=Mathf.Max(0,pulseTime-dt);float size=Mathf.Lerp(1.5f,.18f,pulseTime);
            pulse.transform.localScale=new Vector3(size,size*.55f,1);
            pulse.color=new Color(1,.79f,.41f,pulseTime*.73f);
        }
        void Reunite()
        {
            if(storyDemo.photos!=3)return;
            Say("Grace",Expression.Concern,new[]{"There you are. Here, Grandma. I’ve got all three."},()=>
            Say("Grandma",Expression.Quiet,new[]{"Oh, my pictures. I thought I’d lost them. Come where I can see you, love."},()=>{
                var from=shadowFeet;var shade=shadowDad.color;
                PauseBeat(2.4f,()=>{
                    Say("Grace",Expression.Surprise,new[]{"Dad?"},()=>
                    Say("Grandma",Expression.Concern,new[]{"When you shouted, I was frightened. For a minute I didn’t know these walls."},()=>
                    Say("Dad",Expression.Grief,new[]{"I’m sorry, Mum. I kept telling you where you were. I never asked why you wanted to go.","Would it be all right if I sat here a little?"},()=>
                    Say("Grandma",Expression.Warm,new[]{"Yes. Here, beside me. Give me a moment."},()=>{
                        Play("Key",.30f);
                        Say("Grace",Expression.Reflective,new[]{"She slides her thumb under the brass catch. I had been looking for a key."},()=>
                        Say("Grandma",Expression.Warm,new[]{"It sticks in wet weather. Lift it a little. There! Come see my garden."},()=>{
                            storyDemo.step=Beat.Exit;ConfigureStoryRoom();
                        }));
                    }))));
                },t=>{
                    PlaceShade(Vector2.Lerp(from,new Vector2(690,495),Mathf.SmoothStep(0,1,t)));
                    shadowDad.color=Color.Lerp(shade,Color.white,t);
                    shadowDad.transform.localScale=Vector3.Scale(shadowScale,new Vector3(1,Mathf.Lerp(1,.78f,Mathf.SmoothStep(0,1,t)),1));
                    roomMaterial.SetFloat("_Decay",.39f*(1-t));
                });
            }));
        }
        void EndCard()
        {
            Story41Log.Finish(storyDemo.firstChoice,storyDemo.ribbon,storyDemo.cardsSeen,storyDemo.wrongTotal,storyDemo.assistedMaze,storyDemo.noteRead,storyDemo.touches,storyDemo.lookedBack);
            hud.Picture(null);
            Say("Remember Me",new[]{"This was Eleanor’s family. Another person may want different help, even on a different day.",
                "Ask what feels helpful. Offer one step and leave time to answer. People who give care need someone to listen, too."},()=>EndButtons());
        }
        [SerializeField] string posttestUrl;
        void EndButtons()
        {
            bool hasSurvey=Uri.TryCreate(posttestUrl,UriKind.Absolute,out var survey) && survey.Scheme=="https";
            string[] options=hasSurvey?new[]{"Communication guide","Save session record","Return to title","Study questionnaire"}:new[]{"Communication guide","Save session record","Return to title"};
            Offer("Care and resources",options,n=>{
                if(n==2){UnityEngine.SceneManagement.SceneManager.LoadScene("RememberMeAct1");return;}
                if(n==0)Application.OpenURL("https://www.alz.org/help-support/caregiving/daily-care/communications");
                else if(n==3)Application.OpenURL(survey.AbsoluteUri);
                else {var location=Story41Log.Export();Say("Session record",new[]{"Saved: "+location},EndButtons);return;}
                EndButtons();
            },false);
        }
    }
}
