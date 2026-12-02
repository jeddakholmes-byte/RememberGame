using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace RememberMe
{
    public sealed partial class Act1Game
    {
        IEnumerator CafeWalkCheck63()
        {
            yield return null;
            HUD.SubmitForVerification();
            yield return new WaitUntil(() => !busy && !atTitle);
            Vector2 At(float x, float y) => Act1Prologue.At(x,y);
            yield return UseNightSpot("Open the bedroom door", PrologueRoom.Hall, At(576,616),At(576,784));
            yield return UseNightSpot("Go into the inner room", PrologueRoom.InnerRoom, At(835,369));
            yield return WalkPrologueTo(At(882,409));
            yield return new WaitUntil(() => !busy && story.Prologue == PrologueStep.OpenGrandma);
            yield return UseNightSpot("Push the door open a crack", PrologueRoom.InnerRoom,At(882,409));
            yield return UseNightSpot("Open the door", PrologueRoom.Foyer,At(882,409));
            yield return UseNightSpot("Open the front door", PrologueRoom.None,At(443,382));
            bool direct = Array.IndexOf(Environment.GetCommandLineArgs(), "-cafe-direct") >= 0;
            if (!direct)
            {
                foreach (var id in new[]{TargetId.WiltedGrave,TargetId.MossGrave,TargetId.SlateGrave,TargetId.PebbleGrave,TargetId.Grandfather})
                    yield return WalkToMemoryTarget63(id);
                if (!story.MomCalled || qaMomPans != 1) throw new InvalidOperationException("The four-grave reminder did not occur once.");
            }
            yield return WalkToMemoryTarget63(TargetId.Grave);
            yield return WalkToMemoryTarget63(TargetId.Dad);
            yield return Capture("cafe63-memory-before-the-door");
            if (!direct)
                foreach (var id in new[]{TargetId.MemoryMom63,TargetId.MemoryGrandma63,TargetId.MemoryCoat63,TargetId.MemoryPhoto63})
                    yield return WalkToMemoryTarget63(id);
            yield return WalkToMemoryTarget63(TargetId.MemoryDoor63);
            yield return Capture("cafe63-empty-front-room");
            yield return WalkToMemoryTarget63(TargetId.ToStudy);
            yield return WalkToMemoryTarget63(TargetId.Window);
            Debug.Log("CAFE63_FIRST_ACT_WALK: ready to leave empty memory");
            yield return WalkToMemoryTarget63(TargetId.LeaveMemory);
        }

        IEnumerator WalkToMemoryTarget63(TargetId id)
        {
            var spot = TargetInRoom(id);
            if (!spot) throw new InvalidOperationException("Missing story interaction: " + id);
            Vector2 origin = Grace.Body.position;
            // Find a continuous floor route to an actual prompt. Some desk items sit
            // inside solid furniture, so their authored approaches can be off the aisle.
            var open = new Queue<Vector2Int>();
            var parent = new Dictionary<Vector2Int,Vector2Int>();
            open.Enqueue(Vector2Int.zero);
            parent.Add(Vector2Int.zero,Vector2Int.zero);
            var last = Vector2Int.zero;
            bool found = false;
            Vector2 end = spot.Approach;
            const float step = .22f;
            while (open.Count > 0 && parent.Count < 16000)
            {
                var cell = open.Dequeue();
                Vector2 point = origin + (Vector2)cell*step;
                if ((point - spot.Approach).sqrMagnitude < 3)
                {
                    if (Grace.CanSweep(point,spot.Approach)) {last=cell; found=true; break;}
                    if (spot.CanReach(point,out _) && Closest(point,(spot.ReachPoint(point)-point).normalized)==spot)
                    {last=cell; end=point; found=true; break;}
                }
                foreach (var dir in new[]{Vector2Int.up,Vector2Int.down,Vector2Int.left,Vector2Int.right})
                {
                    var next = cell + dir;
                    var to = origin + (Vector2)next*step;
                    if (parent.ContainsKey(next) || to.x < 0 || to.y < 0 || to.x > room.Size.x || to.y > room.Size.y || !Grace.CanSweep(point,to)) continue;
                    parent.Add(next,cell);
                    open.Enqueue(next);
                }
            }
            if (!found) throw new InvalidOperationException("No walkable approach to " + id);
            var path = new List<Vector2>();
            for (var cell=last; cell!=Vector2Int.zero; cell=parent[cell]) path.Add(origin+(Vector2)cell*step);
            path.Reverse();
            path.Add(end);
            for (int i=0; i<path.Count;)
            {
                int far=i;
                while (far+1<path.Count && Grace.CanSweep(Grace.Body.position,path[far+1])) far++;
                yield return WalkPrologueTo(path[far]);
                i=far+1;
            }
            for (int i=0; i<35 && !spot.CanReach(Grace.Body.position,out _); i++)
            {
                qaDirection=(end-Grace.Body.position).normalized;
                yield return new WaitForFixedUpdate();
                yield return null;
            }
            qaDirection=Vector2.zero;
            if(spot.Speaker) Grace.LookAt(spot.Speaker.transform.position);
            else Grace.LookAt(spot.Approach);
            yield return null; yield return null;
            if(nearby!=spot) throw new InvalidOperationException("At "+Grace.Body.position+" expected "+id+" got "+nearby?.Id);
            Debug.Log("CAFE63_WALK_ACTION: "+room.Id+" / "+id);
            HUD.ClickInteractionForVerification();
            yield return null;
            yield return new WaitUntil(()=>!busy);
        }
    }
}
