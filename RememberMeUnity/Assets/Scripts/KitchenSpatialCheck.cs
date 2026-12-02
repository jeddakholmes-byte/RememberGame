using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace RememberMe
{
    public sealed partial class KitchenPrototype
    {
        IEnumerator VerifySpatial59()
        {
            verifyingRoute = true;
            bedroomArrival = 0;
            hud.Fade(0);
            lines = null;
            storyDemo.step = Beat.ToStudy;
            chapter = Chapter.Ingredients;
            var failures = new List<string>();
            Enter(Room.Kitchen,new Vector2(520,376));
            yield return WalkTo(new Vector2(576,758));
            yield return WalkTo(new Vector2(543,787));
            Debug.Log("V59_KITCHEN_THRESHOLD_WALK_PASS");
            foreach (Room room in new[] { Room.Bedroom, Room.Kitchen, Room.Dining, Room.Parlor,
                Room.Foyer, Room.Hall, Room.Study, Room.DeepRoom, Room.Court, Room.Porch, Room.GrandmaBedroom, Room.Garden })
            {
                Enter(room, new Vector2(576, 600));
                yield return null;
                FitView(true);
                float projected = grace.Renderer.bounds.size.y / (2 * view.orthographicSize);
                if (Mathf.Abs(projected - RoomLayout59.GraceHeight / (2 * RoomLayout59.ViewHalfHeight)) > .004f)
                    failures.Add(room + " changes Grace's screen height: " + projected);
                if (room != Room.Kitchen && (grandma.Renderer.enabled || grandmaFeet.enabled))
                    failures.Add(room + " shows Grandma during cake delivery");
                if (room == Room.Kitchen && !grandma.Renderer.enabled)
                    failures.Add("Grandma disappeared from the kitchen during cake delivery");
                foreach(var point in new[]{new Vector2(430,600),new Vector2(576,600),new Vector2(740,600)})
                    if(Physics2D.OverlapCircle(World(point),motor.Feet.bounds.extents.x,1<<8))
                        failures.Add(room+" blocks visibly empty floor at "+point);
                foreach(var destination in new[]{new Vector2(-50,600),new Vector2(1200,600),
                    new Vector2(576,-50),new Vector2(576,950)})
                    if(motor.CanSweep(World(new Vector2(576,600)),World(destination)))
                        failures.Add(room+" admits Grace through the room edge toward "+destination);
                foreach(var solid in FindObjectsByType<BoxCollider2D>(FindObjectsSortMode.None))
                {
                    var renderer=solid.GetComponent<SpriteRenderer>();
                    if(!solid.enabled || !renderer || !renderer.enabled)continue;
                    var visible=renderer.bounds;visible.Expand(6/Ppu);
                    if(!visible.Contains(solid.bounds.min) || !visible.Contains(solid.bounds.max))
                        failures.Add(room+" has collision outside its own image: "+solid.name);
                }
                if(room==Room.Bedroom)
                {
                    motor.Place(World(new Vector2(910,440)));
                    motor.MoveScripted(World(new Vector2(910,320)));
                    if(-motor.Body.position.y*Ppu<375)
                        failures.Add("Bedroom admits Grace into the desk/wardrobe gap narrower than her body");
                    motor.MoveScripted(World(new Vector2(910,460)));
                    if(Vector2.Distance(motor.Body.position,World(new Vector2(910,460)))>2/Ppu)
                        failures.Add("Grace cannot back out from the bedroom furniture contact");
                }
                if (room != Room.Garden && !InPassages)
                {
                    var start = view.transform.position;
                    grace.Feet = new Vector2(400, 432);
                    motor.Place(World(grace.Feet));
                    FitView(true);
                    bool fitsWholeRoom=view.orthographicSize*Ppu>=432 && view.orthographicSize*Ppu*view.aspect>=576;
                    if (!fitsWholeRoom && Vector2.Distance(start, view.transform.position) < .12f)
                        failures.Add(room + " retains a distant fixed camera");
                }
                yield return Capture("spatial-" + room);
                Debug.Log("V59_SPATIAL_ROOM: " + room + " projected=" + projected);
            }
            foreach (string failure in failures) Debug.LogError("V59_SPATIAL_FAILURE: " + failure);
            foreach(var edge in floorplan)
            foreach(bool reverse in new[]{false,true})
            {
                Room room=reverse?edge.b:edge.a;
                Vector2 mark=reverse?edge.atB:edge.atA;
                Enter(room,new Vector2(576,600));
                yield return null;
                grace.Feet=mark;motor.Place(World(mark));
                Physics2D.SyncTransforms();
                var target=new Target(mark.x,mark.y,"Door geometry check",()=>{},Reach.DoorEnd);
                if(Physics2D.OverlapCircle(World(mark),motor.Feet.bounds.extents.x,1<<8) || !TryReach(target,out _))
                    failures.Add(room+" has an obstructed painted doorway at "+mark);
                var art=RoomLayout59.DoorArt(room.ToString(),mark);
                var sill=RoomLayout59.DoorSill(room.ToString(),mark);
                if(Vector2.Distance(mark,sill)>80)
                    failures.Add(room+" door interaction floats away from its sill: "+mark+" / "+sill);
                var inward=mark.y>650?new Vector2(0,-22):mark.x<140?new Vector2(22,0):new Vector2(0,22);
                grace.Feet=mark+inward;motor.Place(World(grace.Feet));
                if(!TryReach(target,out _))failures.Add(room+" door rejects a standing approach 22 pixels inside");
                grace.Feet=mark+new Vector2(110,110);motor.Place(World(grace.Feet));
                if(TryReach(target,out _))failures.Add(room+" door can be activated from distant floor");
                grace.Feet=mark;motor.Place(World(mark));FitView(true);
                yield return Capture("door-"+room+"-"+(reverse?edge.a:edge.b));
                Debug.Log("V62_DOOR_CHECK: "+room+" -> "+(reverse?edge.a:edge.b)+" standing="+mark+" sill="+sill+" art="+art);
            }
            storyDemo.step=Beat.Cooperate;baking=0;
            Enter(Room.Kitchen,new Vector2(677,374));
            yield return null;
            var units=obstacles.transform.Find("Independent room objects · Kitchen");
            int surface=units.Find("Stove and preparation counter").GetComponent<SpriteRenderer>().sortingOrder;
            if(!mixingBowl.enabled || !woodenSpoon.enabled || !ovenStamp.enabled ||
                mixingBowl.sortingOrder<=surface || woodenSpoon.sortingOrder<=surface || ovenStamp.sortingOrder<=surface)
                failures.Add("The new baking tools are hidden beneath their owning counter");
            yield return Capture("spatial-baking-tools");
            if (failures.Count > 0) {
                foreach(string failure in failures)Debug.LogError("V59_SPATIAL_FAILURE: "+failure);
                Application.Quit(59); yield break;
            }
            Debug.Log("V62_ALL_DOOR_GEOMETRY_PASS");
            Debug.Log("V59_SPATIAL_PASS: room edges, open floor, independent solid images, bedroom escape, consistent framing and delivery presence.");
            Application.Quit(0);
        }
    }
}
