#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(TraitEquipper))]
public class TraitEquipperEditor : Editor
{
    private TraitDefinition _traitToEquip;

    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();

        if (!Application.isPlaying) return;

        EditorGUILayout.Space();

        EditorGUILayout.LabelField("Equipper", EditorStyles.boldLabel);

        _traitToEquip = EditorGUILayout.ObjectField("Trait To Equip", _traitToEquip, typeof(TraitDefinition), false) as TraitDefinition;

        if (GUILayout.Button("Equip"))
        {
            var casted = (TraitEquipper)target;
            casted.EquipTrait(_traitToEquip.ID);
        }
    }
}
#endif