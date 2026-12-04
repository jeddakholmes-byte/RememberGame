using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Rendering;


namespace RememberMe
{
    public sealed partial class KitchenPrototype
    {
        bool verifyingRoute;
        bool nativeRoute;
        string captureDirectory;
        Vector2 routeInput;
        bool routeConfirm, routeCancel, routeCrouch;
        bool capturingMazeMemory;

        void StartPlaythroughIfRequested()
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            if (Uri.TryCreate(Application.absoluteURL, UriKind.Absolute, out var page) &&
                (page.Query == "?remember-smoke=1" || page.Query == "?kitchen-check=1"))
                StartCoroutine(VerifyChapter());
#else
            string[] arguments = Environment.GetCommandLineArgs();
            nativeRoute = Array.IndexOf(arguments, "-kitchen-check") >= 0 || Array.IndexOf(arguments, "-remember-smoke") >= 0;
            int captureIndex = Array.IndexOf(arguments, "-kitchen-capture");
            if (nativeRoute && captureIndex >= 0 && captureIndex + 1 < arguments.Length)
            {
                captureDirectory = Path.GetFullPath(arguments[captureIndex + 1]);
                Directory.CreateDirectory(captureDirectory);
            }
            if (nativeRoute) StartCoroutine(VerifyChapter());
#endif
        }

        IEnumerator VerifyChapter()
        {
#if !UNITY_WEBGL || UNITY_EDITOR
            if (Array.IndexOf(Environment.GetCommandLineArgs(), "-spatial-check") >= 0) { yield return VerifySpatial59(); yield break; }
#endif
            Debug.Log("V63_BUILD: "+Application.version+" / Unity "+Application.unityVersion+" / "+Screen.width+"x"+Screen.height);
            verifyingRoute = true;
            if (nativeRoute) { QualitySettings.vSyncCount = 0; Application.targetFrameRate = 60; }
            float previousScale = Time.timeScale;
            Time.timeScale = Application.absoluteURL.EndsWith("#realtime", StringComparison.Ordinal) ? 1f : 2f;
            VerifySuppliedAudio57();
            try
            {
                yield return VerifyGame65();
                Debug.Log(CafeQaFlag("bakery-only") ? "V65_BAKERY_REGRESSION_PASS" : "KITCHEN_ROUTE_PASS");
            }
            finally
            {
                routeInput = Vector2.zero;
                Time.timeScale = previousScale;
                verifyingRoute = false;
            }
            if (nativeRoute) Application.Quit(0);
        }

        IEnumerator CaptureMazeMemory(string name, Sprite art)
        {
            if (!hud.ShowsPicture(art)) throw new InvalidOperationException("Missing maze illustration at " + name);
            capturingMazeMemory = true;
            try { yield return Capture(name); }
            finally { capturingMazeMemory = false; }
        }

        IEnumerator Capture(string name, bool sparse = false)
        {
            TickStoryAudio57();
            VerifySceneAudio57(name);
            if(storyDemo.songPlayed && storyDemo.step==Beat.Goodbye && !(music.Current && music.Current.name.StartsWith("relax-part", StringComparison.Ordinal)))
                throw new InvalidOperationException("The garden farewell cue was replaced after the last song.");
            if (string.IsNullOrEmpty(captureDirectory)) yield break;
            yield return new WaitForSeconds(.65f);
            var target = RenderTexture.GetTemporary(Screen.width, Screen.height, 24, RenderTextureFormat.ARGB32);
            var previous = RenderTexture.active;
            var image = new Texture2D(target.width, target.height, TextureFormat.RGB24, false);
            hud.PrepareCapture(view);
            yield return null;
            try
            {
                view.targetTexture=target; view.Render(); view.targetTexture=null;
                RenderTexture.active = target;
                image.ReadPixels(new Rect(0, 0, target.width, target.height), 0, 0);
                image.Apply();
                File.WriteAllBytes(Path.Combine(captureDirectory, name + ".png"), image.EncodeToPNG());
                int lit = 0, magenta = 0;
                for (int y = target.height / 16; y < target.height; y += target.height / 8)
                for (int x = target.width / 16; x < target.width; x += target.width / 8)
                {
                    var pixel = image.GetPixel(x, y);
                    if (pixel.maxColorComponent > .08f) lit++;
                    if (pixel.r > .9f && pixel.b > .9f && pixel.g < .1f) magenta++;
                }
                if (magenta > 3)
                    throw new InvalidOperationException("Shader error colour in Kitchen capture: " + name);
                if (lit < 4 && sparse)
                    lit = System.Array.FindAll(image.GetPixels32(), c => c.r > 120 && c.g > 100 && c.b > 70).Length;
                if (lit < 4)
                    throw new InvalidOperationException("Empty Kitchen capture: " + name);
            }
            finally
            {
                hud.FinishCapture();
                RenderTexture.active = previous;
                RenderTexture.ReleaseTemporary(target);
                Destroy(image);
            }
        }

