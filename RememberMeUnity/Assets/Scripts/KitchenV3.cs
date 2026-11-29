using System;
using System.Collections.Generic;
using UnityEngine;
using Expression = RememberMe.Act1Game.Expression;

namespace RememberMe
{
    public sealed partial class KitchenPrototype
    {
        enum Beat { Opening, Lids, Cookies, Window, Maze, Search, Name, Garden, LastSong, Goodbye, Photograph, Sit, End, Cooperate, Lamp, Chase, Exit }
        [Serializable] sealed class StoryProgress
        {
            public Beat step;
            public int matched, crossing, photos, touches, wrongHere, wrongTotal;
            public bool called, noteRead, lookedBack, ribbon, cardsSeen, assistedMaze, packed, copied, songPlayed, foundPhoto;
            public string firstChoice="";
        }

        StoryProgress storyDemo = new StoryProgress();
        bool InNewStory => storyDemo.step != Beat.Opening;
        bool StoryFollowing => false;
        static readonly string[] Winds = { "North", "East", "South", "West" };
        static readonly int[] ClearDoor = { 1, 0, 3 };
        static readonly Vector2[] Sills = { new Vector2(576,301), new Vector2(960,452), new Vector2(576,660), new Vector2(189,452) };
        Sprite[] storyDadFaces;
        [SerializeField] Sprite studyDeskArt, studyRugArt, deskBookArt;
        SpriteRenderer dadInRoom, deskNotes, storyChair, waitingBox, studyDesk, studyRug, notebook, photoOnShelf, boxOnTable;
        Sprite endPlate;
        SpriteRenderer[] draftScraps;
        Sprite gardenClose, gardenWave;
        AudioClip firstPhrase, fullPhrase;
        string StoryObjective()
        {
            switch (storyDemo.step)
            {
                case Beat.Lids: return "Find three pantry pairs.";
                case Beat.Cooperate: return "Stamp a star with Grandma.";
                case Beat.Cookies: return "Take Dad his cookie.";
                case Beat.Window: return "Check the kitchen door.";
                case Beat.Maze: return "Follow the tune   ·   " + (storyDemo.crossing+1) + " / 3";
                case Beat.Lamp: return "Open the lamplit door.";
                case Beat.Search: return storyDemo.called?"Follow Grandma’s call.":"Look at Dad’s desk.";
                case Beat.Chase: return "Find Grandma   ·   photos " + storyDemo.photos + " / 3";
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
        void Travel(Room room, int x, int y) => Enter(room,new Vector2(x,y));

        void ConfigureStoryRoom()
        {
            if (!InNewStory) return;
            if (storyDadFaces == null) storyDadFaces = Act1Game.LoadDadExpressions();
            if (!dadInRoom)
            {
                dadInRoom = RoomProp("Dad by the chair", "FatherV3", new Vector2(665,486), 69,120);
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
                list.Add(Spot(351,555,"Grandma's covered tins",()=>{if(step==Beat.Lids) OpenLids(); else if(step==Beat.Cooperate) KitchenChoice(); else Say("Grace",new[]{"The biggest one is for Dad."});}));
                list.Add(new Target(520,339,"Family photograph",FamilyPhoto));
                list.Add(new Target(975,339,"Old baking tray",()=>Say("Grandma",Expression.Warm,new[]{"Feel that dent? Your dad dropped it on his fourth birthday. We still got twelve biscuits out of it."})));
                list.Add(new Target(585,339,"Blue ribbon on the sugar",()=>{storyDemo.ribbon=true;Say("Grandma",Expression.Warm,new[]{"I can find the sugar from across the room. He let me pick the colour."});}));
                list.Add(new Target(761,339,"One-step picture cards",()=>{storyDemo.cardsSeen=true;Say("Grace",new[]{"One picture on each card. A spoon. A stamp. Then a tray.","Dad draws the stars with six points. Mine have five."});}));
                list.Add(grandmaTarget=new Target(625,397,"Talk to Grandma",()=>{if(step==Beat.Cooperate) KitchenChoice(); else Say("Grandma",Expression.Warm,new[]{"Burnt the first tray at the school fête talking to the milkman.","We called those the grown-ups’ biscuits."});},Reach.Character));
                list.Add(new Target(576,781,"Kitchen doorway",()=>{
                    if(step!=Beat.Cookies){Say("Grace",new[]{"I promised to help with the biscuits."});return;}
                    storyDemo.step=Beat.Window;Travel(Room.Compass,576,513);Play("RM_DoorCreak",.25f);
                },Reach.Threshold));
            }
            else if(step==Beat.Window)
                list.Add(Spot(576,660,"Look back into the kitchen",()=>{
                    Say("Grace",Expression.Concern,new[]{"Just white plaster. I could hear the tray a second ago.","Wait. That little tune. I know where I heard it."},()=>{
                        storyDemo.step=Beat.Maze;ConfigureStoryRoom();
                    });
                }));
            else if(step==Beat.Maze)
            {
                for(int i=0;i<Winds.Length;i++){int dir=i;list.Add(Spot((int)Sills[i].x,(int)Sills[i].y,Winds[i]+" door",()=>ListenAt(dir)));}
            }
            else if(step==Beat.Lamp) list.Add(Spot(580,402,"Open the lamplit door",DadInterlude));
            else if(step==Beat.Search)
            {
                list.Add(Spot(490,433,"Unfold Dad's notes",()=>{storyDemo.noteRead=true;Say("Grace",Expression.Reflective,new[]{"The first sheet has words right into the margins. The next one just has a drawing of the sugar tin.","Dad drew all those cards."},CallFromParlor);}));
                list.Add(Spot(595,440,"Roll of blue ribbon",()=>Say("Grace",Expression.Quiet,new[]{"The same blue. He’s cut three little pieces ready for tomorrow."},CallFromParlor)));
                if(storyDemo.called) list.Add(Spot(909,477,"Follow the call",()=>StartChase(Room.Parlor)));
            }
            else if(step==Beat.Chase || step==Beat.Exit) ChaseTargets(list);
            else if (currentRoom == Room.Garden)
            {
                list.Add(Spot(770,580,"Sit on the bench",GardenBench));
                list.Add(Spot(245,544,"Garden gate",GardenGate));
            }
            else if (step==Beat.Photograph)
                list.Add(new Target(411,487,"Take the kitchen photograph",TakeEndPhoto,Reach.Object));
            else if (step==Beat.Sit)
                list.Add(Spot(349,609,"Sit beside Dad",SitWithDad));
            else if (step==Beat.End)
                list.Add(Spot(352,609,"Care and resources",EndCard));
            targets=list.ToArray();

            string phase=currentRoom==Room.Kitchen?"kitchen":step==Beat.Window || step==Beat.Maze || step==Beat.Lamp?"maze":
                currentRoom==Room.Garden?"garden":step==Beat.Sit || step==Beat.End || step==Beat.Photograph?"epilogue":"chase";
            Story41Log.Phase(phase);
            bool withGrandma=currentRoom==Room.Kitchen || (currentRoom==Room.DeepRoom && step!=Beat.Lamp);
            grandma.View.gameObject.SetActive(withGrandma);
            grandma.Renderer.enabled=grandmaShadow.enabled=withGrandma;
            grandmaFeet.enabled=withGrandma;
            if(currentRoom==Room.DeepRoom) PutGrandma(581,429);
            if(currentRoom==Room.Garden) PutGrandma(799,560);
            dadInRoom.enabled=step==Beat.Sit || step==Beat.End || step==Beat.Exit;
            storyChair.enabled=currentRoom==Room.Study;
            foreach(var scrap in draftScraps) scrap.enabled=currentRoom==Room.Study;
            deskNotes.enabled=studyDesk.enabled=studyRug.enabled=notebook.enabled=currentRoom==Room.Study;
            photoOnShelf.enabled=boxOnTable.enabled=waitingBox.enabled=false;
            if(step==Beat.Sit || step==Beat.End)SeatDad();
            if(currentRoom==Room.Garden && !gardenWave) gardenWave=Plate41("WaveV3");
            hud.Picture(null);
            ConfigureChaseProps();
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
            if (storyDemo.step==Beat.Goodbye) return t.Label=="Garden gate";
            if (currentRoom==Room.Garden) return t.Label=="Sit on the bench";
            if(storyDemo.step==Beat.Maze || storyDemo.step==Beat.Chase || storyDemo.step==Beat.Cooperate) return false;
            return true;
        }
        void DrawStoryProps()
        {
            if (!InNewStory) return;
            if (storyDemo.step==Beat.Maze) roomMaterial.SetFloat("_Decay",.10f+.13f*storyDemo.crossing+Mathf.Min(.36f,doorFlicker*.18f));
            if (storyDemo.step==Beat.Chase) roomMaterial.SetFloat("_Decay",(.63f-.08f*storyDemo.photos)*(1-reunionFocus));
            if (!revealingDad && reunionFocus>0) reunionFocus=Mathf.MoveTowards(reunionFocus,0,Time.deltaTime/.85f);
            if (storyDemo.step==Beat.Search) roomMaterial.SetFloat("_Decay",.24f);
            if (storyDemo.step==Beat.Goodbye) roomMaterial.SetFloat("_Decay",.54f);
        }

        void ListenAt(int door)
        {
            bool clear = door==ClearDoor[storyDemo.crossing];
            if(clear) PlayPhrase(false); else Play("RM_StoryTap",.27f);
            string caption=clear ? "Four clear notes, with the little lift at the end." :
                door%2==0 ? "A hollow ticking. The last note never comes." : "A low tap behind the plaster. No tune.";
            Offer(Winds[door]+" · "+caption,new[]{"Go through","Listen elsewhere"},i => {
                if(i==1) return;
                if(!clear)
                {
                    storyDemo.wrongHere++;storyDemo.wrongTotal++;
                    storyDemo.assistedMaze |= storyDemo.wrongHere>=2;
                    doorFlicker=1.2f;Play("RM_Swell",.16f);
                    PauseBeat(1.2f,()=>{Travel(Room.Compass,576,502);memoryFade=0;
                        Say("Grace",Expression.Concern,new[]{storyDemo.wrongHere>=2?"There. The little lights keep time with the tune.":"That wasn’t the music. I can listen again."});
                    },t=>memoryFade=.35f*Mathf.Sin(t*Mathf.PI));
                    return;
                }
                storyDemo.wrongHere=0;
                if (++storyDemo.crossing<ClearDoor.Length)
                {
                    Travel(Room.Compass,576,502);
                    Say("Grace",Expression.Quiet,new[]{storyDemo.crossing==1?"Four notes. I can hum the last one.":"The tune’s clearer. Just one more door."});
                }
                else {storyDemo.step=Beat.Lamp;Travel(Room.DeepRoom,577,605);Say("Grace",Expression.Quiet,new[]{"A line of yellow under that door. Dad keeps his lamp on that late."});}
            });
        }

        void DadInterlude()
        {
            storyDemo.step=Beat.Search;
            Travel(Room.Study,570,575);
            Story41Log.Phase("dad_interlude");
            grace.View.gameObject.SetActive(false);
            dadInRoom.enabled=true; dadInRoom.transform.position=World(new Vector2(680,479));
            storyChair.enabled=deskNotes.enabled=true;
            Say("Dad",Expression.Grief,new[]{"Sorry, Mum. I raised my voice again."},() =>
            Say("Dad",Expression.Quiet,new[]{"One thing on a card. Ask first. Give her time.", "It was raining so hard that night. I was afraid she'd go outside alone."},() =>
            {
                Vector2 from=new Vector2(680,479), to=new Vector2(576,698);
                Play("RM_StoryTap",.23f);
                PauseBeat(2.1f,() => {
                    Play("Key",.40f); dadInRoom.enabled=false;
                    grace.View.gameObject.SetActive(true);
                    Travel(Room.Study,570,575);
                    Say("Grace",Expression.Quiet,new[]{"Dad? I've brought you something. His tea is cold."});
                },t => {
                    float drop=Mathf.Clamp01(t*3.7f);
                    var scrapPoint=Vector2.Lerp(new Vector2(655,444),new Vector2(589,462),drop);
                    scrapPoint.y-=27*Mathf.Sin(drop*Mathf.PI);
                    draftScraps[2].transform.position=World(scrapPoint);
                    draftScraps[2].transform.rotation=Quaternion.Euler(0,0,drop*130);
                    float walk=Mathf.SmoothStep(0,1,t);
                    dadInRoom.transform.position=World(Vector2.Lerp(from,to,walk)+new Vector2(0,2*Mathf.Sin(walk*33)));
                    deskNotes.transform.rotation=Quaternion.Euler(0,0,Mathf.Sin(t*Mathf.PI)*9);
                    memoryFade=Mathf.SmoothStep(0,.70f,Mathf.InverseLerp(.7f,1,t));
                    if(t>=.999f) memoryFade=0;
                });
            }));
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
                    Say("Grandma",Expression.Warm,new[]{"Then it got where it was going, didn’t it?"},()=>{storyDemo.step=Beat.LastSong;CollarBeat();});
                });
            });
        }

        void GardenBench()
        {
            if(storyDemo.step==Beat.Goodbye){LookBack();return;}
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
                    hud.Picture(null); Travel(Room.Garden,570,585);
                    Say("Grandma",Expression.Quiet,new[]{"I'll sit here a little longer, pet. Go on. Your dad’s waiting."});
                },hud.EveningLight);
            });
        }
        void LookBack()
        {
            storyDemo.lookedBack=true;
            if(!gardenWave) gardenWave=StoryPlate("WaveV3");
            hud.Picture(gardenWave);
            Say("Grace",Expression.Reflective,new[]{"She's sitting with her hands folded where the box used to be. I lift my hand. She lifts hers."},()=>hud.Picture(null));
        }
        void GardenGate()
        {
            if(storyDemo.step!=Beat.Goodbye){Say("Grace",new[]{"There's room for two on that bench."});return;}
            Offer("The gate is open.",new[]{"Look back","Stay a little","Walk home"},i => {
                if(i==0) LookBack();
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
            Say("Grace",Expression.Warm,new[]{"Grandma saved you the biggest one."},() =>
            Say("Dad",Expression.Quiet,new[]{"She always did.", "Come here, Gracie."},() => {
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
            if ((storyDemo.step == Beat.Cookies || storyDemo.step == Beat.Window || storyDemo.step == Beat.Maze ||
                storyDemo.step == Beat.Lamp || storyDemo.step == Beat.Search) && !storyDemo.called)
                items.Add(("Dad’s star biscuit", Plate41("Baking41")));
            if (storyDemo.noteRead) items.Add(("Dad’s notes", Plate41("NotesV3")));
            for(int i=0;i<storyDemo.photos;i++) items.Add((PhotoTitles[i],Plate41(PhotoArt[i])));
            if(storyDemo.foundPhoto && storyDemo.photos==0) items.Add(("Baking photograph",Plate41("Baking41")));
        }
        void PlayPhrase(bool whole)
        {
            if (!firstPhrase) firstPhrase=Resources.Load<AudioClip>("KitchenChapter/Audio/PhraseV3");
            if (!fullPhrase) fullPhrase=Resources.Load<AudioClip>("KitchenChapter/Audio/LullabyV3");
            sound.PlayOneShot(whole?fullPhrase:firstPhrase,.64f);
        }
    }
}
