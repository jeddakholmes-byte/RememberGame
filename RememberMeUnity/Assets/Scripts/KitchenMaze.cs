using System;
using UnityEngine;
using Expression = RememberMe.Act1Game.Expression;

namespace RememberMe
{
    public sealed partial class KitchenPrototype
    {
        const int PassageTile = 118;
        string[] passages;
        bool expandedPassages65;
        Texture2D passageGrid;
        Material passagePaint;
        Vector2 passageStart, passageExit;
        float passageAlarm, pendingFade;
        int mazeFootCell = -1;
        Vector2[] passageSounds;
        float nextPassageNote, corridorBreath, lastKnock;
        bool InPassages => currentRoom == Room.Compass && storyDemo.step == Beat.Maze;

        Vector2[,] echoDirection;
        float listening;

        // Sound travels around corners along the connected floor, including a way back out of a false room.
        void BuildEchoDirections()
        {
            int w=passages[0].Length,h=passages.Length;
            echoDirection=new Vector2[w,h];
            var visited=new bool[w,h];
            var queue=new System.Collections.Generic.Queue<Vector2Int>();
            var exit=Vector2Int.FloorToInt((storyDemo.memoryMaze65 ? MazeDestination65() : passageExit)/PassageTile);
            queue.Enqueue(exit);
            visited[exit.x,exit.y]=true;
            var directions=new[]{Vector2Int.left,Vector2Int.right,Vector2Int.up,Vector2Int.down};
            while(queue.Count>0){
                var cell=queue.Dequeue();
                foreach(var direction in directions){
                    var next=cell+direction;
                    if(PassageSolid(PassageAt(next.x,next.y)) || visited[next.x,next.y])continue;
                    visited[next.x,next.y]=true;
                    echoDirection[next.x,next.y]=-direction;
                    queue.Enqueue(next);
                }
            }
        }

        void ReadPassages()
        {
            if (passages != null && expandedPassages65 == storyDemo.memoryMaze65) return;
            if (passageGrid) Destroy(passageGrid);
            if (passagePaint) Destroy(passagePaint);
            expandedPassages65 = storyDemo.memoryMaze65;
            string layout = expandedPassages65 ? "RememberingPassages65" : "FadingPassages";
            passages = Resources.Load<TextAsset>("KitchenChapter/Data/" + layout).text.Trim().Replace("\r", "").Split('\n');
            passageStart = PassagePoint('S');
            passageExit = PassagePoint('L')+Vector2.up*(PassageTile*.5f-17); // terminal wall is south in map coordinates
            passageGrid = new Texture2D(passages[0].Length, passages.Length, TextureFormat.RGBA32, false, true);
            passageGrid.filterMode = FilterMode.Point;
            passageGrid.wrapMode = TextureWrapMode.Clamp;
            passagePaint = new Material(Resources.Load<Shader>("KitchenChapter/Art/FadingPassages"));
            passagePaint.SetTexture("_Layout", passageGrid);
            var guide = Resources.Load<Sprite>("Story/GuideButterfly");
            if (guide) passagePaint.SetTexture("_GuideWing", guide.texture);
            passagePaint.SetVector("_Board", new Vector4(passages[0].Length, passages.Length, 0, 0));
        }

        Vector2 PassagePoint(char marker)
        {
            for (int y=0; y<passages.Length; y++)
            {
                int x = passages[y].IndexOf(marker);
                if (x >= 0) return new Vector2(x+.5f,y+.5f)*PassageTile;
            }
            throw new InvalidOperationException("Missing passage marker " + marker);
        }

        char PassageAt(int x,int y) => x<0 || x>=passages[0].Length || y<0 || y>=passages.Length ? '#' : passages[y][x];
        static int PassageWing(char tile)
        {
            char c = char.ToLowerInvariant(tile);
            return c>='a' && c<='e' ? c-'a'+1 : 0;
        }
        bool PassageSolid(char tile)
        {
            int id = PassageWing(tile);
            return tile=='#' || (id!=0 && (storyDemo.sealedWings & (1 << (id-1)))!=0);
        }

