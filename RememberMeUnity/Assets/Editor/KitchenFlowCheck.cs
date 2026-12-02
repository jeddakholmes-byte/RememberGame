using System;
using UnityEditor;
using UnityEngine;

namespace RememberMe.Editor
{
    public static class KitchenFlowCheck
    {
        public static void Verify()
        {
            var scene = AssetDatabase.LoadAssetAtPath<SceneAsset>("Assets/Scenes/Kitchen.unity");
            if (!scene) throw new InvalidOperationException("The playable chapter scene is missing.");
            KitchenPrototype.VerifyCafeSaveContract63();
            Debug.Log("CAFE63_EDITOR_CHECK: chapter scene and versioned save transitions passed. Run the player route for navigation and visual verification.");
        }
    }
}
