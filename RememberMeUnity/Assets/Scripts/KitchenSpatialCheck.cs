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
                if (Mathf.Abs(projected - .88f / 6.76f) > .004f)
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
                    grace.Feet = new Vector2(400, 570);
                    motor.Place(World(grace.Feet));
                    FitView(true);
                    if (Vector2.Distance(start, view.transform.position) < .12f)
                        failures.Add(room + " retains a distant fixed camera");
                }
                yield return Capture("spatial-" + room);
                Debug.Log("V59_SPATIAL_ROOM: " + room + " projected=" + projected);
            }
            foreach (string failure in failures) Debug.LogError("V59_SPATIAL_FAILURE: " + failure);
            storyDemo.step=Beat.Cooperate;baking=0;
            Enter(Room.Kitchen,new Vector2(677,374));
            yield return null;
            var units=obstacles.transform.Find("Independent room objects · Kitchen");
            int surface=units.Find("Stove and preparation counter").GetComponent<SpriteRenderer>().sortingOrder;
            if(!mixingBowl.enabled || !woodenSpoon.enabled || !ovenStamp.enabled ||
                mixingBowl.sortingOrder<=surface || woodenSpoon.sortingOrder<=surface || ovenStamp.sortingOrder<=surface)
                failures.Add("The new baking tools are hidden beneath their owning counter");
            yield return Capture("spatial-baking-tools");
            if (failures.Count > 0) { Application.Quit(59); yield break; }
            Debug.Log("V59_SPATIAL_PASS: room edges, open floor, independent solid images, bedroom escape, consistent framing and delivery presence.");
            Application.Quit(0);
        }
    }
}
