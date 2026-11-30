using System;
using System.Reflection;
using UnityEngine;
using UnityEditor.SceneManagement;
namespace RememberMe.Editor {
public static class KitchenFlowCheck {
    public static void Verify() {
        EditorSceneManager.OpenScene("Assets/Scenes/Kitchen.unity");
        var game = UnityEngine.Object.FindObjectOfType<KitchenPrototype>();
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        var t = typeof(KitchenPrototype);
        object Get(string field) => t.GetField(field,flags).GetValue(game);
        void Call(string name, params object[] args) => t.GetMethod(name,flags).Invoke(game,args);
        void Is(string field, string expected) {
            if (Get(field).ToString()!=expected) throw new Exception(field+" expected "+expected+" got "+Get(field));
        }
        void Drain() { int n=0; while(Get("lines")!=null && n++<40) Call("Advance"); if(n>=40)throw new Exception("dialogue loop"); }
        void Do(string name) { Call(name); Drain(); }
        void Choose(int i) { Call("Choose",i); Drain(); }
        Call("Awake"); Drain(); Is("currentRoom","Bedroom"); Do("OpenBox");Choose(1);Choose(0);
        Is("chapter","Ingredients");Do("FamilyPhoto");Do("MusicBox");Do("Flour");Do("Jars");Choose(1);
        Do("Recipe");Choose(1); Is("chapter","Ingredients");Do("Jars");Choose(0);Do("Fridge");
        Do("Recipe");Choose(0);Do("Recipe");Choose(1);Is("chapter","Cards");
        Do("Bowl");Do("Fridge");Do("Counter");Do("Recipe");Choose(0);Choose(0);Choose(0);Is("chapter","Cards");
        Do("Recipe");Choose(1);Choose(1);Choose(0);Is("chapter","Baking");
        for(int k=0;k<4;k++){Do("Bowl");Choose(0);}
        Is("chapter","Tray");Do("TakeTray");Do("LeaveKitchen");Is("currentRoom","Kitchen");
        Do("LeaveKitchen");Is("currentRoom","Hall");Do("ClockDoor");Is("currentRoom","Kitchen");
        Do("LeaveKitchen");Do("SinkDoor");Is("currentRoom","Hall");Do("BlueDoor");Is("chapter","ReturnForGrandma");
        var roomType=Get("currentRoom").GetType();
        Call("Enter",Enum.Parse(roomType,"Kitchen"));Do("HelpGrandma");Is("chapter","Escort");
        Do("LeaveKitchen");Do("BlueDoor");Is("currentRoom","Parlor");Is("chapter","Ending");
        for(int n=0;n<51;n++) if(Get("chapter").ToString()=="Ending") Call("AdvanceEnding",.1f);
        Drain();Is("chapter","Finished");Debug.Log("KITCHEN_FLOW_CHECK_PASSED");
    }
}}