        void EnterPassages(Vector2? savedFeet)
        {
            ReadPassages();
            passageSounds = expandedPassages65 && storyDemo.expandedCareMaze71 ?
                new[]{PassagePoint('1'), PassagePoint('4'), PassagePoint('2'), PassagePoint('5'), PassagePoint('3'), PassagePoint('6'), passageExit} :
                new[]{PassagePoint('1'),PassagePoint('2'),PassagePoint('3'),passageExit};
            Vector2 feet = savedFeet ?? passageStart;
            int x = Mathf.FloorToInt(feet.x/PassageTile), y = Mathf.FloorToInt(feet.y/PassageTile);
            if (!storyDemo.newPassages || PassageSolid(PassageAt(x,y))) feet = passageStart;
            storyDemo.newPassages = true;
            grace.Feet = feet;
            mazeFootCell = -1;
            nextPassageNote=Time.time+2;
            lastPassageShake=Vector2.zero;
            passageAlarm = corridorBreath = 0;
            passagePaint.SetFloat("_Collapse", 0);
            passagePaint.SetFloat("_Remembering", expandedPassages65 ? 1 : 0);
            passagePaint.SetTexture("_RibbonTrace", LoadTexture("MomRibbon67"));
            passagePaint.SetTexture("_FamilyPrint", LoadTexture(MemoryPhotos.Names[1]));
            lastKnock = Time.time;
            pendingFade = storyDemo.fadingWing>0 ? 1 : 0;
            RefreshPassageGrid();
            BuildEchoDirections();
            listening=mazeListenUntil66=0;
            passagePaint.SetVector("_Echo",Vector4.zero);
            mazeMapPosition66 = new Vector2Int(-1,-1);
            backdrop.sharedMaterial = passagePaint;
            var art = backdrop.sprite.texture;
            backdrop.transform.position = World(new Vector2(0,passages.Length*PassageTile));
            backdrop.transform.localScale = new Vector3(passages[0].Length*PassageTile/(float)art.width, passages.Length*PassageTile/(float)art.height,1);
            PaintPassageLight();
        }

        void RefreshPassageGrid()
        {
            int w = passages[0].Length;
            int next = expandedPassages65 ? NextMazeMemory() : -1;
            var pixels = new Color32[w*passages.Length];
            for (int y=0;y<passages.Length;y++)
            for (int x=0;x<w;x++)
            {
                char tile = passages[y][x];
                int wing = PassageWing(tile);
                int ornament = tile == 'L' ? 5 : tile == 'S' ? 4 :
                    expandedPassages65 && tile - '1' == next && next < MazeLandmarks.Length ?
                        (next < 3 ? next + 1 : 8 + next - 3) :
                    !expandedPassages65 && tile is >= '1' and <= '3' ? tile - '0' :
                    wing != 0 && char.IsUpper(tile) ? 5 + wing : 0;
                pixels[y*w+x]=new Color32((byte)(PassageSolid(tile)?0:255),(byte)ornament,(byte)wing,255);
            }
            passageGrid.SetPixels32(pixels);
            passageGrid.Apply(false,false);
        }

        void BuildPassageWalls()
        {
            for(int y=0;y<passages.Length;y++)
            {
                int start=-1;
                for(int x=0;x<=passages[0].Length;x++)
                {
                    bool solid=x<passages[0].Length && PassageSolid(passages[y][x]);
                    if(solid && start<0) start=x;
                    if(!solid && start>=0)
                    {
                        AddWall(new Rect(start*PassageTile,y*PassageTile,(x-start)*PassageTile,PassageTile));
                        start=-1;
                    }
                }
            }
        }

