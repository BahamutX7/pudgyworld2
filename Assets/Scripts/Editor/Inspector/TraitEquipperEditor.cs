#if UNITY_EDITOR
using PurrNet.Prediction;
using System.Linq;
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
        var traitEquipper = (TraitEquipper)target;

        EditorGUILayout.Space();

        EditorGUILayout.LabelField("Equipper", EditorStyles.boldLabel);

        _traitToEquip = EditorGUILayout.ObjectField("Trait To Equip", _traitToEquip, typeof(TraitDefinition), false) as TraitDefinition;

        if (GUILayout.Button("Equip"))
        {
            if (_traitToEquip != null) traitEquipper.EquipTrait(_traitToEquip.ID);
        }

        if (traitEquipper.currentState.activeTraits == null || 
            traitEquipper.currentState.activeTraits.Count == 0 ||
            PredictionManager.Instance == null) return;

        EditorGUILayout.Space();

        EditorGUILayout.LabelField("Active Traits", EditorStyles.boldLabel);

        for (int i = traitEquipper.currentState.activeTraits.Count-1; i >= 0; i--)
        {
            var pair = traitEquipper.currentState.activeTraits.ElementAt(i);

            if (!pair.Value.HasValue) continue;

            DrawActiveTrait(pair.Key, pair.Value.Value);
        }
    }

    private void DrawActiveTrait(TraitType type, PredictedObjectID objectID)
    {
        if (!objectID.TryGetGameObject(PredictionManager.Instance, out GameObject gameObject)) return;

        EditorGUILayout.BeginHorizontal();

        // type label and object
        EditorGUI.BeginDisabledGroup(true);
        EditorGUILayout.ObjectField(type.ToString(), gameObject, typeof(GameObject), false);
        EditorGUI.EndDisabledGroup();

        // remove button
        if (GUILayout.Button("X", GUILayout.MaxWidth(EditorGUIUtility.singleLineHeight)))
        {
            var traitEquipper = (TraitEquipper)target;
            traitEquipper.RequestRemoveTraitOfType(type);
        }

        EditorGUILayout.EndHorizontal();
    }
}
#endif