#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(Registry))]
public class AutoRegistryEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        GUILayout.Space(10);

        var reg = (Registry)target;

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
