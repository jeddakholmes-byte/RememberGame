using System;
using System.Collections.Generic;
using UnityEngine;
using Expression = RememberMe.Act1Game.Expression;

namespace RememberMe
{
    public sealed partial class KitchenPrototype
    {
        enum Beat { Opening, Lids, Cookies, Window, Maze, Search, Name, Garden, LastSong, Goodbye, Photograph, Sit, End, Cooperate, Lamp, Chase, Exit, ToStudy, GiveCake, ReturnFromDad }
        [Serializable] sealed class StoryProgress
        {
            public Beat step;
            public int matched, crossing, photos, touches, wrongHere, wrongTotal;
            public bool called, noteRead, lookedBack, ribbon, cardsSeen, assistedMaze, packed, copied, songPlayed, foundPhoto;
            public bool newPassages, cakeDelivered, leftThroughPorch, chaseForkSeen, enteredBedroomChase;
            public int sealedWings, fadingWing, mazeMemories;
            public string firstChoice="";
        }

        StoryProgress storyDemo = new StoryProgress();
        bool InNewStory => storyDemo.step != Beat.Opening;
        bool StoryFollowing => false;
        Sprite[] storyDadFaces;
        [SerializeField] Sprite studyDeskArt, studyRugArt, deskBookArt;
        SpriteRenderer dadInRoom, deskNotes, storyChair, waitingBox, studyDesk, studyRug, notebook, photoOnShelf, boxOnTable;
        Sprite endPlate;
        SpriteRenderer[] draftScraps;
        Sprite gardenClose;
        AudioClip firstPhrase, fullPhrase;
        string StoryObjective()
        {
            switch (storyDemo.step)
            {
                case Beat.Lids: return "Find three pantry pairs.";
                case Beat.Cooperate: return baking==0?"Mix the biscuit dough with Grandma.":baking==1?"Shape biscuits on the blue tray.":"Stamp Dad’s biscuit.";
                case Beat.Cookies: return "Take the cake to Dad.";
                case Beat.ToStudy: return "Dad’s study is by the clock.";
                case Beat.GiveCake: return "Give Dad the cake.";
                case Beat.ReturnFromDad: return "Go back to Grandma in the kitchen.";
                case Beat.Window: return "Find the kitchen door again.";
                case Beat.Maze: return "Find a way back to Grandma.";
                case Beat.Lamp: return "Follow Grandma’s voice into the parlor.";
                case Beat.Search: return storyDemo.called?"Follow Grandma’s call.":"Look at Dad’s desk.";
                case Beat.Chase: return currentRoom==Room.Foyer?"Front door or back to Grandma?":
                    currentRoom==Room.Bedroom?"Cross the bedroom to the inner room.":
                    "Front door or Grandma?   ·   Photos "+storyDemo.photos+"/3";
                case Beat.Exit: return "Follow Grandma outside.";
                case Beat.Name: return "Write a name for the box.";
                case Beat.Garden: return "Walk to the garden bench.";
                case Beat.LastSong: return "Wind the music box.";
                case Beat.Goodbye: return "Walk home when you’re ready.";
                case Beat.Photograph: return "Lift the blue cloth.";
                case Beat.Sit: return "Show Dad the photograph.";
                case Beat.End: return "Sit with Dad.";
                default: return "Remember Me";
            }
        }

        void BeginStoryKitchen()
        {
            chapter = Chapter.Ingredients;
            storyDemo.step = Beat.Lids;
            ConfigureStoryRoom();
            Say("Grandma", Expression.Warm, new[] {"Flour, butter, sugar. Three pairs under these lids. You look and I’ll get the spoon.",
                "Leave the blue tape on the sugar tin. Your dad tied that knot and I’ve never managed to undo it."});
        }