        IEnumerator VerifyFadingPassages()
        {
            IEnumerator WalkToMarker(char marker)
            {
                Vector2 goal=PassagePoint(marker);
                var start=Vector2Int.FloorToInt(grace.Feet/PassageTile);
                var end=Vector2Int.FloorToInt(goal/PassageTile);
                var frontier=new Queue<Vector2Int>();
                var parent=new Dictionary<Vector2Int,Vector2Int>{{start,start}};
                frontier.Enqueue(start);
                var steps=new[]{Vector2Int.up,Vector2Int.right,Vector2Int.down,Vector2Int.left};
                while(frontier.Count>0 && !parent.ContainsKey(end)){
                    var cell=frontier.Dequeue();
                    foreach(var step in steps){
                        var next=cell+step;
                        if(parent.ContainsKey(next) || PassageSolid(PassageAt(next.x,next.y)))continue;
                        parent.Add(next,cell);frontier.Enqueue(next);
                    }
                }
                if(!parent.ContainsKey(end))throw new InvalidOperationException("Maze marker unreachable: "+marker);
                var trail=new Stack<Vector2Int>();
                for(var at=end;at!=start;at=parent[at])trail.Push(at);
                while(trail.Count>0){
                    var cell=trail.Pop();
                    yield return WalkTo(new Vector2(cell.x+.5f,cell.y+.5f)*PassageTile);
                }
                yield return null;
            }
            Debug.Log("MAZE_PLAY: leave the kitchen light");
            yield return new WaitForSecondsRealtime(1.4f);
            yield return WalkToMarker('a');
            if(storyDemo.wrongTotal!=1 || storyDemo.fadingWing!=1)throw new InvalidOperationException("Wrong branch entry did not warn before the dead end.");
            yield return WalkToMarker('A');
            if(storyDemo.fadingWing!=1)throw new InvalidOperationException("First false room did not react.");
            Debug.Log("MAZE_PLAY: the first room shudders");
            SaveChapter(); LoadChapter();
            if(storyDemo.fadingWing!=1 || !InPassages)throw new InvalidOperationException("A fading room lost its retreat on load.");
            yield return new WaitForSecondsRealtime(1.4f);
            yield return WalkToMarker('1');
            if(!PassageSolid('a') || storyDemo.fadingWing!=0)throw new InvalidOperationException("Backtracking did not seal the branch.");
            Vector2 closedPoint=PassagePoint('A');
            if(!Physics2D.OverlapPoint(World(closedPoint),1<<8))throw new InvalidOperationException("Sealed room still walkable.");
            Debug.Log("MAZE_PLAY: the runner on the main path");
            yield return WalkToMarker('B');
            if(storyDemo.fadingWing!=2)throw new InvalidOperationException("Second room did not react.");
            Debug.Log("MAZE_PLAY: a second false room");
            yield return new WaitForSecondsRealtime(1.5f);
            yield return WalkToMarker('2');
            if(!PassageSolid('b') || !storyDemo.assistedMaze)throw new InvalidOperationException("No second collapse.");
            Debug.Log("MAZE_PLAY: blue ribbon at the turn");
            SaveChapter();LoadChapter();
            if(!PassageSolid('a')||!PassageSolid('b'))throw new InvalidOperationException("Sealed branches reopened after load.");
            yield return WalkToMarker('3');
            Debug.Log("MAZE_PLAY: Dad's picture frame");
            yield return WalkToMarker('L');
            if(storyDemo.mazeMemories!=7)throw new InvalidOperationException("Missing a landmark from the walked route.");
            Debug.Log("MAZE_PLAY: found the real exit");
        }

