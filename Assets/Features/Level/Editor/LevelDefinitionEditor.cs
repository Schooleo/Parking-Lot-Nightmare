using Assets.Features.Level.Scripts;
using UnityEditor;
using UnityEngine;

namespace Assets.Features.Level.Editor
{
    [CustomEditor(typeof(LevelDefinition))]
    public class LevelDefinitionEditor : UnityEditor.Editor
    {
        private readonly int _minW = 1;
        private readonly int _minH = 1;
        private readonly int _minBC = 3;

        private readonly float _margin = 10f;
        private readonly float _cellMaxSize = 100f;
        private readonly float _cellMinSize = 20f;

        private readonly float _labelSpacing = 4f;
        private readonly float _sectionSpacing = 20f;
        private readonly float _columnSpacing = 3f;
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
            SerializedProperty barCapacity = serializedObject.FindProperty("_barCapacity");
            SerializedProperty cells = serializedObject.FindProperty("_cells");

            EditorGUILayout.LabelField("Level Configuration", _labelStyle);
            EditorGUILayout.Space(_labelSpacing, true);

            EditorGUILayout.PropertyField(index);
            EditorGUILayout.PropertyField(width);
            EditorGUILayout.PropertyField(height);
            EditorGUILayout.PropertyField(barCapacity);

            int w = Mathf.Max(_minW, width.intValue);
            int h = Mathf.Max(_minH, height.intValue);
            int bc = Mathf.Max(_minBC, barCapacity.intValue);

            width.intValue = w;
            height.intValue = h;
            barCapacity.intValue = bc;

            cells.arraySize = h * w;

            EditorGUILayout.Space(_sectionSpacing, true);
            EditorGUILayout.LabelField("Level Construction", _labelStyle);
            EditorGUILayout.Space(_labelSpacing, true);

            float cellSize = CalculateCellSize(w);

            for (int y = h - 1; y >= 0; y--)
            {
                EditorGUILayout.BeginHorizontal();

                for (int x = 0; x < w; x++)
                {
                    int idx = y * w + x;

                    DrawCell(
                        cells.GetArrayElementAtIndex(idx),
                        cellSize
                    );

                    if (x != w - 1)
                    {
                        EditorGUILayout.Space(_columnSpacing, false);
                    }
                }

                EditorGUILayout.EndHorizontal();
                EditorGUILayout.Space(_rowSpacing, true);
            }

            serializedObject.ApplyModifiedProperties();
        }

        private float CalculateCellSize(int cols)
        {
            float viewWidth = EditorGUIUtility.currentViewWidth - _margin * 2f;
            float cellSize = (viewWidth - _columnSpacing * (cols - 1)) / cols;

            return Mathf.Clamp(cellSize, _cellMinSize, _cellMaxSize);
        }

        private void DrawCell(SerializedProperty cell, float size)
        {
            EditorGUILayout.BeginVertical(GUILayout.Width(size));

            Rect imageRect = GUILayoutUtility.GetRect(
                size, size,
                GUILayout.Width(size),
                GUILayout.Height(size)
            );

            EditorGUI.DrawRect(imageRect, new(0f, 0f, 0f, 0.2f));

            CellDefinition definition = cell.objectReferenceValue as CellDefinition;

            if (definition != null && definition.Sprite != null)
            {
                Texture2D preview = AssetPreview.GetAssetPreview(definition.Sprite);

                if (preview != null)
                {
                    GUI.DrawTexture(imageRect, preview, ScaleMode.ScaleToFit);
                }
                else if (AssetPreview.IsLoadingAssetPreview(definition.Sprite.GetEntityId()))
                {
                    Repaint();
                }
            }

            EditorGUILayout.EndVertical();

            HandleDragAndDrop(imageRect, cell);
            HandleClearCell(imageRect, cell);
        }

        private void HandleClearCell(Rect rect, SerializedProperty cell)
        {
            Event evt = Event.current;

            if (evt.type == EventType.ContextClick && rect.Contains(evt.mousePosition))
            {
                cell.objectReferenceValue = null;
                evt.Use();
            }
        }

        private void HandleDragAndDrop(Rect rect, SerializedProperty cell)
        {
            Event evt = Event.current;

            if (rect.Contains(evt.mousePosition) == false) return;
            if (evt.type != EventType.DragPerform && evt.type != EventType.DragUpdated) return;

            Object[] objs = DragAndDrop.objectReferences;
            if (objs.Length != 1 || objs[0] is not CellDefinition definition)
            {
                DragAndDrop.visualMode = DragAndDropVisualMode.Rejected;
                evt.Use();
                return;
            }

            DragAndDrop.visualMode = DragAndDropVisualMode.Copy;

            if (evt.type == EventType.DragPerform)
            {
                DragAndDrop.AcceptDrag();

                cell.objectReferenceValue = definition;
            }

            evt.Use();
        }
    }
}