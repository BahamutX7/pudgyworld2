using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(BaseObject), editorForChildClasses: true)]
public class BaseObjectEditor : Editor
{
    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();

        var obj = (BaseObject)target;
        if (obj == null) return;

        GUILayout.Label($"UID: {obj.UID}");
        GUILayout.Label($"Owner: {obj.Owner}");
    }
}
