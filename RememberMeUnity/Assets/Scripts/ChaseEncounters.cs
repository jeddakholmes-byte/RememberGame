using System.Collections.Generic;
using UnityEngine;
using Expression = RememberMe.Act1Game.Expression;

namespace RememberMe
{
    public sealed partial class KitchenPrototype
    {
        static readonly Vector2 SofaReach = new Vector2(291,415);
        static readonly Vector2 MusicTable = new Vector2(433,420);
        static readonly Vector2 KeyReach = new Vector2(433,451);
        static readonly Vector2 HallGuard = new Vector2(824,395);
        static readonly Vector2 CallSpot = new Vector2(510,546);
        enum HandAction { None, SlidePrint, FreePrint, WaitForDad, Offered }
        HandAction handAction;
        float handTime, melodyTime;
        bool hallKeyTurned;
        int patrolLeg;
        Vector2 dadHeading;
        SpriteRenderer hallDesk, windingBox, hallBench;
        Vector3 boxRest;

        static readonly Rect BedroomRug = new Rect(462,422,279,155);
        bool OnBedroomRug => currentRoom==Room.Bedroom && BedroomRug.Contains(grace.Feet);
        float ListenForStep()
        {
            if(storyDemo.step!=Beat.Chase || !shadowDad || !shadowDad.enabled)return 1;
            float loudness=OnBedroomRug?.26f:1;
            float reach=(motor.Crouched?20:motor.Running?333:135)*loudness;
            if(melodyTime<=0 && Vector2.Distance(shadowFeet,grace.Feet)<reach){
                lastSeenFeet=grace.Feet; lostSightTime=0;
            }
            return loudness;
        }

        string PursuitObjective()
        {
            if(currentRoom==Room.Foyer) return "Open the front door to call Dad, or go back for Grandma.";
            if(currentRoom==Room.Porch) return "Call Dad from the porch rail.";
            if(currentRoom==Room.Bedroom) return "Hide on the rug, then return to the clock hall.";
            if(currentRoom==Room.Parlor && storyDemo.photos==0)
                return "Crouch beside the sofa (C), or head to the front porch.";
            if(currentRoom==Room.Hall){
                if(storyDemo.photos>1) return "Go through the far door to Grandma.";
                if(PrintClearOfDad) return "Free the photograph at the far door.";
                return melodyTime>0 ? "Wait for Dad to turn toward the music." : "Wind Grandma’s music box to draw Dad away.";
            }
            if(currentRoom==Room.DeepRoom && storyDemo.photos==2)
                return handAction==HandAction.Offered ? "Take the photograph from Dad." :
                       handAction==HandAction.WaitForDad ? "Stay where Dad can see you." : "Grandma is here. Call Dad over.";
            return currentRoom==Room.DeepRoom ? "Give Grandma her three photographs." : "Take the oak door toward Grandma, or the front door toward Dad.";
        }

        void ResetEncounter()
        {
            handAction=HandAction.None;
            handTime=melodyTime=0;
            hallKeyTurned=false;
            patrolLeg=0;
            dadHeading=Vector2.down;
            bool hall=InNewStory && currentRoom==Room.Hall;
            if(hall && !hallDesk){
                hallDesk=Prop("Hall console",studyDeskArt,MusicTable,139,86);
                windingBox=Prop("Wind-up music box",HallBoxSprite(),MusicTable-new Vector2(0,59),49,39);
                windingBox.sortingOrder=hallDesk.sortingOrder+1;
                boxRest=windingBox.transform.position;
                hallBench=RoomProp("Scarf on the oak settle","HallSettle41",new Vector2(692,371),112,96);
            }
            if(hallDesk){hallBench.enabled=hallDesk.enabled=windingBox.enabled=hall; windingBox.transform.position=boxRest;}
            if(directional)directional.Stop();
        }

