using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Expression = RememberMe.Act1Game.Expression;

namespace RememberMe
{
    public sealed partial class KitchenPrototype
    {
        static readonly Room[] chaseRooms={Room.Parlor,Room.Hall,Room.DeepRoom,Room.Bedroom,Room.Foyer,Room.Porch};
        static readonly Vector2[] prints={new Vector2(291,435),new Vector2(832,365),new Vector2(509,532)};
        static readonly Vector2[] exits={new Vector2(852,242),new Vector2(836,346),new Vector2(581,475),new Vector2(576,225),new Vector2(430,346)};
        static readonly Vector2 PorchDadStop = new Vector2(205, 416);
        const float PorchAisle = 397;
        const float DadHeight = 136;
        static string[] PhotoArt => MemoryPhotos.Names;
        static readonly string[] PhotoTitles={"Dad as a little boy","Grandma on the bench","Photo of Grandma’s star stamp"};
        static readonly string[] photoLines={"Dad was little enough to fit on her knee. She had this one at the door.",
            "Her music box is open on her lap. That’s the bench under the pear tree.",
            "Flour on both our sleeves! That’s the one we saved for Dad."};
        readonly Dictionary<string,Sprite> plates=new Dictionary<string,Sprite>();
        SpriteRenderer shadowDad, loosePrint, trailLight;
        Sprite glow;
        AudioSource directional;
        Vector2 shadowFeet;
        Vector3 dadBaseScale;
        float gracePeriod,stun,toastLeft, noteClock;
        bool requiredChoice;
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
            if(!string.IsNullOrEmpty(storyDemo.firstChoice)){BakeTogether();return;}
            Say("Grandma",Expression.Concern,new[]{"Shall we press a star on the biggest biscuit? That piece is always for your dad."},()=>
            Required("Grandma holds the stamp over the soft biscuit dough.",new[]{"Point to the card","Offer to finish the tray"},i=>{
                if(string.IsNullOrEmpty(storyDemo.firstChoice))storyDemo.firstChoice=i==0?"coop":"takeover";
                if(i==0) Say("Grace",Expression.Warm,new[]{"Here’s the star on your card. Shall I hold the tray?"},()=>
                    Say("Grandma",Expression.Warm,new[]{"You hold it steady. I know how hard to press."},BakeTogether));
                else Say("Grace",Expression.Concern,new[]{"You can sit down. I’ll finish the whole tray."},()=>
                    Say("Grandma",Expression.Quiet,new[]{"Oh. I rather wanted to make that last one."},()=>
                    Say("Grace",Expression.Reflective,new[]{"Will you show me how? Mine keep sticking."},()=>
                    Say("Grandma",Expression.Warm,new[]{"Come here, then. Dust the stamp with flour first."},BakeTogether))));
            }));
        }
        void BakeTogether()
        {
            PlayBakingMusic();
            choiceFrame=Time.frameCount;
            if(baking==0){mixStarted=Time.time;mixing=true;mixPhase=0;return;}
            if(baking==1){shaping=true;return;}
            Required("Her hand steadies yours.",new[]{"Press the star"},_=>{
                BakeBiscuitInsert(()=>Say("Grandma",Expression.Warm,new[]{"The first taste belongs to the helper."},()=>
                Required("A little biscuit is cooling beside Dad’s slice.",new[]{"Take a bite"},n=>{
                    Say("Grace",Expression.Warm,new[]{"It’s still warm in the middle."},()=>
                    Say("Grandma",Expression.Warm,new[]{"One crooked star for your dad—I press one on his piece every year. He always looks for it. He’s in his study, by the clock. I’ll put the kettle on."},()=>{
                        storyDemo.step=Beat.Cookies;ConfigureStoryRoom();
                    }));
                })));
            });
        }
        void RingFromRight()
        {
            directional.panStereo = .7f;
            directional.PlayOneShot(Resources.Load<AudioClip>("KitchenChapter/Audio/RM_StoryTap"), .42f);
            Notice(null,"From the right  ›   A knock at the latch.",3.5f);
        }
        Sprite[] alarmPoses;
        void PrepareAlarmPoses()
        {
            if(alarmPoses!=null)return;
            var sheet=LoadTexture("FatherTurns41");
            int w=sheet.width/4;
            alarmPoses=new Sprite[4];
            for(int i=0;i<alarmPoses.Length;i++){
                var pose=Sprite.Create(sheet,new Rect(i*w,0,w,sheet.height),new Vector2(.5f,0),
                    sheet.height/dadInRoom.sprite.bounds.size.y,0,SpriteMeshType.FullRect);
                alarmPoses[i]=pose;roomPropSprites.Add(pose);
            }
        }
        void StartChase(Room room)
        {
            if(!storyDemo.alarmRaised){
                storyDemo.step=Beat.Lamp;
                if(currentRoom!=Room.Dining)Travel(Room.Dining,680,521);
                var origin=new Vector2(439,572);
                dadInRoom.enabled=true;dadInRoom.transform.position=World(origin);
                dadInRoom.sortingOrder=ActorView.Depth(dadInRoom.transform.position.y);
                shadowDad.transform.position=World(origin);shadowDad.sortingOrder=dadInRoom.sortingOrder+1;
                shadowDad.color=new Color(1,1,1,0);dadHallLight.SetFloat(Tension,0);
                PrepareAlarmPoses();
                var dadStride=dadInRoom.GetComponent<FatherGait>();
                dadStride.enabled=false;dadInRoom.flipX=false;dadInRoom.sprite=alarmPoses[0];
                RingFromRight();
                Say("Grandma",Expression.Concern,new[]{"Help! Is someone there? I can’t find the latch!"},()=>
                Say("Dad",Expression.Concern,new[]{"Mum? I heard her too. Gracie, stay behind me."},()=>
                Say("Grace",Expression.Surprise,new[]{"Dad? You’re squeezing my plate."},()=>{
                    shadowDad.enabled=true;Play("RM_DoorCreak",.38f);
                    Vector3 dadScale=dadInRoom.transform.localScale;
                    Vector2 advance=Vector2.ClampMagnitude(grace.Feet-origin,30);
                    PauseBeat(3.25f,()=>{
                        dadStride.enabled=true;dadInRoom.transform.localScale=dadScale;
                        dadInRoom.transform.rotation=shadowDad.transform.rotation=Quaternion.identity;
                        origin+=advance;
                        storyDemo.alarmRaised=storyDemo.dadTracked=true;
                        storyDemo.dadRoom=(int)Room.Dining;storyDemo.dadPosition=origin;
                        storyDemo.step=Beat.Chase;storyDemo.chaseForkSeen=true;PlayMusic("Night41Dread");
                        Cross(Room.Parlor);
                        Say("Grace",Expression.Concern,new[]{"Behind me, his chair scrapes back. When Dad is angry he stops looking like himself—but it is still Dad, and I am just scared of him. The front hall is beyond the runner. The oak door leads to the clock hall and Grandma. Her lost photographs are somewhere between.","C crouches—crouched steps stay quiet, and the rugs swallow them. Keep a sofa or a wall between us, and he loses me. I can hear his shoes on the boards long before he is close."});
                    },t=>{
                        float recoil=Mathf.Sin(Mathf.PI*Ease(0,.36f,t));
                        float brace=Ease(.22f,.59f,t)*(1-Ease(.64f,.96f,t));
                        float step=Ease(.68f,.95f,t);
                        Vector2 feet=origin+advance*step;
                        dadInRoom.transform.position=shadowDad.transform.position=World(feet);
                        dadInRoom.transform.localScale=Vector3.Scale(dadScale,new Vector3(1+.03f*brace,1-.075f*brace,1));
                        var lean=Quaternion.Euler(0,0,4.8f*recoil-4f*brace);
                        dadInRoom.transform.rotation=shadowDad.transform.rotation=lean;
                        dadInRoom.sprite=alarmPoses[t<.18f?0:t<.42f?1:t<.69f?2:3];
                        float change=Ease(.75f,.96f,t);
                        shadowDad.color=new Color(1,1,1,change);
                        dadInRoom.color=new Color(1,1,1,1-change);
                        dadHallLight.SetFloat(Tension,t);memoryFade=.16f*Mathf.Sin(t*Mathf.PI);
                    });
                })));
                return;
            }
            Cross(room);
            if(room==Room.Bedroom && !storyDemo.enteredBedroomChase){
                storyDemo.enteredBedroomChase=true;
                Notice(null,"The rug swallows the sound of my shoes. I can catch my breath here.",2.6f);
            }
        }
        void ChaseTargets(List<Target> list)
        {
            if(storyDemo.step==Beat.Exit){
                Room next= currentRoom==Room.DeepRoom?Room.Garden:currentRoom==Room.Hall?Room.Parlor:
                    currentRoom==Room.Parlor?Room.Foyer:currentRoom==Room.Foyer?Room.Porch:Room.Garden;
                string label = currentRoom == Room.DeepRoom ? "Through Grandma’s glasshouse door" : "Walk with Grandma to the " + houseLabels[(int)next];
                list.Add(HouseDoor(next,label,()=>{
                    if(next==Room.Garden)EnterGarden();else Cross(next);
                }));return;
            }
            int n=ChaseRoom;if(n<0)return;
            void Way(Room to,string label)=>list.Add(HouseDoor(to,label,()=>StartChase(to)));
            if(currentRoom==Room.Porch){
                list.Add(HouseDoor(Room.Garden,"Step outside",ChoosePorch));
                Way(Room.Foyer,"Back inside");return;
            }
            if(currentRoom==Room.Foyer){Way(Room.Porch,"Through to the front porch");Way(Room.Parlor,"Back inside to Grandma");return;}
            if(currentRoom==Room.Bedroom){Way(Room.Hall,"Back to the clock hall");return;}
            if(currentRoom==Room.Parlor)Way(Room.Foyer,"Out to the front hall");
            if(currentRoom==Room.Hall){Way(Room.Parlor,"Back toward the front door");Way(Room.Bedroom,"Duck into Grace’s bedroom");}
            if(currentRoom==Room.DeepRoom)Way(Room.Hall,"Back to the inner hall");
            if(storyDemo.photos==n)AddPhotoEncounter(list,n);
            Action advance=()=>{
                if(storyDemo.photos<=n){
                    Notice(null,n==0 ? "One of Grandma’s photographs is tucked behind the sofa." :
                        n==1 ? "Grandma is beyond this door. Her photograph is caught beneath it." :
                        "Dad is holding the last photograph. Call to him from beside Grandma.",3);
                    return;
                }
                if(n<2)StartChase(n==0?Room.Hall:Room.DeepRoom);else Reunite();
            };
            if(n==2)list.Add(Spot(581,475,"Go to Grandma",advance));
            else list.Add(HouseDoor(n==0?Room.Hall:Room.DeepRoom,"Follow Grandma’s voice",advance));
        }
        void ChoosePorch()
        {
            Required("Rain runs off the porch roof. The house door is still open behind you.",
                new[]{"Step outside and call Dad","Turn back for Grandma"},choice=>{
                if(choice==1){StartChase(Room.Foyer);return;}
                Play("RM_DoorCreak",.25f);
                grace.View.Look(Vector2.right);
                Say("Grace",Expression.Concern,new[]{"Dad! Grandma was calling from the back of the house. Can you hear me?"},()=>
                Say("Dad",Expression.Quiet,new[]{"I hear you, Gracie. I’m at the door."},()=>
                Required("Grace keeps one hand on the porch rail.",new[]{"Wait outside for Dad","Go back inside for Grandma"},answer=>{
                    if(answer==1){StartChase(Room.Foyer);return;}
                    WaitOnPorch();
                })));
            });
        }

