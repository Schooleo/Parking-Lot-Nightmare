using Assets.Features.Level.Scripts;
using UnityEditor;
using UnityEngine;

namespace Assets.Features.Level.Editor
{
    [CustomEditor(typeof(LevelDefinition))]
    public class LevelDefinitionEditor : UnityEditor.Editor
    {
        private readonly float _cellMaxW = 60f;
        private readonly float _cellH = 30f;

        private readonly float _labelSpacing = 4f;
        private readonly float _sectionSpacing = 20f;
        private readonly float _rowSpacing = 3f;

        public override void OnInspectorGUI()
        {
            GUIStyle _labelStyle = new()
            {
                fontSize = 15,
                fontStyle = FontStyle.Bold,
            };
            _labelStyle.normal.textColor = Color.white;

            SerializedProperty index = serializedObject.FindProperty("_index");
            SerializedProperty width = serializedObject.FindProperty("_width");
            SerializedProperty height = serializedObject.FindProperty("_height");
            SerializedProperty cells = serializedObject.FindProperty("_cells");

            EditorGUILayout.LabelField("Level Configuration", _labelStyle);
            EditorGUILayout.Space(_labelSpacing, true);

            EditorGUILayout.PropertyField(index);
            EditorGUILayout.PropertyField(width);
            EditorGUILayout.PropertyField(height);

            int w = Mathf.Max(1, width.intValue);
            int h = Mathf.Max(1, height.intValue);

            width.intValue = w;
            height.intValue = h;

            cells.arraySize = h * w;

            EditorGUILayout.Space(_sectionSpacing, true);
            EditorGUILayout.LabelField("Level Construction", _labelStyle);
            EditorGUILayout.Space(_labelSpacing, true);

            for (int y = h - 1; y >= 0; y--)
            {
                EditorGUILayout.BeginHorizontal();

                for (int x = 0; x < w; x++)
                {
                    int idx = y * w + x;

                    EditorGUILayout.PropertyField(
                        cells.GetArrayElementAtIndex(idx),
                        GUIContent.none,
                        GUILayout.MaxWidth(_cellMaxW),
                        GUILayout.Height(_cellH),
                        GUILayout.ExpandWidth(true)
                    );
                }

                EditorGUILayout.EndHorizontal();
                EditorGUILayout.Space(_rowSpacing, true);
            }

            serializedObject.ApplyModifiedProperties();
        }
    }
}