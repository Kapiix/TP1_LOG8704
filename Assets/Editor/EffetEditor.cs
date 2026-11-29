using System;
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(EffetsConteneur))]
public class EffetEditor : Editor
{
    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        SerializedProperty iterator = serializedObject.GetIterator();

        bool enterChildren = true;

        while (iterator.NextVisible(enterChildren))
        {
            enterChildren = false;

            if (iterator.name == "m_Script")
            {
                GUI.enabled = false;
                EditorGUILayout.PropertyField(iterator);
                GUI.enabled = true;
            }
            else if (iterator.name == "effets")
            {
                DrawEffectList(iterator);
            }
            else
            {
                EditorGUILayout.PropertyField(iterator, true);
            }
        }

        serializedObject.ApplyModifiedProperties();
    }

    private void DrawEffectList(SerializedProperty list)
    {
        EditorGUILayout.Space(5);
        EditorGUILayout.LabelField("Effects", EditorStyles.boldLabel);

        for (int i = 0; i < list.arraySize; i++)
        {
            SerializedProperty effect = list.GetArrayElementAtIndex(i);
            DrawEffect(effect, i);
        }

        DrawAddButton(list, "Add Effect");
    }

    private void DrawEffect(SerializedProperty effect, int index)
    {
        EditorGUILayout.BeginVertical(EditorStyles.helpBox);
        EditorGUILayout.BeginHorizontal();

        string typeName = effect.managedReferenceValue != null ? effect.managedReferenceValue.GetType().Name : "Missing Effect";
        effect.isExpanded = EditorGUILayout.Foldout( effect.isExpanded, $"{index}: {typeName}", true);
        if (GUILayout.Button("X", GUILayout.Width(25)))
        {
            DeleteEffect(effect);
            EditorGUILayout.EndHorizontal();
            EditorGUILayout.EndVertical();
            return;
        }

        EditorGUILayout.EndHorizontal();
        if (effect.isExpanded && effect.managedReferenceValue != null)
        {
            EditorGUI.indentLevel++;
            DrawEffectFields(effect);
            SerializedProperty children = effect.FindPropertyRelative("enfants");

            if (children != null)
            {
                EditorGUILayout.Space(5);
                EditorGUILayout.LabelField(
                    "Child Effects",
                    EditorStyles.boldLabel
                );

                for (int i = 0; i < children.arraySize; i++)
                {
                    DrawEffect(children.GetArrayElementAtIndex(i), i);
                }
                DrawAddButton(children, "Add Child Effect");
            }
            EditorGUI.indentLevel--;
        }
        EditorGUILayout.EndVertical();
    }

    private void DrawEffectFields(SerializedProperty effect)
    {
        SerializedProperty iterator = effect.Copy();
        SerializedProperty end = effect.GetEndProperty();

        bool enterChildren = true;

        while (iterator.NextVisible(enterChildren) && !SerializedProperty.EqualContents(iterator, end))
        {
            enterChildren = false;
            if (iterator.depth != effect.depth + 1)
                continue;
            // Children are drawn recursively.
            if (iterator.name == "enfants")
                continue;
            EditorGUILayout.PropertyField(iterator, true);
        }
    }

    private void DrawAddButton(SerializedProperty list, string buttonLabel)
    {
        if (!GUILayout.Button(buttonLabel))
            return;
        GenericMenu menu = new GenericMenu();
        string propertyPath = list.propertyPath;
        var types = TypeCache.GetTypesDerivedFrom<EffetBase>();
        foreach (Type type in types)
        {
            if (type.IsAbstract || type.IsGenericType)
                continue;
            menu.AddItem(new GUIContent(type.Name), false, () => AddEffect(propertyPath, type));
        }
        menu.ShowAsContext();
    }

    private void AddEffect(string propertyPath, Type type)
    {
        serializedObject.Update();
        SerializedProperty list = serializedObject.FindProperty(propertyPath);

        int index = list.arraySize;
        list.arraySize++;

        SerializedProperty element = list.GetArrayElementAtIndex(index);

        element.managedReferenceValue = Activator.CreateInstance(type);

        serializedObject.ApplyModifiedProperties();
    }

    private void DeleteEffect(SerializedProperty effect)
    {
        string path = effect.propertyPath;

        serializedObject.Update();

        SerializedProperty property = serializedObject.FindProperty(path);

        if (property != null)
        {
            var listPath = path.Substring(
                0,
                path.LastIndexOf(".Array.data[")
            );

            var indexStart = path.LastIndexOf("[") + 1;
            var indexEnd = path.LastIndexOf("]");

            int index = int.Parse(
                path.Substring(indexStart, indexEnd - indexStart)
            );

            SerializedProperty list =
                serializedObject.FindProperty(listPath);

            list.DeleteArrayElementAtIndex(index);
        }

        serializedObject.ApplyModifiedProperties();
    }
}
