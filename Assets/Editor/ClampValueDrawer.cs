using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;

[CustomPropertyDrawer(typeof(ClampAttribute))]
public class ClampValueDrawer : PropertyDrawer
{
   public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
   {
      ClampAttribute clamp = (ClampAttribute)attribute;

      EditorGUI.BeginProperty(position, label, property);

      if(property.propertyType == SerializedPropertyType.Integer)
      {
        int value= EditorGUI.IntField(position, label, property.intValue);

        property.intValue = Mathf.Clamp(value, (int)clamp.Min, (int)clamp.Max);

       
      }

      else if (property.propertyType == SerializedPropertyType.Float)
      {
        float value = EditorGUI.FloatField(position, label, property.floatValue);
        property.floatValue = Mathf.Clamp(value, clamp.Min, clamp.Max);
      }
      else
      {
        EditorGUI.LabelField(position, label.text, "Use Clamp with int or float.");
      }
       EditorGUI.EndProperty();

    }
}