        void WaitOnPorch()
        {
            storyDemo.leftThroughPorch=true;
            BeginPursuitResolution();
            PlayMusic("Rain");
            Vector2 sill=DoorPoint(Room.Porch,Room.Foyer);
            var from=BringDadIntoView(Room.Foyer,sill+new Vector2(0,-15));
            Vector2 landing=new Vector2(from.x,PorchAisle);
            float strain=dadHallLight.GetFloat(Tension);
            float distance=Vector2.Distance(from,landing)+Vector2.Distance(landing,PorchDadStop);
            float duration=Mathf.Max(2.9f,distance/182f+1.1f);
            Vector2 lastStep=from;
            int stepSound=0;
            if(verifyingRoute) Debug.Log("STORY_INSERT_BEGIN: Dad comes onto the porch");
            PauseBeat(duration,()=>{
                shadowDad.enabled=false;
                if(verifyingRoute) Debug.Log("STORY_INSERT_END: Dad comes onto the porch");
                Say("Dad",Expression.Quiet,new[]{"I heard you. I’ll go to Grandma. Stay here under the roof, where the boards are dry."},()=>
                Say("Grace",Expression.Quiet,new[]{"He turns back toward the house. I keep my fingers wrapped around the rail."},ReturnFromPorch));
            },t=>{
                var feet=t<.16f?Vector2.Lerp(from,landing,Ease(.02f,.16f,t)):
                    Vector2.Lerp(landing,PorchDadStop,Ease(.16f,.86f,t));
                if(woodSteps.Length>0 && Vector2.Distance(lastStep,feet)>=47){
                    sound.PlayOneShot(woodSteps[stepSound++%woodSteps.Length],.20f);
                    lastStep=feet;
                }
                PlaceShade(feet);
                ReleasePursuitDad(strain,Ease(.16f,.72f,t),Ease(.42f,.84f,t));
            });
        }