        IEnumerator VerifyBakingSoundtrack()
        {
            yield return VerifyScoreLoop("BakingPart1", "BakingPart2", AudioTiming57.BakingRepeatFrom);
            Debug.Log("KITCHEN_BAKING_AUDIO_PASS");
        }

        IEnumerator VerifyMazeAutosave(int phase)
        {
            float deadline = Time.realtimeSinceStartup + 12;
            do
            {
                // Room transitions advance on a capped tick, even when browser frames are slow.
                if (transition <= 0 && CanExplore)
                {
                    var entry = GameSaveSlots.Read(GameSaveSlots.Auto);
                    var save = entry?.kitchen == true ? JsonUtility.FromJson<ChapterSave>(entry.data) : null;
                    if (save != null && save.story.step == Beat.Maze && save.story.houseMazePhase == phase)
                        yield break;
                }
                yield return null;
            } while (Time.realtimeSinceStartup < deadline);
            throw new InvalidOperationException($"The changed route was not autosaved in phase {phase}.");
        }

        IEnumerator VerifyScoreLoop(string introName, string loopName, float restart = 0)
        {
            AudioClip intro = Act1Game.LoadSoundtrack(introName);
            AudioClip loop = Act1Game.LoadSoundtrack(loopName);
            if (!intro || !loop || (music.Current != intro && music.Current != loop))
                throw new InvalidOperationException($"Music did not start with {introName}.");
            bool startedInIntro = music.Current == intro;
            float remaining = startedInIntro ? intro.length - music.PositionSeconds : 0;
            float began = Time.realtimeSinceStartup;
            float deadline = began + intro.length + 4;
            while (music.Current == intro && Time.realtimeSinceStartup < deadline) yield return null;
            if (music.Current != loop || (startedInIntro && music.PositionSeconds > .4f))
                throw new InvalidOperationException($"{loopName} did not start at its opening ({music.Current?.name}, {music.PositionSeconds:F2}s).");
            if(startedInIntro && Time.realtimeSinceStartup-began < remaining-.15f)
                throw new InvalidOperationException($"{introName} was cut short before its natural end.");
            if(startedInIntro)Debug.Log($"V58_COMPLETE_INTRO_PASS: {introName} length={intro.length:F3}s remaining={remaining:F3}s played={Time.realtimeSinceStartup-began:F3}s");
            float expectedPosition = restart + 2;
            deadline = Time.realtimeSinceStartup + Mathf.Max(0, expectedPosition - music.PositionSeconds) + 3;
            while (music.PositionSeconds < expectedPosition && Time.realtimeSinceStartup < deadline) yield return null;
            if (music.PositionSeconds < expectedPosition) throw new InvalidOperationException($"{loopName} did not advance.");
            deadline = Time.realtimeSinceStartup + loop.length + 4;
            while (music.PositionSeconds >= restart + .65f && Time.realtimeSinceStartup < deadline) yield return null;
            if (music.Current != loop || music.PositionSeconds > restart + .65f)
                throw new InvalidOperationException($"{loopName} did not repeat.");
            yield return VerifyOutputMix57(loopName);
            Debug.Log($"MUSIC_LOOP_PASS: {introName} → {loopName}");
        }