        Target Spot(int x, int y, string label, Action use) => new Target(x,y,label,use,Reach.Spot);
        Target LowerDoor(string label, Action use) => new Target(576,790,label,use,Reach.Threshold);
        Target FrontDoor(float x,string label, Action use) =>
            new Target(x,catalog.rooms[(int)currentRoom].top+17,label,use,Reach.DoorEnd);
        SpriteRenderer FatherFigure(string name,Vector2 feet,float height)
        {
            var renderer=RoomProp(name,"FatherV3",feet,height,height);
            float scale=renderer.transform.localScale.y;
            renderer.transform.localScale=new Vector3(scale,scale,1);
            return renderer;
        }
        void Travel(Room room, int x, int y) => Enter(room,new Vector2(x,y));

        void ConfigureStoryRoom()
        {
            if (!InNewStory) return;
            if (storyDadFaces == null) storyDadFaces = Act1Game.LoadDadExpressions();
            if (!dadInRoom)
            {
                dadInRoom = FatherFigure("Dad by the chair",new Vector2(665,486),120);
                FatherGait.Attach(dadInRoom);
                deskNotes = RoomProp("Paper from the desk", "NotesV3", new Vector2(490,404), 77,47);
                storyChair = RoomProp("Dad's chair", "ChairV3", new Vector2(674,484), 105,112);
                draftScraps = new SpriteRenderer[3];
                for (int i=0;i<3;i++)
                {
                    var feet=new Vector2(543+i*23,462+(i%2)*16);
                    draftScraps[i]=Prop("Discarded draft "+(i+1),deskNotes.sprite,feet,14+i*2,11+i);
                    draftScraps[i].transform.rotation=Quaternion.Euler(0,0,-26+i*37);
                }
                studyDesk = Prop("Dad's writing desk", studyDeskArt,new Vector2(481,399),186,115);
                studyRug = Prop("Worn study rug",studyRugArt,new Vector2(586,528),317,143);
                studyRug.sortingOrder=1;
                notebook = Prop("Dad's pocket notebook",deskBookArt,new Vector2(452,312),48,30);
                notebook.sortingOrder=studyDesk.sortingOrder+1;
                deskNotes.transform.position=World(new Vector2(507,321));
                deskNotes.sortingOrder=studyDesk.sortingOrder+2;
                photoOnShelf=RoomProp("Grace's kitchen snapshot","Photograph",new Vector2(281,327),46,34);
                boxOnTable=RoomProp("Grandma's music box","Parcel",new Vector2(860,521),54,41);
                waitingBox = RoomProp("The empty wooden box", "Parcel", new Vector2(743,366), 58,45);
            }
            nearby = null;
            var list = new List<Target>();
            var step = storyDemo.step;
            grandmaTarget = null;
            if (currentRoom == Room.Kitchen)
            {
                list.Add(Spot(351,555,"Grandma's covered tins",()=>{if(step==Beat.Lids) OpenLids(); else if(step==Beat.Cooperate) KitchenChoice(); else Say("Grace",new[]{"Dad gets the piece with the sugar star."});}));
                list.Add(new Target(520,339,"Family photograph",FamilyPhoto));
                list.Add(new Target(975,339,"Old baking tray",()=>Say("Grandma",Expression.Warm,new[]{"Feel that dent? Your dad dropped it on his fourth birthday. We still got twelve biscuits out of it."})));
                list.Add(new Target(585,339,"Blue ribbon on the sugar",()=>{storyDemo.ribbon=true;Say("Grandma",Expression.Warm,new[]{"I can find the sugar from across the room. He let me pick the colour."});}));
                list.Add(new Target(761,339,"One-step picture cards",()=>{storyDemo.cardsSeen=true;Say("Grace",new[]{"One picture on each card. A spoon. A stamp. Then a tray.","Dad draws the stars with six points. Mine have five."});}));
                list.Add(grandmaTarget=new Target(625,397,"Talk to Grandma",()=>{if(step==Beat.Cooperate) KitchenChoice(); else Say("Grandma",Expression.Warm,new[]{"Burnt the first tray at the school fête talking to the milkman.","We called those the grown-ups’ biscuits."});},Reach.Character));
                list.Add(LowerDoor("Kitchen doorway",()=>{
                    if(step!=Beat.Cookies){Say("Grace",new[]{"I promised to help Grandma finish the cake."});return;}
                    storyDemo.step=Beat.ToStudy;Travel(Room.Hall,576,765);Play("RM_DoorCreak",.25f);
                    Say("Grace",Expression.Quiet,new[]{"Kitchen at my back. Dad’s door by the clock. I could do this with my eyes shut."});
                }));
            }
            else if(step==Beat.ToStudy)
            {
                list.Add(FrontDoor(317,"Dad’s study by the clock",()=>{
                    storyDemo.step=Beat.GiveCake;Travel(Room.Study,576,765);
                }));
                list.Add(LowerDoor("Back to Grandma",()=>{
                    storyDemo.step=Beat.Cookies;Travel(Room.Kitchen,576,620);
                }));
            }
            else if(step==Beat.GiveCake || step==Beat.ReturnFromDad)
            {
                if(step==Beat.GiveCake) list.Add(Spot(581,453,"Give Dad the cake",HandDadTheCake));
                else list.Add(LowerDoor("Return to the kitchen",LeaveDadAtHisDesk));
                list.Add(Spot(490,433,"Unfold Dad's notes",()=>{
                    storyDemo.noteRead=true;
                    Say("Dad",Expression.Quiet,new[]{"Yesterday I wrote everything on one sheet. Mum asked where to start. Today we drew one picture on each card."});
                }));
            }
            else if(step==Beat.Window)
                list.Add(LowerDoor("Try the kitchen door",()=>{
                    Say("Grace",Expression.Concern,new[]{"Here’s the mark from the tray. This was the kitchen door.","Grandma? Keep talking. I can hear you."},()=>{
                        storyDemo.step=Beat.Maze;Enter(Room.Compass);
                    });
                }));
            else if(step==Beat.Maze)
                list.Add(new Target(passageExit.x,passageExit.y,"Follow the light under the door",LeavePassageMaze,Reach.DoorEnd));
            else if(step==Beat.Lamp)
                list.Add(FrontDoor(576,"Follow Grandma into the parlor",()=>StartChase(Room.Parlor)));
            else if(step==Beat.Chase || step==Beat.Exit) ChaseTargets(list);
            else if (currentRoom == Room.Garden)
            {
                if (step != Beat.Goodbye)
                    list.Add(Spot(GardenBenchSpot.x, GardenBenchSpot.y, "Sit on the bench", GardenBench));
                else
                {
                    list.Add(Spot(GardenBenchSpot.x, GardenBenchSpot.y, "Look back at Grandma", LookBackFromGarden));
                    list.Add(Spot(GardenGateSpot.x, GardenGateSpot.y, "Garden gate", GardenGate));
                }
            }
            else if (step==Beat.Photograph)
                list.Add(new Target(411,487,"Take the kitchen photograph",TakeEndPhoto,Reach.Object));
            else if (step==Beat.Sit)
                list.Add(Spot(349,609,"Sit beside Dad",SitWithDad));
            else if (step==Beat.End)
                list.Add(Spot(352,609,"Care and resources",EndCard));
            targets=list.ToArray();

            string phase=currentRoom==Room.Kitchen?"kitchen":step==Beat.ToStudy || step==Beat.GiveCake || step==Beat.ReturnFromDad?"cake_delivery":step==Beat.Window || step==Beat.Maze || step==Beat.Lamp?"maze":
                currentRoom==Room.Garden?"garden":step==Beat.Sit || step==Beat.End || step==Beat.Photograph?"epilogue":"chase";
            Story41Log.Phase(phase);
            bool withGrandma=currentRoom==Room.Kitchen || (currentRoom==Room.DeepRoom && step!=Beat.Lamp);
            grandma.View.gameObject.SetActive(withGrandma);
            grandma.Renderer.enabled=grandmaShadow.enabled=withGrandma;
            grandmaFeet.enabled=withGrandma;
            if(currentRoom==Room.DeepRoom) PutGrandma(step==Beat.Exit?495:581,429);
            bool dadAtDesk=step==Beat.GiveCake || step==Beat.ReturnFromDad;
            dadInRoom.enabled=dadAtDesk || step==Beat.Sit || step==Beat.End || step==Beat.Exit;
            if(dadAtDesk){
                dadInRoom.transform.position=World(new Vector2(571,430));
                dadInRoom.sortingOrder=ActorView.Depth(dadInRoom.transform.position.y);
            }
            storyChair.enabled=currentRoom==Room.Study;
            foreach(var scrap in draftScraps) scrap.enabled=currentRoom==Room.Study;
            deskNotes.enabled=studyDesk.enabled=studyRug.enabled=notebook.enabled=currentRoom==Room.Study;
            photoOnShelf.enabled=boxOnTable.enabled=waitingBox.enabled=false;
            if(step==Beat.Sit || step==Beat.End)SeatDad();
            hud.Picture(null);
            ConfigureChaseProps();
            dadInRoom.GetComponent<FatherGait>().ResetPosition();
            if (currentRoom==Room.Study)
            {
                if(obstacles.transform.Find("Writing desk")==null){ AddWall(new Rect(408,353,145,37)).name="Writing desk";
                AddWall(new Rect(635,455,80,18)); }
            }
            Physics2D.SyncTransforms();
        }

