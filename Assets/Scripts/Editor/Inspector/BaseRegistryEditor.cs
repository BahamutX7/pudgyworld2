#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(BaseRegistry), editorForChildClasses: true)]
public class BaseRegistryEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        GUILayout.Space(10);

        var reg = target as BaseRegistry;

        using (new EditorGUILayout.HorizontalScope())
        {
            if (GUILayout.Button("Rescan"))
            {
                reg.Rescan();
                Debug.Log($"Rescanned {reg.name}.");
            }
        }
    }
}
#endif
