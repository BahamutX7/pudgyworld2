using UnityEditor;
using UnityEngine;

[CustomPropertyDrawer(typeof(FishingStepDefinition))]
public class FishingStepDefinitionDrawer : PropertyDrawer
{
    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        var typeProp = property.FindPropertyRelative(FishingStepDefinition.Fields.TYPE);
        var durationRangeProp = property.FindPropertyRelative(FishingStepDefinition.Fields.DURATION_RANGE);
        var requiredClicksRangeProp = property.FindPropertyRelative(FishingStepDefinition.Fields.REQUIRED_CLICKS_RANGE);

        Rect typeRect = new Rect(position.x, position.y, position.width, EditorGUIUtility.singleLineHeight);
        Rect fieldRect = new Rect(position.x, position.y + EditorGUIUtility.singleLineHeight + EditorGUIUtility.standardVerticalSpacing, position.width, EditorGUIUtility.singleLineHeight);

        EditorGUI.BeginProperty(position, label, property);

        EditorGUI.PropertyField(typeRect, typeProp, label);
        
        switch ((FishingStepType)typeProp.enumValueIndex)
        {
            case FishingStepType.Idle:
            case FishingStepType.Hold:
                fieldRect.height = EditorGUI.GetPropertyHeight(durationRangeProp, true);
                EditorGUI.PropertyField(fieldRect, durationRangeProp, true);
                break;
            case FishingStepType.Struggle:
                fieldRect.height = EditorGUI.GetPropertyHeight(requiredClicksRangeProp, true);
                EditorGUI.PropertyField(fieldRect, requiredClicksRangeProp, true);
                break;
        }

        EditorGUI.EndProperty();
    }

    public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
    {
        var typeProp = property.FindPropertyRelative(FishingStepDefinition.Fields.TYPE);
        var durationRangeProp = property.FindPropertyRelative(FishingStepDefinition.Fields.DURATION_RANGE);
        var requiredClicksRangeProp = property.FindPropertyRelative(FishingStepDefinition.Fields.REQUIRED_CLICKS_RANGE);

        switch ((FishingStepType)typeProp.enumValueIndex)
        {
            case FishingStepType.Idle:
            case FishingStepType.Hold:
                return EditorGUIUtility.singleLineHeight + EditorGUIUtility.standardVerticalSpacing + EditorGUI.GetPropertyHeight(durationRangeProp, true);
            case FishingStepType.Struggle:
                return EditorGUIUtility.singleLineHeight + EditorGUIUtility.standardVerticalSpacing + EditorGUI.GetPropertyHeight(requiredClicksRangeProp, true);
            default:
                return base.GetPropertyHeight(property, label);
        }
    }
}