        Sprite StoryPlate(string name)
        {
            var tex=LoadTexture(name);
            return InventorySprite(tex,new Rect(0,0,tex.width,tex.height));
        }
        void PutGrandma(int x,int y)
        {
            grandma.Feet=new Vector2(x,y); grandma.View.transform.position=World(grandma.Feet);
            grandma.View.Look(Vector2.down);
        }
        bool IsStoryGuide(Target t)
        {
            if (storyDemo.step==Beat.Lids) return t.Label=="Grandma's covered tins";
            if (storyDemo.step==Beat.Cookies) return t.Kind==Reach.Threshold;
            if (storyDemo.step==Beat.ToStudy) return t.Label=="Dad’s study by the clock";
            if (storyDemo.step==Beat.GiveCake) return t.Label=="Give Dad the cake";
            if (storyDemo.step==Beat.ReturnFromDad) return t.Label=="Return to the kitchen";
            if (storyDemo.step==Beat.Goodbye) return t.Label=="Garden gate";
            if (currentRoom==Room.Garden) return t.Label=="Sit on the bench";
            if(storyDemo.step==Beat.Cooperate) return t==grandmaTarget;
            if(storyDemo.step==Beat.Maze || storyDemo.step==Beat.Chase) return false;
            return true;
        }
        void DrawStoryProps()
        {
            if (!InNewStory) return;
            PaintPassageLight();
            if (storyDemo.step==Beat.Chase) roomMaterial.SetFloat("_Decay",(.63f-.08f*storyDemo.photos)*(1-reunionFocus));
            if (!revealingDad && reunionFocus>0) reunionFocus=Mathf.MoveTowards(reunionFocus,0,Time.deltaTime/.85f);
            if (storyDemo.step==Beat.Search) roomMaterial.SetFloat("_Decay",.24f);
        }