        IEnumerator WalkTo(Vector2 goal, Func<bool> interactionOpened = null)
        {
            const float limit = 12f;
            float deadline = Time.realtimeSinceStartup+limit;
            var fixedStep = new WaitForFixedUpdate();
            Vector2 CurrentFeet() => new Vector2(motor.Body.position.x, -motor.Body.position.y) * Ppu;
            while (Vector2.Distance(CurrentFeet(),goal)>5f && interactionOpened?.Invoke() != true)
            {
                if (Time.realtimeSinceStartup>deadline) {
                    Debug.Log("ROUTE_DIAG: waypoint="+FirstWaypoint(CurrentFeet(),goal)+" radius="+motor.Feet.bounds.extents.x*Ppu+" canMove="+motor.CanMove);
                    foreach(var c in Physics2D.OverlapCircleAll(World(goal),motor.Feet.bounds.extents.x+.02f,(1<<8)|(1<<9)))
                        Debug.Log("ROUTE_GOAL_SOLID: "+c.name+" "+c.bounds+" parent="+c.transform.parent?.name);
                    throw new InvalidOperationException("Route blocked in "+chapter+" / "+currentRoom+" at "+CurrentFeet()+" going to "+goal);
                }
                if (lines != null || WaitingForBeat)
                {
                    routeInput = Vector2.zero;
                    motor.SetInput(Vector2.zero, false, false);
                    routeConfirm = lines != null;
                    yield return null;
                    continue;
                }
                Vector2 waypoint = goal;
                if (!ClearSegment(CurrentFeet(),goal)) {
                    var nearSide=Vector2.MoveTowards(goal,CurrentFeet(),4.5f);
                    waypoint=ClearSegment(CurrentFeet(),nearSide)?nearSide:FirstWaypoint(CurrentFeet(),goal);
                }
                float end=Time.time+.12f;
                do {
                    // Physics can catch up through many ticks during one slow browser frame.
                    // Steer from the actual body each tick, rather than its render-frame cache.
                    var delta=waypoint-CurrentFeet();
                    routeInput=new Vector2(delta.x,-delta.y).normalized*Mathf.Clamp01(delta.magnitude/16f);
                    motor.SetInput(routeInput, false, false);
                    yield return fixedStep;
                } while (Time.time<end && Vector2.Distance(CurrentFeet(),waypoint)>5f);
            }
            routeInput=Vector2.zero;
            motor.SetInput(Vector2.zero, false, false);
            yield return new WaitForFixedUpdate();yield return null;
        }

        IEnumerator VerifyGardenApproach()
        {
            int previousRate = Application.targetFrameRate;
            int previousSync = QualitySettings.vSyncCount;
            try
            {
                QualitySettings.vSyncCount = 0;
                Application.targetFrameRate = 8;
                // Revisit the exact formerly stalled approach with multiple physics ticks per frame.
                var approach = new Vector2(1044.58f, 627.2f);
                if (!ClearSegment(approach, GardenGateSpot))
                    throw new InvalidOperationException("The garden gate approach is blocked by a collider.");
                yield return WalkTo(approach);
                yield return WalkTo(GardenGateSpot);
                if (Physics2D.OverlapCircle(motor.Body.position, motor.Feet.bounds.extents.x, 1 << 8))
                    throw new InvalidOperationException("The slow-frame garden approach crossed its boundary.");
            }
            finally
            {
                Application.targetFrameRate = previousRate;
                QualitySettings.vSyncCount = previousSync;
            }
            Debug.Log("GARDEN_SLOW_FRAME_APPROACH_PASS");
        }

        bool ClearSegment(Vector2 from,Vector2 to) => motor.CanSweep(World(from), World(to));

        Vector2 FirstWaypoint(Vector2 start,Vector2 goal)
        {
            const int step=20;
            var queue=new Queue<Vector2Int>(); var visited=new HashSet<Vector2Int>();
            var first=new Dictionary<Vector2Int,Vector2>();
            var origin=Vector2Int.RoundToInt(start/step);
            queue.Enqueue(origin);visited.Add(origin);
            while(queue.Count>0)
            {
                var node=queue.Dequeue();Vector2 point=node==origin?start:(Vector2)node*step;
                // WalkTo accepts a five-pixel arrival radius. A doorway mark can touch the
                // foot-circle boundary, so plan to its reachable near side within that radius.
                if(node!=origin && (ClearSegment(point,goal) ||
                    ClearSegment(point,Vector2.MoveTowards(goal,point,4))))return first[node];
                for(int x=-1;x<=1;x++)for(int y=-1;y<=1;y++)
                {
                    var next=node+new Vector2Int(x,y);Vector2 at=(Vector2)next*step;
                    if(at.x<110||at.x>1040||at.y<180||at.y>800||visited.Contains(next)||!ClearSegment(point,at))continue;
                    visited.Add(next);queue.Enqueue(next);
                    first[next]=node==origin?at:first[node];
                }
            }
            return start;
        }
    }
}
