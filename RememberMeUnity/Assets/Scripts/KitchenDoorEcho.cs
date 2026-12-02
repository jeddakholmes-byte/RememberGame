using UnityEngine;
using UnityEngine.UI;
using Expression = RememberMe.Act1Game.Expression;

namespace RememberMe
{
    public sealed partial class KitchenPrototype
    {
        const string WindowListen = "Listen by the bay window";
        const string DoorListen = "Put your ear to the door";
        const string ReturnFromEcho = "Turn back through the same door";
        enum EchoTone { Wood, Brass }
        static readonly EchoTone[] HeardAfterCard = {EchoTone.Brass, EchoTone.Wood, EchoTone.Wood};
        static readonly EchoTone[] HeardAfterKnock = {EchoTone.Wood, EchoTone.Wood, EchoTone.Brass};
        EchoTone[] HeardPattern => storyDemo.diningMemory == DiningMemory.SteadiedPlate ? HeardAfterCard : HeardAfterKnock;

        RectTransform echoBoard;
        Text echoCue, echoReply;
        Button echoWood, echoBrass;
        int playedTones, answeredTones;
        bool playingPattern;
        float nextToneAt, echoBegan;
        bool EchoOpen => echoBoard && echoBoard.gameObject.activeSelf;

        void ListenToRain()
        {
            int drops = 0;
            PauseBeat(2.3f, () => {
                storyDemo.heardStudyRain = true;
                Say("Grace", Expression.Reflective, new[]{"Two drops on the sill. One in the tin below. They keep coming, even when I hold my breath."}, SaveKeepsake);
            }, t => {
                if (drops == 0 || (drops == 1 && t >= .21f) || (drops == 2 && t >= .67f))
                {
                    Play("RM_StoryDrip", drops == 2 ? .40f : .21f);
                    drops++;
                }
            }, realTime:true);
        }

        void OpenDoorEcho()
        {
            if (!echoBoard)
            {
                if (!kitchenCanvas) CreateKitchenCanvas();
                echoBoard = KitchenFrame(kitchenCanvas, "Listening at the wood", new Rect(162, 552, 828, 195), true);
                echoCue = KitchenText(echoBoard, "Sound from the hall", new Rect(24,10,780,52),
                    "", 24, FolioInk, TextAnchor.MiddleCenter, true);
                echoReply = KitchenText(echoBoard, "My reply", new Rect(18,63,792,35), "", 20, FolioMuted);
                Button Key(string title, int x, int width, UnityEngine.Events.UnityAction action)
                {
                    var button = KitchenButton(echoBoard, title, new Rect(x,123,width,46), action);
                    KitchenText((RectTransform)button.transform, title, new Rect(0,0,width,46),
                        title, 18, FolioPaper, TextAnchor.MiddleCenter);
                    return button;
                }
                echoWood = Key("1   Knock wood",24,204,() => TapEcho(EchoTone.Wood));
                echoBrass = Key("2   Tap brass",238,204,() => TapEcho(EchoTone.Brass));
                Key("R   Listen again",466,169,ReplayEcho);
                Key("Esc   Step away",645,159,CloseDoorEcho);
            }
            motor.SetInput(Vector2.zero, false, false);
            motor.CanMove = false;
            studyHintWait = 0;
            echoBoard.SetAsLastSibling();
            echoBoard.gameObject.SetActive(true);
            StartEcho("From the other side of the door…");
        }

        void ReplayEcho() => StartEcho("I put my ear to the door again.");

        void StartEcho(string line)
        {
            echoCue.text = line;
            echoReply.text = "Listen, then copy the three sounds.";
            playedTones = answeredTones = 0;
            playingPattern = true;
            echoWood.interactable = echoBrass.interactable = false;
            echoBegan = Time.unscaledTime;
            nextToneAt = echoBegan + .85f;
        }

        void CloseDoorEcho()
        {
            if (echoBoard) echoBoard.gameObject.SetActive(false);
            playingPattern = false;
            choiceFrame = Time.frameCount;
        }

        void UpdateDoorEcho(bool cancel)
        {
            if (cancel) { CloseDoorEcho(); return; }
            if (Input.GetKeyDown(KeyCode.R)) { ReplayEcho(); return; }
            if (playingPattern)
            {
                if (Time.unscaledTime < nextToneAt) return;
                if (playedTones < HeardPattern.Length)
                {
                    EchoTone sound = HeardPattern[playedTones++];
                    PlayEchoTone(sound, .36f);
                    echoCue.text = (sound == EchoTone.Wood ? "A soft wooden knock" : "A bright tap on the brass") +
                        (playedTones == 2 ? " ··" : playedTones == 3 ? " ···" : " ·");
                    nextToneAt = Time.unscaledTime + (playedTones < HeardPattern.Length ? .76f : .95f);
                }
                else
                {
                    playingPattern = false;
                    echoCue.text = "She’s waiting. My turn.";
                    echoReply.text = "My reply    —     —     —";
                    echoWood.interactable = echoBrass.interactable = true;
                }
                return;
            }
            if (Input.GetKeyDown(KeyCode.Alpha1) || Input.GetKeyDown(KeyCode.Keypad1)) TapEcho(EchoTone.Wood);
            else if (Input.GetKeyDown(KeyCode.Alpha2) || Input.GetKeyDown(KeyCode.Keypad2)) TapEcho(EchoTone.Brass);
        }

        void PlayEchoTone(EchoTone tone, float volume) =>
            Play(tone == EchoTone.Wood ? "RM_StoryTap" : "Key", volume);

        void TapEcho(EchoTone tone)
        {
            if (!EchoOpen || playingPattern || choiceFrame == Time.frameCount) return;
            choiceFrame = Time.frameCount;
            PlayEchoTone(tone, .72f);
            if (tone != HeardPattern[answeredTones])
            {
                StartEcho("A pause. She starts over, a little slower.");
                nextToneAt += .6f;
                return;
            }
            answeredTones++;
            if (answeredTones < HeardPattern.Length)
            {
                echoReply.text = "My reply    " + HeardPattern[0] + "     " +
                    (answeredTones == 1 ? "—" : HeardPattern[1].ToString()) + "     —";
                return;
            }
            CloseDoorEcho();
            storyDemo.answeredStudyDoor = true;
            ConfigureStoryRoom();
            PauseBeat(.52f, () => {
                PlayLatch(DoorPoint(Room.Study, Room.Dining));
                Say("Grandma", Expression.Warm, new[]{"There you are. I’d know that knock anywhere, Gracie."}, SaveKeepsake);
            });
        }
    }
}