        Sprite cakeIcon;
        Sprite CakeIcon()
        {
            if(cakeIcon) return cakeIcon;
            var target=RenderTexture.GetTemporary(128,96,0,RenderTextureFormat.ARGB32);
            var previous=RenderTexture.active;
            try{
                RenderTexture.active=target;GL.Clear(false,true,Color.clear);
                plateMaterial.SetFloat("_Cake",1);
                Graphics.Blit(Texture2D.whiteTexture,target,plateMaterial);
                var image=new Texture2D(128,96,TextureFormat.RGBA32,false);
                image.ReadPixels(new Rect(0,0,128,96),0,0);image.Apply();
                cakeIcon=Sprite.Create(image,new Rect(0,0,128,96),new Vector2(.5f,.5f));
            }finally{RenderTexture.active=previous;RenderTexture.ReleaseTemporary(target);}
            return cakeIcon;
        }
        float cakePass;
        bool CarryingCake => !storyDemo.cakeDelivered && (storyDemo.step==Beat.Cookies || storyDemo.step==Beat.ToStudy || storyDemo.step==Beat.GiveCake);

        void HandDadTheCake()
        {
            grace.View.Look(World(new Vector2(571,430)-grace.Feet));
            Say("Grace",Expression.Warm,new[]{"We saved you the corner with the star. Grandma did that bit."},()=>
                PauseBeat(1.25f,()=>{
                    storyDemo.cakeDelivered=true; cakePass=0;
                    storyDemo.step=Beat.ReturnFromDad;ConfigureStoryRoom();
                    Say("Dad",Expression.Warm,new[]{"Oh, that wonky star. She put it on every birthday cake I had. Thank you, Gracie."},()=>
                    Say("Grace",Expression.Warm,new[]{"I’ll tell her you remembered. She’s in the kitchen."}));
                },t=>cakePass=Mathf.SmoothStep(0,1,t)));
        }

