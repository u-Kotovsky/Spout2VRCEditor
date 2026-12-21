#if UNITY_EDITOR && !UDONSHARP_COMPILER
using Klak.Spout;
using UnityEditor;
using UnityEngine;

namespace Spout2VRCEditor
{
    public class Spout2VRCEditorWindow : EditorWindow
    {
        private static Spout2VRCEditorWindow _instance;
        
        [MenuItem("Tools/Spout2VRCEditor")]
        public static void OpenWindow()
        {
            if (_instance == null)
            {
                _instance = CreateWindow<Spout2VRCEditorWindow>("Spout2VRCEditor");
            }
            
            _instance.Show();
        }

        private Spout2VRCEditorSettings _settings;
    
        private SpoutReceiver[] _spoutReceivers;
        private CustomEditorGUI[] _customGUIs;

        private CustomEditorGUI _settingsGUI;
    
        private static string Prefix => nameof(Spout2VRCEditorWindow);
    
        bool SetDefaultSettings()
        {
            _settings = Spout2VRCEditorSettings.GetDefaultSettings();
            bool found = _settings == null;
            if (found)
            {
                Debug.LogError($"{Prefix} was not found");
            }
            else
            {
                Debug.Log($"{Prefix} was found");
            }

            return found;
        }
    
        Vector2 _spoutReceiversScrollPos;
    
        private void OnGUI()
        {
            EditorGUILayout.BeginHorizontal();
            GUILayout.Label("Settings");
            _settings = EditorGUILayout.ObjectField(_settings, typeof(Spout2VRCEditorSettings), false) as Spout2VRCEditorSettings;
            EditorGUILayout.EndHorizontal();

            if (_settings == null)
            {
                GUILayout.Label("Settings are not selected");
                if (GUILayout.Button("Find")) SetDefaultSettings();
                return;
            }
        
            // draw settings UI
            _settingsGUI = new CustomEditorGUI(_settings, false);
            _settingsGUI.OnInspectorGUI();
        
            // draw spout receiver controls
            EditorGUI.indentLevel++;
        
            GUILayout.Label("Spout Receiver controls",  EditorStyles.boldLabel);
        
            if (EditorApplication.isPlaying)
            {
                EnsureSpoutReceiversCreated();
        
                if (_spoutReceivers == null || _spoutReceivers.Length <= 0)
                {
                    GUILayout.Label("There are no spout receivers found");
                    return;
                }

                EnsureCustomGUIsCreated();

                EditorGUILayout.BeginScrollView(_spoutReceiversScrollPos);
                foreach (var customEditorGUI in _customGUIs)
                    customEditorGUI?.OnInspectorGUI();
                EditorGUILayout.EndScrollView();
            }
            else
            {
                GUILayout.Label("Controls are not available until you enter playmode.");
            }
        }

        private void EnsureSpoutReceiversCreated()
        {
            // Get all spout receivers
            if (_spoutReceivers == null || _spoutReceivers.Length <= 0)
                _spoutReceivers = FindObjectsOfType<SpoutReceiver>();
        }
    
        private void EnsureCustomGUIsCreated()
        {
            // Initialize all receivers
            if (_customGUIs == null || _customGUIs.Length != _spoutReceivers.Length)
            {
                _customGUIs = new CustomEditorGUI[_spoutReceivers.Length];

                for (var i = 0; i < _spoutReceivers.Length; i++)
                    _customGUIs[i] = new CustomEditorGUI(_spoutReceivers[i]);
            }
        }
    
    }
}
#endif