using System;
using System.Collections;
using UnityEngine;

namespace RememberMe
{
    public sealed partial class KitchenPrototype
    {
        void VerifySceneAudio57(string label)
        {
            float storm=StoryStorm57;
            var expected=storm>.001f?AmbientBridge57.RainForRoom(Act1Game.LoadSoundtrack("HouseRain"),
                currentRoom==Room.Porch || currentRoom==Room.Court || currentRoom==Room.Garden?22000:1400):null;
            if(AmbientBridge57.Player.Current!=expected ||
                (music.Current && (music.Current.name=="Rain" || music.Current.name=="rainfall")))
                throw new InvalidOperationException("Incorrect indoor audio at "+label);
            bool outside=currentRoom==Room.Porch || currentRoom==Room.Court || currentRoom==Room.Garden;
            if(!outside && AmbientBridge57.RainCutoff>1800)
                throw new InvalidOperationException("Unfiltered outdoor rain in "+currentRoom);
            Debug.Log("SCENE_AUDIO_PASS: "+label+" / "+currentRoom+" music="+music.Current?.name+
                " rain="+expected?.name+" level="+AmbientBridge57.RainLevel.ToString("F3")+
                " LPF="+AmbientBridge57.RainCutoff);
            if (InCafe63)
            {
                float stageRain = CafeDrizzle63 ? .25f : RainAtCafe63 ? 1f : 0f;
                VerifyStoryWeather57(label,stageRain-.01f,stageRain+.01f,FoldUnease63);
                return;
            }
            if (storyDemo.step == Beat.Displaced65 || storyDemo.step == Beat.Glasshouse65 || InPassages && storyDemo.memoryMaze65) return;
            bool maze=IsHouseMaze || storyDemo.step==Beat.Lamp || storyDemo.step==Beat.Chase;
            bool ending=storyDemo.step==Beat.Photograph || storyDemo.step==Beat.Sit || storyDemo.step==Beat.End;
            if(maze && (currentRoom!=Room.Parlor || storyDemo.houseMazePhase>0 || storyDemo.step!=Beat.Maze))
                VerifyStoryWeather57(label,.99f,1.01f,storyDemo.step != Beat.Chase || !storyDemo.dadCalmed);
            else if(!maze && !ending && InNewStory && storyDemo.step!=Beat.Exit)
                VerifyStoryWeather57(label,0,.001f,false);
        }

        IEnumerator CheckCafeSoundtrack63()
        {
            VerifySuppliedAudio57();
            PlayBakingMusic();
            yield return VerifyBakingSoundtrack();
            PlayMazeMusic();
            yield return VerifyScoreLoop("Maze-Part1","Maze-Part2");
            PlayChaseMusic();
            yield return VerifyScoreLoop("chase-part1","chase-part2",AudioTiming57.ChaseRepeatFrom);
            PlayRelaxMusic();
            yield return VerifyScoreLoop("relax-part1","relax-part2",AudioTiming57.RelaxRepeatFrom);
            Debug.Log("CAFE63_COMPLETE_SOUNDTRACK_PASS");
            Application.Quit(0);
        }

        void VerifySuppliedAudio57()
        {
            foreach(var name in new[]{"Title","The Teacher - Philip Glass&Paul Leonard-Morgan_[cut_115sec]",
                "thunder&rain","rainfall","FunnelPart1","FunnelPart2","BakingPart1","BakingPart2",
                "Maze-Part1","Maze-Part2","chase-part1","chase-part2","relax-part1","relax-part2","musicbox","oven"})
            {
                var clip=Act1Game.LoadSoundtrack(name);
                if(!clip || clip.length<1)throw new InvalidOperationException("Missing supplied audio: "+name);
            }
            foreach(var name in new[]{"DoorOpen","DoorClose","Drink"})
                if(!Resources.Load<AudioClip>("Soundtrack/Foley/"+name))throw new InvalidOperationException("Missing foley "+name);
            foreach(var name in new[]{"leaves","wooden"})
                if(Resources.LoadAll<AudioClip>("Soundtrack/Foley/"+name).Length<3)throw new InvalidOperationException("Missing steps "+name);
            Debug.Log("SUPPLIED_AUDIO_20_FILES_PASS");
            Debug.Log("AUDIO_CUE_MAP_PASS: night="+AudioTiming57.NightScore+
                " rain="+AudioTiming57.NightStorm+" teacherLoop="+AudioTiming57.TeacherLoopFade.ToString("F2")+
                " cemeteryLoop="+AudioTiming57.CemeteryLoopFade.ToString("F2")+
                " pairedScores=complete-Part1-then-loop-Part2"+
                " bakingRepeat="+AudioTiming57.BakingRepeatFrom.ToString("F5"));
        }

        IEnumerator VerifyOutputMix57(string cue)
        {
            // Read the actual game output, including music, weather and room tone.
            var samples=new float[2048]; double squares=0; int count=0; float peak=0;
            float until=Time.realtimeSinceStartup+.6f;
            while(Time.realtimeSinceStartup<until)
            {
                AudioListener.GetOutputData(samples,0);
                foreach(float value in samples){squares+=value*value;peak=Mathf.Max(peak,Mathf.Abs(value));count++;}
                yield return null;
            }
            if(peak<=.000001f || peak>=.98f)
                throw new InvalidOperationException("Silent or clipped audio output for "+cue+": "+peak);
            Debug.Log("AUDIO_OUTPUT_PASS: "+cue+" rms="+Math.Sqrt(squares/count).ToString("F5")+" peak="+peak.ToString("F5"));
        }
    }
}