        Sprite HallBoxSprite()
        {
            // Trace the lid, cabinet and open brass key from the existing music-box close-up.
            var texture=musicBoxArt.texture;
            float scale=texture.width/330f;
            var crop=new Rect(45*scale,texture.height-185*scale,216*scale,174*scale);
            var sprite=Sprite.Create(texture,crop,new Vector2(.5f,0),Ppu,0,SpriteMeshType.FullRect);
            var points=new List<Vector2>();
            var triangles=new List<ushort>();
            void Quad(Vector2 a,Vector2 b,Vector2 c,Vector2 d){
                int start=points.Count;
                foreach(var v in new[]{a,b,c,d})points.Add(new Vector2(v.x-45,185-v.y)*scale);
                foreach(int offset in new[]{0,1,2,0,2,3})triangles.Add((ushort)(start+offset));
            }
            Quad(new Vector2(90,21),new Vector2(221,14),new Vector2(224,93),new Vector2(94,104));
            Quad(new Vector2(94,104),new Vector2(224,93),new Vector2(258,140),new Vector2(116,151));
            Quad(new Vector2(94,104),new Vector2(116,151),new Vector2(117,182),new Vector2(95,151));
            Quad(new Vector2(116,151),new Vector2(258,140),new Vector2(256,169),new Vector2(117,182));
            Quad(new Vector2(69,58),new Vector2(91,55),new Vector2(91,63),new Vector2(69,63));
            Vector2 Ring(float angle,float rx,float ry) =>
                new Vector2(59+Mathf.Cos(angle)*rx,61+Mathf.Sin(angle)*ry);
            for(int i=0;i<20;i++){
                float a=i*Mathf.PI/10,b=(i+1)*Mathf.PI/10;
                Quad(Ring(a,11.6f,18.7f),Ring(b,11.6f,18.7f),Ring(b,8.5f,15),Ring(a,8.5f,15));
            }
            sprite.OverrideGeometry(points.ToArray(),triangles.ToArray());
            roomPropSprites.Add(sprite);
            return sprite;
        }

        void AddPhotoEncounter(List<Target> list,int n)
        {
            if(n==0)list.Add(Spot((int)SofaReach.x,(int)SofaReach.y,"Reach under the sofa",StartSofaReach));
            if(n==1){
                list.Add(Spot((int)KeyReach.x,(int)KeyReach.y,"Wind the music box",WindHallBox));
                list.Add(Spot((int)prints[1].x,(int)prints[1].y,"Ease the print under the door",StartHallReach));
            }
            if(n==2)list.Add(handAction==HandAction.Offered
                ? Spot((int)CallSpot.x,(int)CallSpot.y,"Take Dad’s outstretched photograph",()=>PickPhoto(2))
                : Spot((int)CallSpot.x,(int)CallSpot.y,"Call to Dad",CallFather));
        }

        void RefreshPursuitTargets()
        {
            var list=new List<Target>();
            ChaseTargets(list); LivedInRoom(list);targets=list.ToArray(); RefreshThresholdLights();nearby=null;
        }

        bool Within(Vector2 point,float radius) => (grace.Feet-point).sqrMagnitude<=radius*radius;
        // At knee height the high upholstered back blocks the view from the carpet.
        // Dad can still see along the narrow aisle if he comes around either arm.
        bool BehindSofaBack => currentRoom==Room.Parlor && motor.Crouched &&
            Within(SofaReach,47) && (shadowFeet.y>435 || shadowFeet.x>354 || shadowFeet.x<191);
        bool DadHasSight => !BehindSofaBack && ShadowClear(shadowFeet,grace.Feet);
        bool ExposedAtSofa => shadowDad.enabled && Vector2.Distance(shadowFeet,grace.Feet)<110 && DadHasSight &&
            Vector2.Dot((grace.Feet-shadowFeet).normalized,dadHeading)>.35f;

        void StartSofaReach()
        {
            if(handAction!=HandAction.None)return;
            if(!motor.Crouched || !Within(SofaReach,43)){
                Notice(null,"A white corner sticks out behind the sofa. C to crouch beside it.",3);return;
            }
            if(ExposedAtSofa){Notice(null,"His shoes are still in view. Let him pass the end of the sofa.",2.5f);return;}
            handAction=HandAction.SlidePrint; handTime=0;
            Play("RM_StoryTap",.15f);
        }

        void WindHallBox()
        {
            if(!Within(KeyReach,63)){Notice(null,"The key is on the little hall table.",2);return;}
            hallKeyTurned=true; melodyTime=12; shadowRoute.Clear(); nextPath=0;
            directional.Stop(); directional.panStereo=-.55f; AudioPreferences.SetVolume(directional,.43f);
            directional.clip=Act1Game.LoadSoundtrack("musicbox");
            var winding=Resources.Load<AudioClip>("MusicBox/Winding");
            if(winding)sound.PlayOneShot(winding,.18f);
            directional.Play();
            Notice(null,shadowDad.enabled
                ? "...Is that Mom’s music box? Wait for Dad to turn toward the little table."
                : "The melody carries into the next room. The paper is loose for now.",2.8f);
        }

