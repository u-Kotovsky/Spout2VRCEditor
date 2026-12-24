#if UNITY_EDITOR && !UDONSHARP_COMPILER
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

// ensure class initializer is called whenever scripts recompile
namespace Spout2VRCEditor
{
    [InitializeOnLoad]
    public class Spout2VRCEditorWatchdog : Editor
    {
        private static bool _isCallbackActive;
    
        public static string Prefix = nameof(Spout2VRCEditorWatchdog);

        private static string GetPrefix(string methodName)
            => $"[{Prefix}:{methodName}]";

        // register an event handler when the class is initialized
        static Spout2VRCEditorWatchdog()
        {
            WatchPlayModeState();
        }

        private static void WatchPlayModeState()
        {
            if (_isCallbackActive) return;
            //Debug.Log($"{GetPrefix(nameof(WatchPlayModeState))} is now watching PlayMode state");
            _isCallbackActive = true;
            EditorApplication.playModeStateChanged += EditorApplicationOnplayModeStateChanged;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void OnBeforeSceneLoad()
        {
            // validate receivers
            var settings = Spout2VRCEditorSettings.GetSettingsInScene();
            if (settings == null)
            {
                //Debug.Log($"{GetPrefix(nameof(OnBeforeSceneLoad))} There are no {nameof(Spout2VRCEditorSettings)} was found in the scene.");
                return;
            }
            
            // todo: check if pipe is valid, then add it.
            //_pipes.AddRange(settings.pipes);
        
            //Debug.Log($"{GetPrefix(nameof(OnBeforeSceneLoad))} prepared '{settings.pipes.Count}' spout receivers");
            
            // Create receivers
            //Debug.Log($"{GetPrefix(nameof(OnBeforeSceneLoad))} create '{settings.pipes.Count}' receivers");
            foreach (var pipe in settings.pipes)
            {
                Spout2VRCEditorCore.InitializeSpout(pipe.renderTexture, pipe.sourceName, out var obj);
                settings.activeSpoutObjects.Add(obj);
                DontDestroyOnLoad(obj);
            }
        }

        private static void EditorApplicationOnplayModeStateChanged(PlayModeStateChange state)
        {
            if (state == PlayModeStateChange.ExitingEditMode)
            {
                ClearAllSpoutInstances(); // Make sure there are no instances of Spout receivers in scene.
            }
            else if (state == PlayModeStateChange.ExitingPlayMode)
            {
                ClearAllSpoutInstances(); // Make sure there are no instances of Spout receivers in scene.
            }
        }
        
        private static void ClearAllSpoutInstances()
        {
            var settings = Spout2VRCEditorSettings.GetSettingsInScene();
            if (settings == null) return;
            if (IsNullOrEmpty(settings.activeSpoutObjects)) return;
            
            foreach (var activeSpoutObject in settings.activeSpoutObjects)
            {
                if (activeSpoutObject == null) continue;
                DestroyImmediate(activeSpoutObject);
            }
            
            settings.activeSpoutObjects.Clear();
        }
        
        private static bool IsNullOrEmpty<T>(List<T> list) =>
            list == null || list.Count == 0;
    }
}
#endif