        void LeaveDadAtHisDesk()
        {
            storyDemo.step=Beat.Window;Travel(Room.Hall,317,390);
            RingFromRight();
            Say("Grandma",Expression.Concern,new[]{"Grace? I set your plate down. Was the kitchen through here, love?"},()=>
            Say("Grace",Expression.Concern,new[]{"I’m by the clock again. The door was straight across from here."}));
        }

        void WriteName()
        {
            Say("Grandma",Expression.Quiet,new[]{"I want your name on it, pet. Would you write it down here for me?"},() =>
            Required("Grandma slides a slip of paper across the lid.",new[]{"Write Grace on the paper"},_ => {
                Say("Grace",Expression.Warm,new[]{"G, then r. My G always leans to one side."},() => {
                    Say("Grandma",Expression.Reflective,new[]{"Good. Leave the paper there so I can see."},() => CopyName());
                });
            }));
        }
        void CopyName()
        {
            TraceName(() => {
                Say("Grace",Expression.Surprise,new[]{"That tipped-over G. Dad handed me this box at the funeral.",
                    "I thought I'd never seen her write it. But I was holding down the paper."},() => {
                    storyDemo.copied=true;
                    gardenBox.enabled = false;
                    Say("Grandma",Expression.Warm,new[]{"Then it got where it was going, didn’t it?"},()=>{storyDemo.step=Beat.LastSong;CollarBeat();});
                });
            });
        }