        bool PrintClearOfDad => hallKeyTurned && (!shadowDad.enabled || Vector2.Distance(shadowFeet,prints[1])>170);
        void StartHallReach()
        {
            if(handAction!=HandAction.None)return;
            if(!PrintClearOfDad){Notice(null,"His shoe holds the door against the paper. Grandma’s music box is on the left.",3);return;}
            if(!Within(prints[1],45)){Notice(null,"Come close to the paper caught under the far door.",2);return;}
            handAction=HandAction.FreePrint; handTime=0;
        }

        void CallFather()
        {
            if(handAction!=HandAction.None)return;
            handAction=HandAction.WaitForDad;handTime=0;shadowRoute.Clear();shadowDrift=Vector2.zero;
            Say("Grace",Expression.Concern,new[]{"Dad, listen. It’s Grandma’s song."},()=>
                PauseBeat(SingFamily("LullabyGrace"),()=>
                {
                    StopFamilySong();
                    Say("Grace",Expression.Warm,new[]{"Dad, please stop. Grandma is right here."},CalmDadAtSong);
                },realTime:true));
        }

        bool TickEncounter(float dt)
        {
            if(melodyTime>0){
                melodyTime=Mathf.Max(0,melodyTime-dt);
                AudioPreferences.SetVolume(directional,.43f*Mathf.Clamp01(melodyTime/1.2f));
                if(melodyTime==0)directional.Stop();
                windingBox.transform.position=boxRest+Vector3.up*(.012f*Mathf.Abs(Mathf.Sin(melodyTime*6)));
            }
            if(shadowDad.enabled && (handAction==HandAction.WaitForDad || handAction==HandAction.Offered)){
                if(!storyDemo.dadCalmed && !Within(CallSpot,112)){
                    handAction=HandAction.None; handTime=0;gracePeriod=1.2f;RefreshPursuitTargets();
                    Notice(null,"He stops reaching. You can call him again from beside Grandma.",2.5f);return false;
                }
                Vector2 beside=CallSpot+new Vector2(37,-18);
                if(Vector2.Distance(shadowFeet,beside)>7){MoveDadToward(beside,109,dt);}
                else if(handAction==HandAction.WaitForDad && (handTime+=dt)>.85f){
                    handAction=HandAction.Offered; RefreshPursuitTargets();
                    Say("Dad",Expression.Quiet,new[]{"...I held it too tight. I bent the corner."});
                }
                loosePrint.transform.position=shadowDad.transform.position+new Vector3(.13f,.37f,0);
                loosePrint.sortingOrder=shadowDad.sortingOrder+1;
                return true;
            }
            if(storyDemo.photos==2 && currentRoom==Room.DeepRoom && loosePrint.enabled){
                loosePrint.transform.position=shadowDad.transform.position+new Vector3(.12f,.34f,0);
                loosePrint.sortingOrder=shadowDad.sortingOrder+1;
            }
            if(handAction!=HandAction.SlidePrint && handAction!=HandAction.FreePrint)return false;
            bool sofa=handAction==HandAction.SlidePrint;
            Vector2 point=sofa?SofaReach:prints[1];
            if(!Within(point,49) || (sofa?(!motor.Crouched || ExposedAtSofa):!PrintClearOfDad)){
                handAction=HandAction.None; handTime=0;
                loosePrint.transform.position=World(prints[ChaseRoom]);
                Notice(null,sofa?"She lets the corner go. Wait for his footsteps to pass.":"The paper slips back under the door.",2);
                return false;
            }
            handTime+=dt;
            float progress=Mathf.SmoothStep(0,1,Mathf.Clamp01(handTime/(sofa?1.55f:1.10f)));
            loosePrint.transform.position=World(Vector2.Lerp(prints[ChaseRoom],grace.Feet-new Vector2(0,32),progress));
            if(progress>=1){handAction=HandAction.None;PickPhoto(ChaseRoom);}
            return false;
        }

        Vector2 SearchPoint()
        {
            if(currentRoom==Room.Hall && storyDemo.photos==1)return HallGuard;
            if(currentRoom!=Room.Parlor)return lastSeenFeet;
            Vector2 a=new Vector2(443,599), b=new Vector2(678,386);
            Vector2 goal=patrolLeg==0?a:b;
            if(Vector2.Distance(shadowFeet,goal)<14)patrolLeg=1-patrolLeg;
            return patrolLeg==0?a:b;
        }
    }
}
