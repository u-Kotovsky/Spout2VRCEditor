#if UNITY_EDITOR && !UDONSHARP_COMPILER
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEditor;
using Object = UnityEngine.Object;

namespace Spout2VRCEditor
{
    public class Spout2VRCEditorSettings : MonoBehaviour
    {
        [SerializeField]
        public List<Pipe> pipes = new List<Pipe>();
        
        [SerializeField]
        public List<GameObject> activeSpoutObjects = new List<GameObject>();

        public static Spout2VRCEditorSettings GetSettingsInScene()
        {
            var objects = Object.FindObjectsOfType<Spout2VRCEditorSettings>(true);
            return objects.FirstOrDefault();
        }
    }

    [CustomEditor(typeof(Spout2VRCEditorSettings))]
    public class Spout2VRCEditorSettings_Editor : Editor
    {
        private Vector2 _scrollPos;
        private bool _foldout;
        private bool _foldout1 = true;
        
        public override void OnInspectorGUI()
        {
            #region Default Inspector foldout
            _foldout = EditorGUILayout.Foldout(_foldout, "Default Inspector");
            if (_foldout)
            {
                EditorGUI.indentLevel++;
                DrawDefaultInspector();
                EditorGUI.indentLevel--;
            }
            EditorGUILayout.EndFoldoutHeaderGroup();
            #endregion
        
            var component = target as Spout2VRCEditorSettings;
            if (component == null)
            {
                GUILayout.Label("Asset is null");
                return;
            }

            #region Pipes foldout
            _foldout1 = EditorGUILayout.BeginFoldoutHeaderGroup(_foldout1, "Pipes");
            if (_foldout1)
            {
                EditorGUILayout.BeginScrollView(_scrollPos);
                EditorGUI.indentLevel++;

                for (int i = 0; i < component.pipes.Count; i++)
                {
                    //string title = asset.pipes[i].renderTexture == null ? $"Element {i}" : asset.pipes[i].renderTexture.name; 

                    /*if (asset.pipes[i].visible)
                    {*/
                    EditorGUILayout.BeginHorizontal("box");
                    //if (GUILayout.Button(">", GUILayout.Width(20))) asset.pipes[i].visible = false;
                    component.pipes[i].OnInspectorGUI();
                    if (GUILayout.Button("-", GUILayout.MaxWidth(20))) component.pipes.RemoveAt(i);
                    EditorGUILayout.EndHorizontal();
                    /*}
                    else
                    {
                        if (GUILayout.Button($"{title}"))
                        {
                            asset.pipes[i].visible = true;
                        }
                    }*/
                }
                EditorGUI.indentLevel--;
                EditorGUILayout.EndScrollView();
            }
            EditorGUILayout.EndFoldoutHeaderGroup();
            #endregion
        
            if (GUILayout.Button("Add")) component.pipes.Add(new Pipe());
        }

    }
}
#endif