        void ExplorePassages()
        {
            float noise=motor.Running?1f:motor.Body.linearVelocity.sqrMagnitude>.03f && !motor.Crouched?.48f:0f;
            corridorBreath=Mathf.MoveTowards(corridorBreath,noise,Time.deltaTime*(noise>corridorBreath?.27f:.65f));
            if(Time.time-lastKnock>Mathf.Lerp(8,2.5f,corridorBreath)){
                lastKnock=Time.time;
                Play("RM_DoorCreak",.08f+.24f*corridorBreath);
            }
            passagePaint.SetFloat("_Breath",corridorBreath);
            Vector2 at = grace.Feet/PassageTile;
            if(storyDemo.fadingWing==0 && Time.time>=nextPassageNote){
                nextPassageNote=Time.time+(noise==0?2.4f:5f);
                foreach(Vector2 soundPoint in passageSounds){
                    Vector2 delta=soundPoint-grace.Feet;
                    if(delta.sqrMagnitude>2.4f*2.4f*PassageTile*PassageTile)continue;
                    if(Physics2D.Linecast(World(grace.Feet),World(soundPoint),1<<8))continue;
                    directional.panStereo=Mathf.Clamp(delta.x/(PassageTile*2),-.75f,.75f);
                    AudioPreferences.SetVolume(directional,.12f+.24f*(1-Mathf.Clamp01(delta.magnitude/(PassageTile*2.4f))));
                    directional.PlayOneShot(Resources.Load<AudioClip>("KitchenChapter/Audio/PhraseV3"));break;
                }
            }
            int x=Mathf.FloorToInt(at.x), y=Mathf.FloorToInt(at.y);
            bool still=motor.Body.linearVelocity.sqrMagnitude<.025f;
            listening=Mathf.MoveTowards(listening,still?1:0,Time.deltaTime*(still?.7f:2f));
            if (PassageSolid(PassageAt(x,y))) return;
            var toward=echoDirection[x,y];
            float signal = Time.unscaledTime < mazeListenUntil66 ? 1 : expandedPassages65 ? Mathf.Max(.72f, listening) : listening;
            // Only call the cemetery guide while the music box is audible. Its light
            // cannot reveal unexplored rooms or point through a closed passage.
            float remaining = mazeListenUntil66 - Time.unscaledTime;
            float guide = expandedPassages65 && toward != Vector2.zero
                ? Mathf.Clamp01(Mathf.Min(4 - remaining, remaining) * 4) : 0;
            var echo = new Vector2(x+.5f,y+.5f) + toward*.46f;
            // In a northbound passage the ordinary light sits behind Grace's head.
            // Keep the wings ahead of her silhouette, still within the next open cell.
            if (guide > 0) echo = Vector2.Lerp(echo, at + toward*(toward.y < 0 ? .92f : .63f),guide);
            passagePaint.SetVector("_Echo",new Vector4(echo.x,echo.y,signal,guide));
            if (expandedPassages65) MemoryMazeControls65(x, y, toward);
            char tile=PassageAt(x,y);
            int wing=PassageWing(tile);
            Vector2 center=new Vector2(x+.5f,y+.5f);
            // Wait until Grace’s foot collider has cleared the disappearing doorway.
            float clearance=motor.Feet.bounds.extents.x*Ppu/PassageTile+.025f;
            bool clearOfWing=wing==0 && !PassageSolid(tile);
            if(clearOfWing && storyDemo.fadingWing>0){
                for(int dy=-1;dy<=1;dy++)
                for(int dx=-1;dx<=1;dx++){
                    if(PassageWing(PassageAt(x+dx,y+dy))!=storyDemo.fadingWing)continue;
                    Vector2 nearest=new Vector2(Mathf.Clamp(at.x,x+dx,x+dx+1),Mathf.Clamp(at.y,y+dy,y+dy+1));
                    if((at-nearest).sqrMagnitude<clearance*clearance)clearOfWing=false;
                }
            }
            if (storyDemo.fadingWing>0 && clearOfWing)
            {
                storyDemo.sealedWings |= 1<<(storyDemo.fadingWing-1);
                storyDemo.fadingWing=0;
                pendingFade=0;
                RefreshPassageGrid(); BuildEchoDirections(); BuildObstacles(); Physics2D.SyncTransforms();
                mazeMapPosition66 = new Vector2Int(-1,-1);
                Play("RM_DoorCreak",.35f);
                passageAlarm=.72f;
                Notice(null,"The latch clicks behind you. There is only wallpaper where the door was.",3f);
            }
            if(wing!=0 && storyDemo.fadingWing==0)
            {
                storyDemo.fadingWing=wing;
                storyDemo.wrongTotal++;
                storyDemo.assistedMaze |= storyDemo.wrongTotal>=2;
                passageAlarm=1;pendingFade=.38f;
                Play("RM_StoryTap",.29f);
                Notice(null,"The floor shudders. The light is going out. Retrace your steps.",3.6f);
                return;
            }
            if ((at-center).sqrMagnitude>.46f*.46f) return;
            int index=y*passages[0].Length+x;
            if(mazeFootCell==index)return;
            mazeFootCell=index;
            if (expandedPassages65) { VisitMemoryTrace65(tile); return; }
            if(tile<'1'||tile>'3')return;
            int bit=1<<(tile-'1');
            if((storyDemo.mazeMemories & bit)!=0)return;
            storyDemo.mazeMemories|=bit;
            PlayPhrase(false);
            string[] lines={"A runner from Grandma’s dining room. The wood feels steady here.","The blue ribbon from her sugar tin. The tune returns.","Dad’s picture frame. Beyond it, one note keeps ringing."};
            string[] art = { "CareWater68", "MomRibbon67", "CareNight68" };
            ShowCareTrace68(art[tile - '1'], lines[tile - '1'], "legacy-" + tile);
        }

        void PaintPassageLight()
        {
            if(!InPassages || !passagePaint)return;
            if(CanExplore){
                passageAlarm=Mathf.MoveTowards(passageAlarm,0,Time.deltaTime/.95f);
                if(storyDemo.fadingWing>0)pendingFade=Mathf.MoveTowards(pendingFade,1,Time.deltaTime/1.3f);
            }
            Vector2 at=grace.Feet/PassageTile;
            passagePaint.SetVector("_Walker",new Vector4(at.x,at.y,passageAlarm,pendingFade));
            passagePaint.SetFloat("_FailWing",storyDemo.fadingWing);
        }

        void FitPassageView(bool snap,float ratio)
        {
            view.orthographicSize=RoomLayout59.ViewHalfHeight/Ppu;
            Vector2 center=World(grace.Feet+new Vector2(0,-31));
            Vector2 pos=snap?center:Vector2.SmoothDamp((Vector2)view.transform.position-lastPassageShake,center,ref cameraVelocity,.105f);
            float beat=1-passageAlarm;
            lastPassageShake=World(new Vector2(Mathf.Sin(beat*27)*7.5f,Mathf.Sin(beat*19)*4.5f)*passageAlarm*passageAlarm);
            view.transform.position=new Vector3(pos.x+lastPassageShake.x,pos.y+lastPassageShake.y,-10);
        }
        Vector2 lastPassageShake;
        void LeavePassageMaze()
        {
            PlayPhrase(false);
            storyDemo.step=Beat.Lamp; Travel(Room.DeepRoom,577,605);
            Say("Grace",Expression.Quiet,new[]{"That light used to fall across the kitchen floor. Now I can hear Grandma on the other side."});
        }
    }
}
