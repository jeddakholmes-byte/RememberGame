using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace RememberMe
{
    public sealed partial class KitchenPrototype
    {
        static bool CafeQaFlag(string name)
        {
            return Array.IndexOf(Environment.GetCommandLineArgs(), "-" + name) >= 0 ||
                   Application.absoluteURL.Contains(name + "=1");
        }

        IEnumerator CafeQaRead()
        {
            float until = Time.realtimeSinceStartup + 40;
            while (lines != null || WaitingForBeat || bedroomArrival > 0)
            {
                if (Time.realtimeSinceStartup > until)
                    throw new InvalidOperationException("Dialogue did not release input in " + currentRoom);
                routeConfirm = lines != null;
                yield return null;
            }
            // A down edge can only act once during a frame.
            yield return null;
        }

        IEnumerator CafeQaSelect(int index)
        {
            if (choices == null || index < 0 || index >= choices.Length ||
                (choiceEnabled != null && !choiceEnabled(index)))
                throw new InvalidOperationException("Missing choice " + index + " in " + currentRoom +
                    " / " + string.Join(" | ", choices ?? Array.Empty<string>()));
            Debug.Log("V63_SELECT: " + choices[index]);
            yield return null;
            hud.HoverForVerification(index);
            routeConfirm = true;
            yield return null;
            yield return CafeQaRead();
        }

        IEnumerator CafeQaSelect(string label) =>
            CafeQaSelect(Array.FindIndex(choices ?? Array.Empty<string>(), s => s == label));

        IEnumerator CafeQaVisit(string label, Vector2? standing = null, bool readDialogue = true)
        {
            yield return null;
            var item = Array.Find(targets, t => t.Label == label && (t.Available == null || t.Available()));
            if (item == null)
                throw new InvalidOperationException("Missing " + label + " in " + currentRoom + " / " +
                    string.Join(" | ", Array.ConvertAll(targets, t => t.Label)));
            var goal = standing ?? item.Feet;
            if (!standing.HasValue && item.Kind == Reach.Fixture)
                goal.y = catalog.rooms[(int)currentRoom].top + motor.Feet.bounds.extents.x * Ppu + 10;
            if (!standing.HasValue && item.Kind == Reach.Character && item == grandmaTarget) goal = grandma.Feet;
            if (choices != null) throw new InvalidOperationException("Menu still open before " + label);
            Debug.Log("V63_VISIT: " + currentRoom + " / " + label + " / " + goal);
            yield return CafeQaApproach(item, goal);
            FindTarget();
            if (nearby == null || nearby.Label != label)
                throw new InvalidOperationException("Lost interaction prompt for " + label + " at " + grace.Feet);
            routeConfirm = true;
            yield return null;
            if (readDialogue) yield return CafeQaRead();
        }

        IEnumerator CafeQaGo(Room destination)
        {
            var from = currentRoom;
            yield return CafeQaVisit("Go to " + houseLabels[(int)destination]);
            if (currentRoom != destination)
                throw new InvalidOperationException("Door from " + from + " did not reach " + destination);
        }

        // Only input is supplied to the motor. The same collision sweeps, interaction
        // occlusion and nearest prompt as the player's E key determine progress.
        IEnumerator CafeQaApproach(Target item, Vector2 goal)
        {
            Vector2 BodyFeet() => new Vector2(motor.Body.position.x, -motor.Body.position.y) * Ppu;
            var rejected = new List<Vector2>();
            var obstacles = new List<Vector2>();
            bool ShowsPrompt()
            {
                if (!motor.CanMove) return false;
                FindTarget();
                return nearby != null && nearby.Label == item.Label;
            }
            bool Free(Vector2 a, Vector2 b)
            {
                if (!ClearSegment(a,b)) return false;
                foreach (var pin in obstacles)
                {
                    if ((pin-a).sqrMagnitude < 70) continue;
                    var ab=b-a;
                    float t=Mathf.Clamp01(Vector2.Dot(pin-a,ab) / Mathf.Max(ab.sqrMagnitude,.01f));
                    if ((a+t*ab-pin).sqrMagnitude<95) return false;
                }
                return true;
            }
            List<Vector2> Plan(Vector2 start)
            {
                var ends=new List<Vector2> {goal};
                for(int r=12;r<=72;r+=12)
                    for(int y=-1;y<=1;y++)
                        for(int x=-1;x<=1;x++)
                        {
                            if(x==0 && y==0)continue;
                            if(item.Kind==Reach.DoorEnd && (Mathf.Abs(x*r)>32 || Mathf.Abs(y*r)>24))continue;
                            ends.Add(goal+new Vector2(x,y).normalized*r);
                        }
                ends.RemoveAll(e=>rejected.Exists(v=>(v-e).sqrMagnitude<4));
                foreach(var end in ends)
                    if (Free(start,end)) return new List<Vector2>{end};
                const int cell=16;
                var origin=Vector2Int.RoundToInt(start/cell);
                var queue=new Queue<Vector2Int>();
                var parents=new Dictionary<Vector2Int,Vector2Int>();
                queue.Enqueue(origin);parents.Add(origin,origin);
                while(queue.Count>0)
                {
                    var cur=queue.Dequeue();
                    var at=cur==origin?start:(Vector2)cur*cell;
                    if(cur!=origin && (at-goal).sqrMagnitude<180*180)
                        foreach(var end in ends)
                            if(Free(at,end))
                            {
                                var path=new List<Vector2>{end};
                                for(var n=cur;n!=origin;n=parents[n])path.Add((Vector2)n*cell);
                                path.Reverse();
                                var smooth=new List<Vector2>();
                                var pos=start;
                                for(int i=0;i<path.Count;)
                                {
                                    int j=path.Count-1;
                                    while(j>i && !Free(pos,path[j]))j--;
                                    smooth.Add(path[j]);pos=path[j];i=j+1;
                                }
                                return smooth;
                            }
                    for(int y=-1;y<=1;y++)for(int x=-1;x<=1;x++)
                    {
                        var next=cur+new Vector2Int(x,y);var pos=(Vector2)next*cell;
                        if(pos.x<24 || pos.x>1120 || pos.y<96 || pos.y>848 || parents.ContainsKey(next) || !Free(at,pos))continue;
                        parents.Add(next,cur);queue.Enqueue(next);
                    }
                }
                return null;
            }
            var ticks=new WaitForFixedUpdate();
            var pathQueue=new Queue<Vector2>();
            var sample=BodyFeet();
            int sampleTicks=0;
            float until=Time.realtimeSinceStartup+52;
            while(!ShowsPrompt())
            {
                if (Time.realtimeSinceStartup>until)
                    throw new InvalidOperationException("Walk timed out for " + item.Label + " at " + BodyFeet() + " in " + currentRoom +
                        " near " + nearby?.Label + " / " + string.Join(" | ", choices ?? Array.Empty<string>()));
                if(lines!=null || WaitingForBeat){routeInput=Vector2.zero;yield return CafeQaRead();continue;}
                if(choices != null && Array.IndexOf(choices, "Dad. One thing at a time.") >= 0)
                {
                    routeInput=Vector2.zero;motor.SetInput(Vector2.zero,false,false);
                    yield return CafeQaSelect(QaReport63 ? "You're shouting." : "Let me find Mom first.");
                    pathQueue.Clear();
                    continue;
                }
                if(!motor.CanMove || choices!=null)
                    throw new InvalidOperationException("New menu while walking to " + item.Label + ": " + string.Join(" | ",choices??Array.Empty<string>()));
                if(pathQueue.Count==0)
                {
                    var path=Plan(BodyFeet());
                    if(path==null)throw new InvalidOperationException("Unreachable " + item.Label + " from " + BodyFeet() + " in " + currentRoom);
                    foreach(var wp in path)pathQueue.Enqueue(wp);
                    sample=BodyFeet();sampleTicks=0;
                }
                var delta=pathQueue.Peek()-BodyFeet();
                if(delta.magnitude<=2.4f)
                {
                    var reached=pathQueue.Dequeue();
                    if(pathQueue.Count==0)
                    {
                        routeInput=Vector2.zero;motor.SetInput(Vector2.zero,false,false);yield return null;yield return null;
                        if(!ShowsPrompt())rejected.Add(reached);
                    }
                    continue;
                }
                routeInput=new Vector2(delta.x,-delta.y).normalized*Mathf.Clamp(delta.magnitude/11f,.16f,1f);
                motor.SetInput(routeInput,false,false);
                yield return ticks;
                if(++sampleTicks>=22)
                {
                    if((BodyFeet()-sample).sqrMagnitude<2.6f)
                    {obstacles.Add(BodyFeet()+delta.normalized*14f);pathQueue.Clear();}
                    sample=BodyFeet();sampleTicks=0;
                }
            }
            routeInput=Vector2.zero;motor.SetInput(Vector2.zero,false,false);yield return ticks;yield return null;
        }
        void CafeQaScore(string first, string loop)
        {
            var now=music.Current;
            if(!now || (now.name!=first && now.name!=loop))
                throw new InvalidOperationException("Unexpected music in "+currentRoom+" / "+first+" / "+now?.name);
            Debug.Log("V63_SCORE_PASS: "+storyDemo.cafe.stage+" / "+currentRoom+" / "+now.name);
        }

        IEnumerator CafeQaTool(string label)
        {
            yield return null;
            var button=cafeTools63.Find(b=>b && b.interactable && b.GetComponentInChildren<UnityEngine.UI.Text>().text==label);
            if (!button) throw new InvalidOperationException("Expected workbench action: "+label);
            Debug.Log("V63_WORKBENCH: "+label);
            button.onClick.Invoke();
            yield return null;
            yield return CafeQaRead();
        }

        bool QaGlass63 => CafeQaFlag("cafe-glasshouse");
        bool QaReport63 => CafeQaFlag("cafe-report");
        string QaPacking63 => QaGlass63 ? (QaReport63 ? "paper" : "seat") : (QaReport63 ? "paper" : "tin");

        IEnumerator VerifyCafeOrders63()
        {
            yield return CafeQaRead();
            yield return CafeQaVisit("Open the keepsake box",new Vector2(450,497));
            yield return CafeQaSelect(0);
            CafeQaScore("BakingPart1","BakingPart2");
            if(CafeQaFlag("verify-soundtrack"))yield return VerifyBakingSoundtrack();
            yield return CafeQaVisit("Put up the café sign");
            yield return CafeQaSelect(QaGlass63 ? "The Crooked Star" : "The Button Café");
            yield return CafeQaVisit(Counter63);
            yield return CafeQaSelect("Slide Grandma the paper");
            yield return CafeQaTool("Tear a small piece");
            yield return CafeQaTool("Press a centred star");
            yield return CafeQaTool("Step away");
            yield return CafeQaVisit(Counter63);
            yield return CafeQaTool("Lift onto the tray");
            yield return CafeQaSelect("Point to the one-step card");
            yield return CafeQaTool("Tear a larger piece");
            yield return CafeQaTool("Press a crooked star");
            yield return CafeQaTool("Lift onto the tray");
            yield return CafeQaTool("Reserve Dad’s largest piece");
            yield return CafeQaTool("Press a crooked star");
            yield return CafeQaTool("Lift onto the tray");
            yield return Capture("v63-01-workbench");
            yield return CafeQaTool("Step away");
            yield return CafeQaVisit("Bake our biscuits");
            if(!Order63.baked || Order63.portions!=3 || !Order63.interruptionDone || (Order63.crookedPieces&4)==0)
                throw new InvalidOperationException("The three player-made biscuits were not retained.");
            foreach(var room in new[]{Room.Dining,Room.Parlor,Room.Foyer,Room.Porch,Room.Garden})
                yield return CafeQaGo(room);
            yield return CafeQaVisit("Take Grandpa’s order");
            if(QaPacking63=="tin")
            {
                yield return CafeQaVisit("Try the paper bag");yield return CafeQaSelect("Try the whole biscuit");
                yield return CafeQaVisit("Open the biscuit tin");yield return CafeQaSelect("Lay the biscuit in the tin");
            }
            else if(QaPacking63=="paper")
            {
                yield return CafeQaVisit("Work at the wrapping paper");yield return CafeQaSelect("Offer the scissors");
                if(choices==null)yield return CafeQaVisit("Work at the wrapping paper");
                yield return CafeQaSelect("Split and wrap two halves");
            }
            else
            {
                yield return CafeQaVisit("Take Grandpa’s order");yield return CafeQaSelect("Invite him to eat half here");
            }
            yield return CafeQaSelect("Point to what we set out");
            yield return CafeQaVisit("Take Grandpa’s order");yield return CafeQaSelect("Hand him his order");
            yield return CafeQaVisit("Take Grandpa’s order");
            if(Order63.buttons!=2 || Order63.packingMethod!=QaPacking63)
                throw new InvalidOperationException("Duplicate payment or changed delivery.");
            yield return Capture("v63-02-grandpas-order-"+QaPacking63);
            yield return CafeQaVisit("Place the button till");yield return CafeQaSelect("Beside the sign");
            yield return CafeQaVisit("Welcome Mom to the café");yield return CafeQaSelect("Ask her to carry the cups");
            yield return CafeQaVisit("Set the cup by the pot");yield return CafeQaSelect("Put the cup in Grandma’s sight");
            yield return CafeQaVisit("Pack the biscuits");yield return CafeQaSelect("Carry this bundle");
            yield return CafeQaVisit("Pack the sign and cloth");yield return CafeQaSelect("Ask Mom to carry it");
            yield return CafeQaVisit("Choose where the chairs go");
            yield return CafeQaSelect(QaGlass63 ? "Inside the glasshouse entrance" : "Under the porch eaves");
            yield return CafeQaVisit("Garden gate");yield return CafeQaSelect(0);
            foreach(var room in new[]{Room.Foyer,Room.Parlor,Room.Dining})yield return CafeQaGo(room);
            yield return CafeQaVisit("Spread the garden cloth");
            yield return CafeQaVisit("Take Dad’s blue-rimmed plate");
            foreach(var room in new[]{Room.Parlor,Room.Hall,Room.Study})yield return CafeQaGo(room);
            if (CafeQaFlag("cafe-bench-photo"))
            {
                yield return CafeQaVisit("Ask about the pear-tree print");
                if (!Order63.heardBenchLocation || Order63.sawBenchPrint)
                    throw new InvalidOperationException("Dad's directions must not count as seeing his print.");
            }
            yield return CafeQaVisit("Set Dad’s biscuit on the desk");yield return CafeQaSelect("Invite him to the dining room");
            if(!Order63.biscuitDelivered || Order63.stage!=CafeStage63.FoldReturn || !Order63.chairLocked)
                throw new InvalidOperationException("The ordinary return journey was not unlocked by handing Dad his plate.");
            Debug.Log("V63_CAFE_ORDER_ROUTE_PASS: "+QaPacking63+" / chair="+Order63.chairChoice+" / buttons="+Order63.buttons);
            CafeQaScore("Maze-Part1","Maze-Part2");
            if(CafeQaFlag("verify-soundtrack"))yield return VerifyScoreLoop("Maze-Part1","Maze-Part2");
            yield return Capture("v63-03-study-delivery");
        }

        // Follow the unchanging parts of the plan. The Court's service passage is
        // available regardless of what has been observed through the chalk-star door.
        IEnumerator CafeQaStable(Room destination)
        {
            var graph=new Dictionary<Room,List<Room>>();
            void Link(Room a, Room b)
            {
                if(!graph.TryGetValue(a,out var neighbors)){neighbors=new List<Room>();graph[a]=neighbors;}
                neighbors.Add(b);
            }
            foreach(var edge in floorplan)
            {
                if((edge.a==Room.Parlor && edge.b==Room.Dining) || (edge.b==Room.Parlor && edge.a==Room.Dining))continue;
                if(edge.a==Room.Garden||edge.b==Room.Garden)continue;
                Link(edge.a,edge.b);Link(edge.b,edge.a);
            }
            Link(Room.Dining,Room.Court);Link(Room.Court,Room.Dining);
            var previous=new Dictionary<Room,Room>{{currentRoom,currentRoom}};
            var queue=new Queue<Room>();queue.Enqueue(currentRoom);
            while(queue.Count>0 && !previous.ContainsKey(destination))
            {
                var at=queue.Dequeue();
                foreach(var next in graph[at])
                    if(!previous.ContainsKey(next)){previous[next]=at;queue.Enqueue(next);}
            }
            if(!previous.ContainsKey(destination))throw new InvalidOperationException("Missing stable passage to "+destination);
            var route=new Stack<Room>();
            for(var at=destination;at!=currentRoom;at=previous[at])route.Push(at);
            while(route.Count>0)
            {
                var to=route.Pop();
                if((currentRoom==Room.Dining&&to==Room.Court)||(currentRoom==Room.Court&&to==Room.Dining))
                    yield return CafeQaVisit("Through the service passage");
                else yield return CafeQaGo(to);
                if(currentRoom!=to)throw new InvalidOperationException("Wrong stable arrival at "+currentRoom+" / "+to);
            }
        }

        IEnumerator CafeQaStar(string option)
        {
            yield return CafeQaVisit("Door with the chalk star");
            yield return CafeQaSelect(option);
        }

        bool CafeQaCarriesBench63()
        {
            var items=new List<(string Name,Sprite Art)>();
            AddStoryInventory(items);
            return items.Exists(item=>item.Name==PhotoTitles[1] || item.Art==Plate41(PhotoArt[1]));
        }

        IEnumerator CafeQaSofaPrint63()
        {
            var print=Plate41(PhotoArt[1]);
            if(!sofaPrint63 || !sofaPrint63.gameObject.activeInHierarchy || CafeQaCarriesBench63())
                throw new InvalidOperationException("Dad's physical print is missing from the sofa.");
            var at=sofaPrint63.transform.position;
            yield return CafeQaVisit(SofaPrintLabel63,readDialogue:false);
            if(!hud.ShowsPicture(print))
                throw new InvalidOperationException("Looking at Dad's print did not show it in place.");
            yield return Capture("v63-sofa-bench-print");
            yield return CafeQaRead();
            if(!Order63.sawBenchPrint || CafeQaCarriesBench63() || hud.ShowsPicture(print) ||
                !sofaPrint63 || !sofaPrint63.gameObject.activeInHierarchy || sofaPrint63.transform.position!=at)
                throw new InvalidOperationException("Viewing Dad's photograph removed or transferred the original.");
        }

        IEnumerator CafeQaRecallBench63()
        {
            if(!CanFrameBench || CafeQaCarriesBench63() || storyDemo.framedBench)
                throw new InvalidOperationException("The remembered branch should be available once, without a held print.");
            yield return CafeQaVisit(BirdbathMemory63,readDialogue:false);
            if(hud.ShowsPicture(Plate41(PhotoArt[1])) || speaker!="Grace" || lines==null)
                throw new InvalidOperationException("The garden must show the branch Grace remembers, without a photo overlay.");
            float until=Time.realtimeSinceStartup+4f;
            while(speaker=="Grace" && lines!=null && Time.realtimeSinceStartup<until)
            {
                routeConfirm=true;
                yield return null;
            }
            if(speaker!="Grandma" || lines==null || !lines[line].Contains("sleeve wet") || hud.ShowsPicture(Plate41(PhotoArt[1])))
                throw new InvalidOperationException("Grandma's wet-sleeve answer was not heard at the actual birdbath.");
            yield return Capture("v63-birdbath-memory");
            yield return CafeQaRead();
            if(!storyDemo.framedBench || CafeQaCarriesBench63())
                throw new InvalidOperationException("The wet-sleeve memory was not saved independently of photo ownership.");
        }

        IEnumerator VerifyCafeFamilyRoute63()
        {
            var c=storyDemo.cafe;
            bool checkPrint=CafeQaFlag("cafe-bench-photo");
            if(QaGlass63 && QaReport63)
            {
                if(checkPrint) { yield return CafeQaStable(Room.Parlor); yield return CafeQaSofaPrint63(); }
                yield return CafeQaStable(Room.Dining);
            }
            else
            {
                yield return CafeQaGo(Room.Hall);yield return CafeQaGo(Room.Parlor);
                if(checkPrint)yield return CafeQaSofaPrint63();
                yield return CafeQaStar("Listen at the seam");
                yield return CafeQaStar("Open the starred door");
                yield return CafeQaStar("Step through");
                if(currentRoom!=Room.Study || !c.provedFold)throw new InvalidOperationException("Wrong first folded endpoint.");
                yield return CafeQaVisit("Check Dad's blue-rimmed plate");
                yield return Capture("v63-04-fold-study");
                yield return CafeQaStar("Step through");
                if(currentRoom!=Room.Parlor || c.doorToDining)throw new InvalidOperationException("Returning through the open door changed its connection.");
                yield return CafeQaStar("Close the door fully");
                yield return CafeQaStar("Listen at the seam");
                yield return CafeQaStar("Open the starred door");
                yield return CafeQaVisit("Wooden doorstop");
                yield return CafeQaStar("Step through");
                if(currentRoom!=Room.Dining || !c.doorWedged)throw new InvalidOperationException("Wedge failed to stabilize the dining endpoint.");
                yield return Capture("v63-05-fold-dining");
            }
            yield return CafeQaVisit("Check the café table");yield return CafeQaSelect("Look for Grandma");
            CafeQaScore("chase-part1","chase-part2");
            if(CafeQaFlag("verify-soundtrack"))yield return VerifyScoreLoop("chase-part1","chase-part2",AudioTiming57.ChaseRepeatFrom);
            if(QaReport63)
            {
                yield return CafeQaVisit("Look along the rain-streaked window");
                if(QaGlass63)
                {
                    yield return CafeQaStable(Room.Kitchen);yield return CafeQaVisit("Look in the tea cupboard");
                    yield return CafeQaStable(Room.Foyer);yield return CafeQaVisit("Check the little coat hook");
                }
                yield return CafeQaStable(Room.Dining);
                yield return CafeQaVisit("Talk to Mom");
                if(!c.dadCoordinated || !c.momAsked)throw new InvalidOperationException("Asking Mom failed to coordinate Dad.");
            }
            else
            {
                yield return CafeQaStable(Room.Parlor);yield return CafeQaVisit("Wait behind the sofa");
                if(!QaGlass63)
                {
                    yield return CafeQaVisit("Answer Dad through the door");
                    yield return CafeQaSelect("Let me find Mom first.");
                }
            }
            var seat=QaGlass63?Room.DeepRoom:Room.Porch;
            yield return CafeQaStable(seat);
            yield return CafeQaVisit("Sit beside Grandma");
            yield return CafeQaSelect("Are you worried he'll get wet?");
            yield return CafeQaSelect("Sit a while beside her");
            yield return CafeQaSelect("Ask where we should put the tea table");
            if(!c.dadCoordinated)yield return CafeQaSelect("One thing at a time.");
            bool changeChair=QaReport63==QaGlass63;
            yield return CafeQaSelect(changeChair?"Walk together to the other sheltered chair":"Bring the table to this chair");
            if(!c.grandmaFound || !c.satBeside || !c.understoodRain || !c.doorFrozen || !c.agreedSeat)
                throw new InvalidOperationException("The family lost its search or seating decisions.");
            yield return Capture("v63-06-chair-"+seat);
            if(changeChair)
            {
                yield return CafeQaVisit("Walk the next stretch together");
                yield return Capture("v63-07-garden-rest");
                yield return CafeQaVisit("Walk the next stretch together");
            }
            var familySeat=c.familySeat==2?Room.DeepRoom:Room.Porch;
            if(currentRoom!=familySeat)throw new InvalidOperationException("The agreed seats and the physical room differ.");
            yield return CafeQaStable(Room.Dining);
            for(int i=0;i<2;i++){yield return CafeQaVisit("Collect your café things");yield return CafeQaSelect(0);}
            yield return CafeQaStable(familySeat);
            for(int i=0;i<2;i++){yield return CafeQaVisit("Set the café things down");yield return CafeQaSelect(0);}
            yield return CafeQaVisit("Open the café with Grandma");yield return CafeQaSelect(0);
            CafeQaScore("relax-part1","relax-part2");
            if(CafeQaFlag("verify-soundtrack"))yield return VerifyScoreLoop("relax-part1","relax-part2",AudioTiming57.RelaxRepeatFrom);
            yield return Capture("v63-08-reopened");
            yield return CafeQaVisit("Last orders at our café");yield return CafeQaSelect("Count the buttons");
            yield return CafeQaVisit("Last orders at our café");yield return CafeQaSelect("Turn the café sign to CLOSED");
            yield return CafeQaVisit("Walk with Grandma to the garden gate");
            yield return CafeQaVisit("Follow Grandma to the pear tree");
            if(checkPrint)yield return CafeQaRecallBench63();
            yield return CafeQaVisit("Sit on the bench");
            yield return CafeQaSelect("Tuck in the blue cloth and star stamp");
            yield return CafeQaSelect("Write Grace on the paper");
            yield return CafeQaSelect(QaReport63?"Lean against her":"Hold her hand");
            yield return CafeQaSelect("Open the music box");
            yield return CafeQaVisit("Garden gate");yield return CafeQaSelect("Stay a little");
            yield return Capture("v63-09-stay");
            yield return CafeQaVisit("Garden gate");yield return CafeQaSelect("Walk home");
            yield return CafeQaVisit("Take the kitchen photograph",new Vector2(450,497));
            if(checkPrint)
            {
                if(!sofaPrint63 || !sofaPrint63.gameObject.activeInHierarchy ||
                    !Array.Exists(targets,t=>t.Label==SofaPrintLabel63) || !storyDemo.foundPhoto ||
                    !storyDemo.framedBench || CafeQaCarriesBench63())
                    throw new InvalidOperationException("The two photographs did not return to their respective owners.");
                Debug.Log("V63_BENCH_PRINT_PASS: study directions; physical sofa print; no transfer; birdbath memory; wet sleeve; baking photograph in Grace's bag.");
            }
            yield return CafeQaVisit("Sit beside Dad");yield return CafeQaSelect(0);
            yield return CafeQaSelect(QaReport63?1:0);
            if(storyDemo.step!=Beat.End || choices==null || choices[0]!="Care and resources" ||
                storyDemo.endingChoice!=(QaReport63?"quiet_sit":"count_to_two"))
                throw new InvalidOperationException("Missing reality ending: "+storyDemo.endingChoice);
            yield return CafeQaSelect("Care and resources");
            yield return Capture("v63-10-care");
            Debug.Log("V63_FAMILY_ROUTE_PASS: location="+seat+" report="+QaReport63+" packing="+QaPacking63+" ending="+storyDemo.endingChoice);
        }
    }
}