        void ReturnFromPorch()
        {
            Play("Key",.22f);
            Vector2 sill=DoorPoint(Room.Porch,Room.Foyer);
            Vector2 landing=new Vector2(sill.x,PorchAisle);
            PauseBeat(3.8f,()=>{
                storyDemo.step=Beat.Photograph;
                revealingDad=false;
                reunionFocus=0;
                Travel(Room.Bedroom,574,588);
                transition=0;
                PlayMusic("Farewell41");
                PauseBeat(1.10f,()=>Say("Grace",Expression.Reflective,new[]{
                    "I can still hear the rain. I’m holding Grandma’s box again."
                }),t=>hud.Fade(1-Ease(0,1,t)));
            },t=>{
                var feet=t<.87f?Vector2.Lerp(PorchDadStop,landing,Ease(0,.87f,t)):
                    Vector2.Lerp(landing,sill,Ease(.87f,1,t));
                dadInRoom.transform.position=World(feet);
                dadInRoom.sortingOrder=ActorView.Depth(dadInRoom.transform.position.y);
                hud.Fade(Ease(.75f,1,t));
            });
        }

        void PlaceShade(Vector2 feet)
        {
            var stride=feet-shadowFeet;
            if(stride.sqrMagnitude>.01f)dadHeading=stride.normalized;
            shadowFeet=feet;
            if(storyDemo.step==Beat.Chase && storyDemo.dadTracked && storyDemo.dadRoom==(int)currentRoom)storyDemo.dadPosition=feet;
            shadowDad.transform.position=World(feet);
            shadowDad.sortingOrder=ActorView.Depth(shadowDad.transform.position.y);
        }
        Material dadHallLight;
        static readonly int Tension = Shader.PropertyToID("_Tension");
        float PhotoTension => Mathf.Max(.08f,1f - storyDemo.photos * .29f);
        SpriteRenderer eastDoor;
        void ConfigureChaseProps()
        {
            if(!shadowDad){
                shadowDad=FatherFigure("Dad in the hallway",Vector2.zero,DadHeight);
                dadHallLight=new Material(Resources.Load<Shader>("KitchenChapter/Art/DadHallLight"));
                shadowDad.sharedMaterial=dadHallLight;
                FatherGait.Attach(shadowDad,true);
                var haze=Prop("Smoke behind Dad’s shoulders",GlowSprite(),Vector2.zero,1,1);
                haze.gameObject.AddComponent<FatherBreath>().Bind(shadowDad,dadHallLight);
                dadBaseScale=dadInRoom.transform.localScale;
                loosePrint=Prop("A dropped photograph",Plate41("Boy41"),Vector2.zero,37,30);
                loosePrint.transform.rotation=Quaternion.Euler(0,0,9);
                if(!glow) glow=GlowSprite();
                trailLight=Prop("Gold light in the doorway",glow,Vector2.zero,81,40);
                trailLight.sortingOrder=3;
                directional=gameObject.AddComponent<AudioSource>();
                directional.playOnAwake=false;
            }
            shadowRoute.Clear();shadowDrift=Vector2.zero;nextPath=0;recoilLeft=0;
            if(!eastDoor){
                var parlor=LoadTexture("Parlor");
                // Match the existing west door's scale and floor line on the opposite wall.
                var frame=new Rect(213f/1448*parlor.width,(1086-279f)/1086*parlor.height,
                    115f/1448*parlor.width,165f/1086*parlor.height);
                eastDoor=Prop("Door toward the inner hall",InventorySprite(parlor,frame),new Vector2(852,156),92,132);
            }
            float roomScale=currentRoom switch{
                Room.Hall=>.93f,
                Room.Foyer=>.93f,
                Room.DeepRoom=>.98f,
                _=>1f
            };
            var dadScale=new Vector3(dadBaseScale.x*roomScale,dadBaseScale.y*roomScale,1);
            dadInRoom.transform.localScale=shadowDad.transform.localScale=dadScale;
            dadInRoom.color=Color.white;
            bool chasing=storyDemo.step==Beat.Chase;
            ResetEncounter();
            eastDoor.enabled=currentRoom==Room.Parlor;
            shadowDad.enabled=chasing;shadowDad.flipX=false;
            loosePrint.enabled=chasing && ChaseRoom>=0 && ChaseRoom<prints.Length && storyDemo.photos==ChaseRoom;
            if(chasing){
                int n=ChaseRoom;
                if(!storyDemo.dadTracked){
                    storyDemo.dadTracked=storyDemo.alarmRaised=true;storyDemo.dadRoom=(int)Room.Dining;
                    storyDemo.dadPosition=new Vector2(439,572);
                }
                shadowDad.enabled=storyDemo.dadRoom==(int)currentRoom;
                if(currentRoom==Room.Porch && shadowDad.enabled &&
                    Physics2D.OverlapCircle(World(storyDemo.dadPosition),ShadowRadius,1<<8))
                    storyDemo.dadPosition=InsideDoor(Room.Foyer,Room.Porch);
                if(n==2 && !shadowDad.enabled)loosePrint.enabled=false;
                PlaceShade(storyDemo.dadPosition);shadowDad.color=Color.white;
                shadowDad.GetComponent<FatherGait>().ResetPosition();
                lastSeenFeet=grace.Feet;lostSightTime=0;
                gracePeriod=.85f;stun=0;
                dadHallLight.SetFloat(Tension,PhotoTension);
                if(loosePrint.enabled){
                    loosePrint.sprite=Plate41(PhotoArt[n]);loosePrint.transform.position=World(prints[n]-new Vector2(0,6));
                    loosePrint.sortingOrder=ActorView.Depth(World(prints[n]).y)-1;
                }
            }
            trailLight.enabled=(chasing && ChaseRoom>=0) || storyDemo.step==Beat.Lamp || storyDemo.step==Beat.Exit || (storyDemo.step==Beat.Search && storyDemo.called);
            if(storyDemo.step==Beat.Exit && currentRoom==Room.DeepRoom){
                dadInRoom.transform.position=World(DadRestingPlace);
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
            bool toPorch=false;
            if(storyDemo.step==Beat.Chase){
                int n=ChaseRoom;
                toPorch=currentRoom==Room.Foyer || currentRoom==Room.Porch;
                if(n>=0 && n<prints.Length && storyDemo.photos==n)
                    point=n==1 && !PrintClearOfDad && melodyTime<=0?KeyReach:n==2?CallSpot:prints[n];
                else if(n<0)return;
                else if(currentRoom==Room.Porch)point=DoorPoint(Room.Porch,Room.Garden);
                else point=n==0?DoorPoint(Room.Parlor,Room.Hall):exits[n];
            }
            else if(storyDemo.step==Beat.Lamp && currentRoom==Room.Dining)point=DoorPoint(Room.Dining,Room.Parlor);
            else if(storyDemo.step==Beat.Exit && targets.Length>0)point=targets[0].Feet;
            else point=storyDemo.step==Beat.Search?new Vector2(909,477):new Vector2(576,catalog.rooms[(int)currentRoom].top+17);
            float time=Time.time;
            trailLight.transform.position=World(point+new Vector2(0,3*Mathf.Sin(time*1.7f)));

            float opacity=.51f+.11f*Mathf.Sin(time*2.2f);
            trailLight.color=toPorch?new Color(.54f,.83f,.94f,opacity):new Color(1,.77f,.38f,opacity);

        }
        bool TickStory41(float dt)
        {
            if(!InNewStory)return false;
            if(InPassages){ExplorePassages();return false;}
            if(storyDemo.step!=Beat.Chase || ChaseRoom<0)return false;
            if(!shadowDad.enabled && storyDemo.photos<prints.Length)FollowBetweenRooms(dt);
            dadHallLight.SetFloat(Tension, Mathf.MoveTowards(dadHallLight.GetFloat(Tension),PhotoTension,dt*.42f));
            if(storyDemo.photos==prints.Length)return false;
            if(TickEncounter(dt))return lines!=null;
            if(!shadowDad.enabled)return false;
            if(recoilLeft>0){
                var retreat=Vector2.MoveTowards(shadowFeet,recoilGoal,dt*135);
                if(ShadowClear(shadowFeet,retreat))PlaceShade(retreat);
                recoilLeft-=dt;
            }
            if((gracePeriod-=dt)>0 || (stun-=dt)>0)return false;
            Vector2 delta=grace.Feet-shadowFeet;
            if(melodyTime>0 && motor.Running && delta.magnitude<62){
                melodyTime=0;hallKeyTurned=false;lastSeenFeet=grace.Feet;lostSightTime=0;
                directional.Stop();windingBox.transform.position=boxRest;
                shadowRoute.Clear();gracePeriod=.85f;
                Notice(null,"Your shoes scrape the boards. Dad looks up.",1.8f);
                return false;
            }
            if(melodyTime<=0 && delta.magnitude<24 && ShadowClear(shadowFeet,grace.Feet)){
                storyDemo.touches++;
                PauseBeat(1.2f,()=>{
                    var start=currentRoom==Room.Porch?InsideDoor(Room.Foyer,Room.Porch):new Vector2(576,615);
                    motor.Place(World(start));grace.Feet=start;gracePeriod=2.8f;stun=.9f;handAction=HandAction.None;
                    memoryFade=0;if(storyDemo.touches==1)Notice(null,"His hand closes on your shoulder—but you twist free and run. Crouch (C) to quiet your steps, and keep furniture between you and his gaze.",4.2f);
                    else Notice(null,storyDemo.photos==0?"A breath. Her voice is still ahead.":"The photograph is still in your hand.",2.4f);
                },t=>memoryFade=.42f*Mathf.Sin(t*Mathf.PI));
                return true;
            }
            // Heavy footsteps telegraph his distance long before he rounds the door.
            if(lastShadeFeet==Vector2.zero)lastShadeFeet=shadowFeet;
            stepAccum+=Vector2.Distance(shadowFeet,lastShadeFeet);
            lastShadeFeet=shadowFeet;
            if(stepAccum>54){
                stepAccum=0;stepAlt=!stepAlt;
                float audible=Mathf.Clamp01(1-Vector2.Distance(shadowFeet,grace.Feet)/520f)*.74f;
                if(audible>.05f)Play(stepAlt?"RM_ChaseStepB":"RM_ChaseStepA",audible);
            }
            // First-time teaching for each photograph puzzle, then a nudge if the player stalls.
            if(lines==null){
                if(lastChaseRoom!=(int)currentRoom){lastChaseRoom=(int)currentRoom;chaseIdle=0;}
                chaseIdle+=dt;
                if(!hintedSofa && storyDemo.photos==0 && currentRoom==Room.Parlor){
                    hintedSofa=true;chaseIdle=0;
                    Notice(null,"A white corner peeks out behind the sofa—her photograph! Crouch (C) beside it, but only while his back is turned.",4.8f);
                }
                else if(!hintedHall && storyDemo.photos==1 && currentRoom==Room.Hall){
                    hintedHall=true;chaseIdle=0;
                    Notice(null,"The print is pinned under the far door, right by his shoes. Grandma’s music box is on the little table—wind it and he will follow the tune away.",5.2f);
                }
                else if(!hintedDeep && storyDemo.photos==2 && currentRoom==Room.DeepRoom){
                    hintedDeep=true;chaseIdle=0;
                    Notice(null,"The last photograph is in Dad’s own hand. Stand beside Grandma and call him—some part of him still hears you.",4.8f);
                }
                else if(chaseIdle>26){
                    chaseIdle=0;
                    Notice(null,storyDemo.photos==0?"Crouch (C) beside the sofa in the parlor while his back is turned.":
                        storyDemo.photos==1?"Wind the music box on the hall table, then ease the print free while he listens.":
                        storyDemo.photos==2?"Stand beside Grandma in the back room and call out to Dad.":
                        "All three photographs are yours—bring them to Grandma.",3.8f);
                }
            }
            ChaseGrace(dt);
            return false;
        }

        readonly List<Vector2> shadowRoute=new List<Vector2>();
        Vector2 shadowGoal,shadowDrift,recoilGoal;
        float nextPath,recoilLeft,surgeClock,lostSightTime;
        Vector2 lastShadeFeet;
        float stepAccum, chaseIdle;
        bool stepAlt, hintedSofa, hintedHall, hintedDeep;
        int lastChaseRoom=-1;
        Vector2 lastSeenFeet;
        const float ShadowRadius=.14f;

        static bool ShadowClear(Vector2 from,Vector2 to)
        {
            var delta=World(to-from);
            if(delta.sqrMagnitude<.000001f)return true;
            return !Physics2D.CircleCast(World(from),ShadowRadius,delta.normalized,delta.magnitude,(1<<8)|(1<<9));
        }

        // Search only when a piece of furniture breaks sight. Keep the corners until the girl
        // changes course, so the shadow cannot oscillate between two sides of the same chair.
        void FindShadowRoute(Vector2 goal)
        {
            const int stride=22;
            shadowRoute.Clear();shadowGoal=goal;
            Vector2Int origin=Vector2Int.RoundToInt(shadowFeet/stride);
            var first=new Queue<Vector2Int>();
            var parent=new Dictionary<Vector2Int,Vector2Int>{{origin,origin}};
            first.Enqueue(origin);
            while(first.Count>0){
                var cell=first.Dequeue();
                Vector2 here=cell==origin?shadowFeet:(Vector2)cell*stride;
                if(ShadowClear(here,goal)){
                    shadowRoute.Add(goal);
                    for(var n=cell;n!=origin;n=parent[n])shadowRoute.Add((Vector2)n*stride);
                    shadowRoute.Reverse();return;
                }
                foreach(var step in ShadowSteps){
                    var next=cell+step;Vector2 there=(Vector2)next*stride;
                    if(there.x<127 || there.x>1025 || there.y<235 || there.y>790 || parent.ContainsKey(next))continue;
                    if(!ShadowClear(here,there))continue;
                    parent.Add(next,cell);first.Enqueue(next);
                }
            }
        }
        static readonly Vector2Int[] ShadowSteps={Vector2Int.up,Vector2Int.left,Vector2Int.right,Vector2Int.down,
            new Vector2Int(1,-1),new Vector2Int(-1,-1),new Vector2Int(1,1),new Vector2Int(-1,1)};

        void ChaseGrace(float dt)
        {
            Vector2 delta=grace.Feet-shadowFeet;
            float range=delta.magnitude;
            bool inView=Vector2.Dot(delta.normalized,dadHeading)>.04f || range<85;
            if(BehindSofaBack){
                lostSightTime=2;lastSeenFeet=new Vector2(427,576);
                MoveDadToward(SearchPoint(),106,dt);
                return;
            }
            bool seen=inView && range<(motor.Crouched?169:325) && DadHasSight;
            if(melodyTime>0){
                MoveDadToward(KeyReach,118,dt);
                return;
            }
            if(seen){
                lastSeenFeet=grace.Feet;lostSightTime=0;
            }else{
                lostSightTime+=dt;
            }
            bool searching=lostSightTime>3.6f;
            var goal=searching?SearchPoint():lastSeenFeet;
            float last=surgeClock;
            surgeClock=Mathf.Repeat(surgeClock+dt,5.6f);
            if(!searching && last<3.35f && surgeClock>=3.35f)Play("RM_StoryTap",.32f);
            float rush=Mathf.SmoothStep(0,1,Mathf.InverseLerp(3.65f,4.15f,surgeClock))*
                       (1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(4.85f,5.55f,surgeClock)));
            float speed=searching?92:motor.RunSpeed*Ppu*(storyDemo.touches>=2?.31f+.09f*rush:.40f+.12f*rush);
            MoveDadToward(goal,speed,dt);
        }