        void GardenBench()
        {
            SetGardenSeating(true);
            if(storyDemo.step==Beat.Name){WriteName();return;}
            if(storyDemo.step==Beat.LastSong){OfferLastSong();return;}
            storyDemo.packed=true;storyDemo.step=Beat.Name;
            Say("Grandma",Expression.Warm,new[]{"The three photographs go under the blue cloth. The music box goes in the corner. Can you fit the star stamp on top?","There. I’d like you to keep them."},WriteName);
        }
        void CollarBeat()
        {
            if(!gardenClose) {
                var tex=LoadTexture("CollarV3"); gardenClose=InventorySprite(tex,new Rect(0,0,tex.width,tex.height));
            }
            hud.Picture(gardenClose);

            Say("Grandma",Expression.Warm,new[]{"Hold still. Your collar's tucked in again."},() =>
            Required("Grandma smooths the fold with her thumb.",new[]{"Hold her hand","Lean against her"},i =>
            Say("Grace",Expression.Quiet,new[]{i==0?"Her hand feels cool. I cover it with both of mine.":"Her cardigan scratches my cheek a little. I stay there."},() => {
                PlayPhrase(false);
                Say("Dad",Expression.Quiet,new[]{"Gracie? Are you upstairs?"},() =>
                Say("Grace",Expression.Concern,new[]{"Grandma, can we hear it one more time?"},() =>
                Say("Grandma",Expression.Warm,new[]{"You wind it, then. All the way this time."},() => {
                    storyDemo.step=Beat.LastSong; OfferLastSong();
                })));
            })));
        }
        void OfferLastSong()
        {
            Required("The brass key rests against your thumb.",new[]{"Open the music box"},_ => {
                PlayPhrase(true);
                PauseBeat(fullPhrase.length+.2f,() => {
                    storyDemo.songPlayed=true;storyDemo.step=Beat.Goodbye;
                     hud.Picture(null);
                     Travel(Room.Garden, GardenBenchSpot.x, GardenBenchSpot.y);
                    Say("Grandma",Expression.Quiet,new[]{"I'll sit here a little longer, pet. Go on. Your dad’s waiting."});
                },hud.EveningLight);
            });
        }
        void GardenGate()
        {
            if(storyDemo.step!=Beat.Goodbye){Say("Grace",new[]{"There's room for two on that bench."});return;}
            Offer("The gate is open.",new[]{"Look back","Stay a little","Walk home"},i => {
                if(i==0) LookBackFromGarden();
                if(i==1) { Say("Grace",Expression.Quiet,new[]{"A pear leaf lands by her shoe. I wait for the next one."},()=>hud.Picture(null));return; }
                if(i!=2) return;
                LeaveGarden();
            });
        }
        void TakeEndPhoto()
        {
            storyDemo.foundPhoto=true;hud.Picture(Plate41("Baking41"));
            Say("Grace",Expression.Reflective,new[]{"Under the stamp. Under the cloth. Here we are, flour right up to our elbows. I’ll show Dad."},() => {
                hud.Picture(null); storyDemo.step=Beat.Sit; Travel(Room.Parlor,577,594);
                SeatDad();
            });
        }
        void SeatDad()
        {
            dadInRoom.transform.position=World(new Vector2(286,566));
            dadInRoom.sortingOrder=ActorView.Depth(dadInRoom.transform.position.y);
        }
        void SitWithDad()
        {
            var opening = storyDemo.leftThroughPorch
                ? "Do you remember the crooked star she put on your cake?"
                : "Grandma saved you the biggest one.";
            var reply = storyDemo.leftThroughPorch
                ? "I remember. She let me lick the spoon."
                : "She always did.";
            Say("Grace",Expression.Warm,new[]{opening},() =>
            Say("Dad",Expression.Quiet,new[]{reply, "Come here, Gracie."},() => {
                var start=dadInRoom.transform.position;
                PauseBeat(.85f,() => Offer("Dad makes room.",new[]{"Sit beside him"},_ => {
                    motor.Place(World(new Vector2(322,579))); grace.Feet=new Vector2(322,579);
                    storyDemo.step=Beat.End; ConfigureStoryRoom();
                    if(!endPlate) endPlate=StoryPlate("TogetherV3");
                    hud.Picture(endPlate);
                    Say("Grace",Expression.Quiet,new[]{"We hold the photograph between us."},EndCard);
                }),t => dadInRoom.transform.position=start+new Vector3(.17f*Mathf.SmoothStep(0,1,t),0,0));
            }));
        }
        void AddStoryInventory(List<(string Name,Sprite Art)> items)
        {
            items.Add(("Grandma’s star stamp", Plate41("Stamp41")));
            if (storyDemo.step == Beat.Lids || storyDemo.step == Beat.Cooperate)
            {
                for (int i = 0; i < PantryNames.Length; i++)
                {
                    if ((storyDemo.matched & (1 << i)) == 0) continue;
                    var crop = PantryCrops[i];
                    var size = new Vector2(ingredientArtwork.width, ingredientArtwork.height);
                    items.Add((PantryNames[i], InventorySprite(ingredientArtwork,
                        new Rect(Vector2.Scale(crop.position, size), Vector2.Scale(crop.size, size)))));
                }
            }
            if (CarryingCake) items.Add(("Dad’s star cake", CakeIcon()));
            if (storyDemo.noteRead) items.Add(("Dad’s notes", Plate41("NotesV3")));
            for(int i=0;i<storyDemo.photos;i++) items.Add((PhotoTitles[i],Plate41(PhotoArt[i])));
            if(storyDemo.foundPhoto) items.Add(("Baking photograph",Plate41("Baking41")));
        }
        void PlayPhrase(bool whole)
        {
            if (!firstPhrase) firstPhrase=Resources.Load<AudioClip>("KitchenChapter/Audio/PhraseV3");
            if (!fullPhrase) fullPhrase=Resources.Load<AudioClip>("KitchenChapter/Audio/LullabyV3");
            sound.PlayOneShot(whole?fullPhrase:firstPhrase,.64f);
        }
    }
}
