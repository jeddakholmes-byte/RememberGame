using System;
using System.Collections.Generic;
using UnityEngine;
using Expression = RememberMe.Act1Game.Expression;

namespace RememberMe
{
    public sealed partial class KitchenPrototype
    {
        enum Beat { Opening, Lids, Cookies, Window, Maze, Search, Name, Garden, LastSong, Goodbye, Photograph, Sit, End }
        [Serializable] sealed class StoryProgress
        {
            public Beat step;
            public int matched, crossing, finds;
            public bool checkedLock, packed, noteRead, lookedBack;
        }
        const int KeyFound = 1, BoxFound = 2, PhotoFound = 4, MusicFound = 8;
        StoryProgress storyDemo = new StoryProgress();
        bool InNewStory => storyDemo.step != Beat.Opening;
        bool StoryFollowing => storyDemo.step == Beat.Maze || storyDemo.step == Beat.Window;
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
                case Beat.Lids: return "Lift the lids at the worktable. Find four pairs.";
                case Beat.Cookies: return "Take the blue tray to the kitchen doorway.";
                case Beat.Window: return "Save Dad a cookie at the blue-curtained window.";
                case Beat.Maze: return "Listen at the four doors. Follow the little tune.   " + (storyDemo.crossing+1) + " / 3";
                case Beat.Search:
                    if (!storyDemo.checkedLock) return "Try the outside door at the foot of the hall.";
                    if ((storyDemo.finds & 15) != 15) return "Explore Dad's room and the parlor. Find the spare key and Grandma's keepsakes.";
                    return storyDemo.packed ? "Meet at the outside door." : "Pack the photograph and music box in Grandma's box in the parlor.";
                case Beat.Name: return "Write your name on the slip by the outside door.";
                case Beat.Garden: return "Sit beside Grandma on the garden bench.";
                case Beat.LastSong: return "Open the music box for one last tune.";
                case Beat.Goodbye: return "Take your time. The garden gate is on the left.";
                case Beat.Photograph: return "Take the kitchen photograph from the box on your bedside table.";
                case Beat.Sit: return "Go sit with Dad.";
                default: return "Remember Me";
            }
        }

        void BeginStoryKitchen()
        {
            chapter = Chapter.Ingredients;
            storyDemo.step = Beat.Lids;
            ConfigureStoryRoom();
            Say("Grandma", Expression.Warm, new[] {"Give those lids a lift, Gracie. We need two of everything.",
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
                list.Add(Spot(351,555,"Grandma's covered tins",() => { if (step == Beat.Lids) OpenLids(); else Say("Grandma",new[]{"All ready. You carry the tray; I'll get the door."}); }));
                list.Add(new Target(520,339,"Family photograph",FamilyPhoto));
                list.Add(new Target(975,339,"Listen to the music box",() => { PlayPhrase(false); MusicBox(); }));
                list.Add(new Target(585,339,"Dad's ribbon note",() => { storyDemo.noteRead=true; ReadDadNote(); }));
                list.Add(new Target(761,339,"Drawings on the refrigerator",() => Say("Grandma",Expression.Warm,new[]{"He drew a hen for the eggs. Looks more like a bicycle.", "I asked him to leave that one up."})));
                list.Add(grandmaTarget = new Target(625,397,"Talk to Grandma",() => Say("Grandma",Expression.Warm,new[]{
                    "I baked these for the school fête once. Burned the first tray talking to the milkman.",
                    "We called those ones the grown-ups' biscuits."}),Reach.Character));
                list.Add(new Target(576,781,"Kitchen doorway",() => {
                    if (step != Beat.Cookies) { Say("Grace",new[]{"I'll bring the cookies when they're ready."});return; }
                    storyDemo.step=Beat.Window; Travel(Room.Parlor,576,618);
                    Say("Grandma",Expression.Warm,new[]{"By the blue curtains, pet. He likes to watch for the school bus."});
                },Reach.Threshold));
            }
            else if (step == Beat.Window)
            {
                list.Add(Spot(756,401,"Set down the largest cookie",() => {
                    largestServed=true;
                    Say("Grandma",Expression.Warm,new[]{"Save that big one. Your dad will be in when school lets out."},() =>
                    Say("Grace",Expression.Reflective,new[]{"I almost tell her Dad drives me to school now.", "I turn the plate so the big one faces his chair."},() =>
                    Say("Grandma",Expression.Quiet,new[]{"Can you hear our song on the other side of the wall?"},() => {
                        storyDemo.step=Beat.Maze; Travel(Room.Compass,576,493); PlayPhrase(false);
                    })));
                }));
            }
            else if (step == Beat.Maze)
            {
                for (int i=0; i<Winds.Length; i++)
                {
                    int direction=i;
                    list.Add(Spot((int)Sills[i].x,(int)Sills[i].y,Winds[i]+" door",() => ListenAt(direction)));
                }
            }
            else if (step == Beat.Search || step == Beat.Name)
            {
                if (currentRoom == Room.Hall)
                {
                    list.Add(new Target(317,343,"Dad's room",() => Travel(Room.Study,570,570)));
                    list.Add(new Target(836,343,"Family parlor",() => Travel(Room.Parlor,576,585)));
                    list.Add(new Target(576,781,step==Beat.Name?"Paper by the outside door":"Outside door",OutsideDoor,Reach.Threshold));
                }
                else if (currentRoom == Room.Study)
                {
                    list.Add(Spot(490,433,"Unfold Dad's notes",ReadScraps));
                    list.Add(Spot(674,507,"Check the chair cushion",() => FindThing(KeyFound,"Grace","Something hard under the cushion. A spare key, with a little tag that says OUTSIDE.")));
                    list.Add(new Target(576,781,"Back to the hall",() => Travel(Room.Hall,318,405),Reach.Threshold));
                }
                else if (currentRoom == Room.Parlor)
                {
                    list.Add(Spot(741,410,"Grandma's box by the window",FindBox));
                    list.Add(Spot(305,414,"The kitchen photograph",() => FindThing(PhotoFound,"Grandma","There we are. Look at the flour on your nose. That one goes in.")));
                    list.Add(Spot(814,600,"Music box beside the chair",() => {
                        PlayPhrase(false); FindThing(MusicFound,"Grandma","I want you to have the tune as well. Here, wind it once before we put it away.");
                    }));
                    list.Add(new Target(576,781,"Back to the hall",() => Travel(Room.Hall,835,405),Reach.Threshold));
                }
            }
            else if (currentRoom == Room.Garden)
            {
                list.Add(Spot(770,580,"Sit on the bench",GardenBench));
                list.Add(Spot(245,544,"Garden gate",GardenGate));
            }
            else if (step==Beat.Photograph)
                list.Add(new Target(411,487,"Take the kitchen photograph",TakeEndPhoto,Reach.Object));
            else if (step==Beat.Sit)
                list.Add(Spot(660,520,"Sit beside Dad",SitWithDad));
            else if (step==Beat.End)
                list.Add(Spot(620,524,"Return to title",() => UnityEngine.SceneManagement.SceneManager.LoadScene("RememberMeAct1")));
            targets=list.ToArray();

            bool withGrandma=currentRoom==Room.Kitchen || step==Beat.Window || step==Beat.Maze ||
                (step==Beat.Search && currentRoom==Room.Parlor) || step==Beat.Name;
            grandma.View.gameObject.SetActive(withGrandma);
            grandma.Renderer.enabled=grandmaShadow.enabled=withGrandma;
            grandmaFeet.enabled=withGrandma && !StoryFollowing;
            if (currentRoom==Room.Parlor && step==Beat.Search) PutGrandma(695,421);
            if (currentRoom==Room.Compass) PutGrandma(530,505);
            if (step==Beat.Name) PutGrandma(570,685);
            dadInRoom.enabled=step==Beat.Sit || step==Beat.End;
            storyChair.enabled=currentRoom==Room.Study || step==Beat.Sit || step==Beat.End;
            foreach(var scrap in draftScraps) scrap.enabled=currentRoom==Room.Study;
            deskNotes.enabled=studyDesk.enabled=studyRug.enabled=notebook.enabled=currentRoom==Room.Study;
            photoOnShelf.enabled=currentRoom==Room.Parlor && step==Beat.Search && (storyDemo.finds & PhotoFound)==0;
            boxOnTable.enabled=currentRoom==Room.Parlor && step==Beat.Search && (storyDemo.finds & MusicFound)==0;
            waitingBox.enabled=currentRoom==Room.Parlor && step==Beat.Search;
            if(currentRoom==Room.Garden)
            {
                if(!gardenWave) gardenWave=StoryPlate("WaveV3");
                hud.Picture(gardenWave);
            }
            else hud.Picture(null);
            if (currentRoom==Room.Study)
            {
                AddWall(new Rect(408,353,145,37));
                AddWall(new Rect(635,455,80,18));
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
            return true;
        }
        void DrawStoryProps()
        {
            if (!InNewStory) return;
            if (storyDemo.step==Beat.Maze) roomMaterial.SetFloat("_Decay",.10f+.13f*storyDemo.crossing+Mathf.Min(.36f,doorFlicker*.18f));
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
                    doorFlicker=2f;
                    var start=view.transform.position;
                    PauseBeat(.75f,() => {
                        view.transform.rotation=Quaternion.identity;
                        Say("Grandma",Expression.Concern,new[]{"That shadow went right across the landing.", "Let's stand together and listen again."});
                    },t => {
                        view.transform.rotation=Quaternion.Euler(0,0,Mathf.Sin(t*6.28f)*2.5f);
                        memoryFade=.40f*Mathf.Sin(t*Mathf.PI);
                    });
                    return;
                }
                if (++storyDemo.crossing<ClearDoor.Length)
                {
                    Travel(Room.Compass,576,502);
                    Say("Grace",Expression.Quiet,new[]{storyDemo.crossing==1?"Her thumb taps the tune against my hand.":"This time I hear her humming before I hear the box."});
                }
                else DadInterlude();
            });
        }

        void DadInterlude()
        {
            storyDemo.step=Beat.Search;
            Travel(Room.Study,570,575);
            grace.View.gameObject.SetActive(false);
            dadInRoom.enabled=true; dadInRoom.transform.position=World(new Vector2(680,479));
            storyChair.enabled=deskNotes.enabled=true;
            Say("Dad",Expression.Grief,new[]{"I put the blue card up. I made tea. Why did I shout?"},() =>
            Say("Dad",Expression.Quiet,new[]{"Tomorrow: ask if she'd like company.", "That's a better start."},() =>
            {
                Vector2 from=new Vector2(680,479), to=new Vector2(576,698);
                Play("RM_StoryTap",.23f);
                PauseBeat(2.1f,() => {
                    Play("Key",.40f); dadInRoom.enabled=false;
                    grace.View.gameObject.SetActive(true);
                    Travel(Room.Hall,576,629);
                    Say("Grace",Expression.Quiet,new[]{"I hear the outside lock click. The doors inside are still open."});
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

        void FindThing(int bit,string who,string message)
        {
            bool newFind=(storyDemo.finds & bit)==0;
            storyDemo.finds |= bit;
            if(bit==PhotoFound) photoOnShelf.enabled=false;
            if(bit==MusicFound) boxOnTable.enabled=false;
            if(!newFind) { Say("Grace",Expression.Warm,new[]{"We have that with us."}); return; }
            Play("RM_Chime",.17f);
            Say(who,Expression.Reflective,new[]{message});
        }
        void ReadScraps()
        {
            storyDemo.noteRead=true;
            Say("Dad's notebook",new[]{"Tuesday. I kept asking her for the names in the picture. She turned it face down.",
                "Thursday. Mum asked to see the garden in the corner of the very same picture. We sat there for ages.",
                "Friday. Called my sister. She can come at six. Left enough soup for two."},() =>
                Say("Grace",Expression.Reflective,new[]{"He crossed out a whole page. On the back there's a drawing of Grandma's sugar tin."}));
        }
        void FindBox()
        {
            if ((storyDemo.finds & BoxFound)==0)
            { FindThing(BoxFound,"Grandma","There's my box. Could you hold the lid? I have two things to put inside.");return; }
            if(storyDemo.packed) { Say("Grandma",new[]{"All tucked in, pet."});return; }
            if((storyDemo.finds & (PhotoFound|MusicFound))!=(PhotoFound|MusicFound))
            { Say("Grandma",new[]{"The picture from the kitchen, and my music box. I'd like them to stay together."});return; }
            Offer("Grandma holds the box steady.",new[]{"Tuck in the photograph","Nestle the music box inside"},selection => {
                string detail=selection==0?"The music box holds the corner of the photograph flat.":"The photograph fits beside the little brass key.";
                storyDemo.packed=true;
                Say("Grandma",Expression.Warm,new[]{detail,"There. Just enough room."});
            });
        }
        void OutsideDoor()
        {
            if (storyDemo.step==Beat.Name){ WriteName();return; }
            bool first=!storyDemo.checkedLock;
            storyDemo.checkedLock=true;
            if((storyDemo.finds & KeyFound)==0)
            {
                Play("RM_StoryTap",.20f);
                Say("Grace",Expression.Concern,new[]{first?"The outside handle won't turn. We could look in Dad's room for a spare.":"We still need the spare key."},() =>
                Say("Grandma",Expression.Quiet,new[]{"While you look, I'd like to find a little box of mine. I last saw it in the parlor."}));return;
            }
            if(!storyDemo.packed){ Say("Grace",new[]{"I've got the key. Let's finish packing Grandma's box before we go."});return; }
            storyDemo.step=Beat.Name;
            ConfigureStoryRoom(); WriteName();
        }
        void WriteName()
        {
            Say("Grandma",Expression.Quiet,new[]{"I want your name on it, pet. Would you write it down here for me?"},() =>
            Offer("Grandma slides a slip of paper across the lid.",new[]{"Write Grace on the paper"},_ => {
                Say("Grace",Expression.Warm,new[]{"G, then r. My G always leans to one side."},() => {
                    Say("Grandma",Expression.Reflective,new[]{"Good. Leave the paper there so I can see."},() => CopyName());
                });
            }));
        }
        void CopyName()
        {
            BeginWriting();
            PauseBeat(2.5f,() => {
                EndWriting();
                Say("Grace",Expression.Surprise,new[]{"That tipped-over G. Dad handed me this box at the funeral.",
                    "I thought I'd never seen her write it. But I was holding down the paper."},() => {
                    Play("Key",.3f); storyDemo.step=Beat.Garden; Travel(Room.Garden,340,585); GardenChoices();
                });
            },UpdateWriting);
        }

        void GardenChoices()
        {
            hud.Picture(gardenWave);
            if (storyDemo.step==Beat.Goodbye) hud.EveningLight(1);
            if (storyDemo.step==Beat.Garden) Offer("Grandma pats the empty place on the bench.",new[]{"Sit down beside her"},_=>GardenBench());
            else if(storyDemo.step==Beat.LastSong) GardenBench();
            else GardenGate();
        }
        void GardenBench()
        {
            if(storyDemo.step==Beat.Goodbye){ LookBack();return; }
            if(!gardenClose) {
                var tex=LoadTexture("CollarV3"); gardenClose=InventorySprite(tex,new Rect(0,0,tex.width,tex.height));
            }
            hud.Picture(gardenClose);
            if(storyDemo.step==Beat.LastSong){ OfferLastSong();return; }
            Say("Grandma",Expression.Warm,new[]{"Hold still. Your collar's tucked in again."},() =>
            Offer("Grandma smooths the fold with her thumb.",new[]{"Hold her hand","Lean against her"},i =>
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
            Offer("The brass key rests against your thumb.",new[]{"Open the music box"},_ => {
                PlayPhrase(true);
                PauseBeat(fullPhrase.length+.2f,() => {
                    storyDemo.step=Beat.Goodbye;
                    hud.Picture(null); Travel(Room.Garden,570,585);
                    Say("Grandma",Expression.Quiet,new[]{"I'll sit here a little longer, pet."},GardenChoices);
                },hud.EveningLight);
            });
        }
        void LookBack()
        {
            storyDemo.lookedBack=true;
            if(!gardenWave) gardenWave=StoryPlate("WaveV3");
            hud.Picture(gardenWave);
            Say("Grace",Expression.Reflective,new[]{"She's sitting with her hands folded where the box used to be. I lift my hand. She lifts hers."},GardenChoices);
        }
        void GardenGate()
        {
            if(storyDemo.step!=Beat.Goodbye){Say("Grace",new[]{"There's room for two on that bench."});return;}
            Offer("The gate is open.",new[]{"Look back","Stay a little","Walk home"},i => {
                if(i==0) LookBack();
                if(i==1) { Say("Grace",Expression.Quiet,new[]{"A pear leaf lands by her shoe. I wait for the next one."},GardenChoices);return; }
                if(i!=2) return;
                storyDemo.step=Beat.Photograph; Travel(Room.Bedroom,574,588); PlayMusic("Rain");
                Say("Grace",Expression.Quiet,new[]{"I'm home. The little latch is cold."});
            });
        }
        void TakeEndPhoto()
        {
            showPhoto=true;
            Say("Grace",Expression.Reflective,new[]{"The cookie is right there in the corner. I'll show Dad."},() => {
                showPhoto=false; storyDemo.step=Beat.Sit; Travel(Room.Parlor,577,594);
                dadInRoom.transform.position=World(new Vector2(675,486));
            });
        }
        void SitWithDad()
        {
            Say("Grace",Expression.Warm,new[]{"Grandma saved you the biggest one."},() =>
            Say("Dad",Expression.Quiet,new[]{"She always did.", "Come here, Gracie."},() => {
                var start=dadInRoom.transform.position;
                PauseBeat(.85f,() => Offer("Dad makes room.",new[]{"Sit beside him"},_ => {
                    motor.Place(World(new Vector2(614,487))); grace.Feet=new Vector2(614,487);
                    storyDemo.step=Beat.End; ConfigureStoryRoom();
                    if(!endPlate) endPlate=StoryPlate("TogetherV3");
                    hud.Picture(endPlate);
                    Say("Grace",Expression.Quiet,new[]{"We hold the photograph between us."},() =>
                    Offer("Remember Me",new[]{"Stay with Dad","Return to title"},n=>{
                        if(n==1) UnityEngine.SceneManagement.SceneManager.LoadScene("RememberMeAct1");
                        else Offer("Remember Me",new[]{"Return to title"},_choice =>
                            UnityEngine.SceneManagement.SceneManager.LoadScene("RememberMeAct1"));
                    }));
                }),t => dadInRoom.transform.position=start+new Vector3(.17f*Mathf.SmoothStep(0,1,t),0,0));
            }));
        }
        void AddStoryInventory(List<(string Name,Sprite Art)> items)
        {
            if((storyDemo.finds&KeyFound)!=0) items.Add(("Tagged spare key",deskNotes.sprite));
            if((storyDemo.finds&BoxFound)!=0) items.Add(("Grandma's wooden box",waitingBox.sprite));
            if((storyDemo.finds&PhotoFound)!=0) items.Add(("Kitchen photograph",InventorySprite(photo,new Rect(0,0,photo.width,photo.height))));
            if((storyDemo.finds&MusicFound)!=0) items.Add(("Music box",keepsake.sprite));
        }
        void PlayPhrase(bool whole)
        {
            if (!firstPhrase) firstPhrase=Resources.Load<AudioClip>("KitchenChapter/Audio/PhraseV3");
            if (!fullPhrase) fullPhrase=Resources.Load<AudioClip>("KitchenChapter/Audio/LullabyV3");
            sound.PlayOneShot(whole?fullPhrase:firstPhrase,.64f);
        }
    }
}