        void MoveDadToward(Vector2 goal,float speed,float dt)
        {
            if(Vector2.Distance(shadowFeet,goal)<4){shadowDrift=Vector2.zero;return;}
            if(ShadowClear(shadowFeet,goal))shadowRoute.Clear();
            else{
                if(Time.time>=nextPath && (shadowRoute.Count==0 || (shadowGoal-goal).sqrMagnitude>36*36)){
                    FindShadowRoute(goal);nextPath=Time.time+.35f;
                }
                if(shadowRoute.Count==0){shadowDrift=Vector2.zero;return;}
                while(shadowRoute.Count>1 && ShadowClear(shadowFeet,shadowRoute[1]))shadowRoute.RemoveAt(0);
                goal=shadowRoute[0];
                if((goal-shadowFeet).sqrMagnitude<16){shadowRoute.RemoveAt(0);return;}
            }
            var desired=(goal-shadowFeet).normalized*speed;
            shadowDrift=Vector2.MoveTowards(shadowDrift,desired,dt*speed*5);
            var move=Vector2.ClampMagnitude(shadowDrift*dt,(goal-shadowFeet).magnitude);
            if(!ShadowClear(shadowFeet,shadowFeet+move)){
                move=Vector2.MoveTowards(shadowFeet,goal,speed*dt)-shadowFeet;
                shadowDrift=Vector2.zero;
                if(!ShadowClear(shadowFeet,shadowFeet+move)){shadowRoute.Clear();return;}
            }
            PlaceShade(shadowFeet+move);
        }

