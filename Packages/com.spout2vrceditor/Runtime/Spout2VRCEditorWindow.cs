#if UNITY_EDITOR && !UDONSHARP_COMPILER
using UnityEditor;
using UnityEngine;

namespace Spout2VRCEditor
{
    public class Spout2VRCEditorWindow : EditorWindow
    {
        private static Spout2VRCEditorWindow _instance;

        [MenuItem("Tools/Spout2VRCEditor Scene Component")]
        public static void CreateSceneComponent()
        {
            var component = Spout2VRCEditorSettings.GetSettingsInScene();
            if (component == null)
            {
                // Create one
                var obj = new GameObject("Spout2VRCEditorSettings");
                obj.tag = "EditorOnly";
                component = obj.AddComponent<Spout2VRCEditorSettings>();
            }

            Selection.SetActiveObjectWithContext(component, null);
        }   
    }
}
#endif