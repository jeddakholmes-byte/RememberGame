using System.Collections.Generic;
using UnityEngine;
using Expression = RememberMe.Act1Game.Expression;

namespace RememberMe
{
    public sealed partial class KitchenPrototype
    {
        const string RunnerDoor = "Follow the worn runner";
        const string RibbonDoor = "Through the door with the blue ribbon";
        const string TableClue = "Listen at Grandma’s place";
        const string StudyFoldDoor = "Follow the light through the west door";
        const string StudyFoldClue = "Read Dad’s note by the desk";
        const string ClockFoldDoor = "Return through the door by the clock";
        const string LightWellFoldDoor = "Open the middle door to the light well";
        const string CourtFoldClue = "Listen at the rain barrel";
        const string ParlorFoldDoor = "Follow the warm light to the parlor";
        const string FinalFoldClue = "Listen for Grandma again";

        // Each layout connects existing thresholds in both directions. Only a clue changes
        // the layout, so a player can retrace a crossing until the house visibly shifts.
        static readonly Passage[] WestDoorLayout =
        {
            new Passage(Room.Dining, 114, 342, Room.Study, 576, 784),
            new Passage(Room.Dining, 575, 784, Room.Parlor, 214, 247),
            new Passage(Room.Parlor, 922, 247, Room.Hall, 575, 795)
        };

        static readonly Passage[] ClockLayout =
        {
            new Passage(Room.Study, 576, 784, Room.Hall, 317, 351),
            new Passage(Room.Hall, 576, 351, Room.Court, 576, 816),
            new Passage(Room.Hall, 575, 795, Room.Parlor, 922, 247)
        };

        static readonly Passage[] RainLayout =
        {
            new Passage(Room.Court, 576, 816, Room.Parlor, 922, 247),
            new Passage(Room.Parlor, 214, 247, Room.Dining, 575, 784)
        };

        Passage[] ShiftedPassages => storyDemo.houseMazePhase switch
        {
            1 => WestDoorLayout,
            2 => ClockLayout,
            3 => RainLayout,
            _ => null
        };

        string ShiftedMazeObjective() => (storyDemo.houseMazePhase, currentRoom) switch
        {
            (1, Room.Study) => "Read the note by Dad’s desk.",
            (1, Room.Dining) => "Follow the light at the west door.",
            (1, _) => "Go back to the dining room.",
            (2, Room.Study) => "Follow the sound of the clock.",
            (2, Room.Hall) => "Follow the light at the middle door.",
            (2, Room.Court) => "Listen at the rain barrel.",
            (3, Room.Court) => "Follow the warm light to the parlor.",
            (3, Room.Parlor) => "Find the door with the blue ribbon.",
            (3, Room.Dining) => "Listen for Grandma again.",
            _ => "Follow the light at the door."
        };

        void FoldHouse(int phase, string clue)
        {
            storyDemo.houseMazePhase = phase;
            houseShock = 1;
            lanternTime = 0;
            Play("RM_DoorCreak", .38f);
            ConfigureStoryRoom();
            Say("Grace", Expression.Concern, new[] { clue });
        }

        void ShiftedMazeTargets(List<Target> list)
        {
            void Way(Room to, string label) => list.Add(HouseDoor(to, label, () => Cross(to)));

            switch (storyDemo.houseMazePhase, currentRoom)
            {
                case (1, Room.Dining):
                    Way(Room.Study, StudyFoldDoor);
                    Way(Room.Parlor, "Back to the parlor");
                    break;
                case (1, Room.Parlor):
                    Way(Room.Dining, RibbonDoor);
                    Way(Room.Hall, "Back to the clock");
                    break;
                case (1, Room.Hall):
                    Way(Room.Parlor, RunnerDoor);
                    break;
                case (1, Room.Study):
                    list.Add(Spot(490, 433, StudyFoldClue, () => FoldHouse(2,
                        "Dad drew the hall clock beside the rain barrel. The clock is louder now, right behind the door I came through.")));
                    Way(Room.Dining, "Back to the dining room");
                    break;
                case (2, Room.Study):
                    Way(Room.Hall, ClockFoldDoor);
                    break;
                case (2, Room.Hall):
                    Way(Room.Court, LightWellFoldDoor);
                    Way(Room.Study, "Back to Dad’s study");
                    Way(Room.Parlor, "Back to the parlor");
                    break;
                case (2, Room.Parlor):
                    Way(Room.Hall, ClockHallDoor);
                    break;
                case (2, Room.Court):
                    list.Add(Spot(964, 455, CourtFoldClue, () => FoldHouse(3,
                        "One drop rings like Grandma’s spoon. The hall has gone quiet. There’s firelight through the door now.")));
                    Way(Room.Hall, "Back to the clock");
                    break;
                case (3, Room.Court):
                    Way(Room.Parlor, ParlorFoldDoor);
                    break;
                case (3, Room.Parlor):
                    Way(Room.Dining, RibbonDoor);
                    Way(Room.Court, "Back to the light well");
                    break;
                case (3, Room.Dining):
                    list.Add(Spot(544, 495, FinalFoldClue, () =>
                    {
                        PlayPhrase(false);
                        storyDemo.step = Beat.Lamp;
                        ConfigureStoryRoom();
                        Say("Grace", Expression.Concern, new[] { "The house has stopped shaking. I heard Grandma call for help from the sitting room. I’ll go through that door and look for her." });
                    }));
                    Way(Room.Parlor, "Back to the parlor");
                    break;
            }
        }
    }
}