        void PickPhoto(int n)
        {
            if(storyDemo.photos!=n)return;
            storyDemo.photos++;Play("RM_Chime",.32f);loosePrint.enabled=false;
            Notice(PhotoArt[n],photoLines[n],2.5f);
            stun=storyDemo.touches>=2?4.2f:1.85f;
            var away=(shadowFeet-grace.Feet).normalized;
            var end=shadowFeet+away*64;
            recoilGoal=ShadowClear(shadowFeet,end)?end:shadowFeet;
            recoilLeft=n==2?0:.48f;shadowRoute.Clear();shadowDrift=Vector2.zero;
            handAction=HandAction.None;RefreshPursuitTargets();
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
            if(storyDemo.photos!=prints.Length || revealingDad)return;
            BeginPursuitResolution();
            Say("Grace",Expression.Concern,new[]{"There you are. Here, Grandma. I’ve got all three."},()=>
            Say("Grandma",Expression.Quiet,new[]{"Oh, my pictures. Come where I can see you, love. Both of you."},()=>{
                var from=BringDadIntoView(Room.Hall);
                float strain=dadHallLight.GetFloat(Tension);
                if(verifyingRoute) Debug.Log("STORY_INSERT_BEGIN: Dad comes to a stop");
                grandma.View.Look(World(DadRestingPlace-grandma.Feet));
                grace.View.Look(World(DadRestingPlace-grace.Feet));
                PlayMusic("RM_Remember");
                PauseBeat(3.65f,()=>{
                    shadowDad.enabled=false;
                    if(verifyingRoute) Debug.Log("STORY_INSERT_END: Dad comes to a stop");
                    Say("Grace",Expression.Concern,new[]{"Dad, your hands are shaking. Here. I found the one that fell by your shoe."},RememberDadsFootsteps);
                },t=>{
                    float arrival=Ease(0,.48f,t);
                    PlaceShade(Vector2.Lerp(from,DadRestingPlace,arrival));
                    ReleasePursuitDad(strain,Ease(.30f,.83f,t),Ease(.42f,.91f,t));
                    reunionFocus=Ease(0,.85f,t);
                });
            }));
        }

        void BeginPursuitResolution()
        {
            revealingDad=true;
            trailLight.enabled=false;
            if(toast) toast.gameObject.SetActive(false);
            toastLeft=0;
        }

        Vector2 BringDadIntoView(Room from,Vector2? entry=null)
        {
            if(shadowDad.enabled)return shadowFeet;
            storyDemo.dadRoom=(int)currentRoom;
            PlaceShade(entry??InsideDoor(from,currentRoom));
            shadowDad.enabled=true;
            shadowDad.GetComponent<FatherGait>().ResetPosition();
            Play("RM_DoorCreak",.30f);
            return shadowFeet;
        }

        void ReleasePursuitDad(float strain,float calm,float blend)
        {
            dadHallLight.SetFloat(Tension,Mathf.Lerp(strain,0,calm));
            if(blend<=0)return;
            if(!dadInRoom.enabled){
                dadInRoom.transform.position=shadowDad.transform.position;
                dadInRoom.enabled=true;
                dadInRoom.GetComponent<FatherGait>().ResetPosition();
            }
            dadInRoom.transform.position=shadowDad.transform.position;
            dadInRoom.sortingOrder=shadowDad.sortingOrder+1;
            dadInRoom.color=new Color(1,1,1,blend);
            shadowDad.color=new Color(1,1,1,1-blend);
        }
        void RememberDadsFootsteps()
        {
            hud.Picture(Plate41("DadDoor41"));
            Say("Dad",Expression.Quiet,new[]{
                "I could see the rain on the steps. I kept thinking, if she slips again, I won’t get there in time.",
                "After your mum took you out, I was still down there picking up the pictures. I could hear her asking to go home."
            },()=>{
                hud.Picture(null);
                Say("Grandma",Expression.Concern,new[]{"When you shouted, I was frightened. For a minute I didn’t know these walls."},()=>
                Say("Dad",Expression.Grief,new[]{"I’m sorry, Mum. I kept telling you where you were. I never asked why you wanted to go.","Would it be all right if I sat here a little?"},()=>
                Say("Grandma",Expression.Warm,new[]{"Yes. Here, beside me. Give me a moment."},OpenGardenLatch)));
            });
        }

        void OpenGardenLatch()
        {
            Say("Grandma",Expression.Warm,new[]{"The glasshouse is right here. The catch sticks in wet weather. Watch my thumb."},()=>{
                var from=grandma.Feet;
                var catchSide=new Vector2(613,429);
                bool released=false;
                grace.View.Look(World(catchSide-grace.Feet));
                PauseBeat(2.15f,()=>{
                    revealingDad=false;
                    storyDemo.step=Beat.Exit;
                    ConfigureStoryRoom();
                    grandma.View.Look(World(grace.Feet-grandma.Feet));
                    Say("Grace",Expression.Reflective,new[]{"One little click. Grandma holds the door while I go through."});
                },t=>{
                    if(!released && t>=.45f){
                        released=true;
                        Play("Key",.30f);
                    }
                    MoveGrandma(t<.45f?Vector2.Lerp(from,catchSide,Ease(0,.37f,t)):
                        Vector2.Lerp(catchSide,new Vector2(495,429),Ease(.52f,1,t)));
                });
            });
        }
        void ShowEnding()
        {
            Story41Log.Finish(storyDemo.firstChoice,storyDemo.ribbon,storyDemo.cardsSeen,storyDemo.wrongTotal,storyDemo.assistedMaze,storyDemo.noteRead,storyDemo.touches,storyDemo.lookedBack);
            Required("Remember Me  ·  The End",new[]{"Care and resources","Return to title"},choice=>{
                if(choice==0) EndCard();
                else UnityEngine.SceneManagement.SceneManager.LoadScene("RememberMeAct1");
            });
        }

        void EndCard()
        {
            hud.Picture(null);
            Say("Remember Me",new[]{"This was Eleanor’s family. Another person may want different help, even on a different day.",
                "Ask what feels helpful. Offer one step and leave time to answer. People who give care need someone to listen, too."},()=>EndButtons());
        }
        [SerializeField] string posttestUrl;
        void EndButtons()
        {
            bool hasSurvey=Uri.TryCreate(posttestUrl,UriKind.Absolute,out var survey) && survey.Scheme=="https";
            string[] options=hasSurvey?new[]{"Communication guide","Export playtest activity","Return to title","Study questionnaire"}:new[]{"Communication guide","Export playtest activity","Return to title"};
            Offer("Care and resources",options,n=>{
                if(n==2){UnityEngine.SceneManagement.SceneManager.LoadScene("RememberMeAct1");return;}
                if(n==0)Application.OpenURL("https://www.alz.org/help-support/caregiving/daily-care/communications");
                else if(n==3)Application.OpenURL(survey.AbsoluteUri);
                else {var location=Story41Log.Export();Say("Playtest activity export",new[]{"Exported activity data: "+location},EndButtons);return;}
                EndButtons();
            },false);
        }
    }
}
