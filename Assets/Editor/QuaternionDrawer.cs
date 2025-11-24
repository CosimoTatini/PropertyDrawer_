using JetBrains.Annotations;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;

[CustomPropertyDrawer(typeof(Quaternion))]
public class QuaternionDrawer : PropertyDrawer
{
    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        EditorGUI.BeginProperty(position, label, property);

        Quaternion currenQuaterion= property.quaternionValue;

        Vector3 euler = currenQuaterion.eulerAngles;

        EditorGUI.BeginChangeCheck();   

        Vector3 newEuler= EditorGUI.Vector3Field(position, label, euler);

        if (EditorGUI.EndChangeCheck())
        {
            Quaternion newQuaternion = Quaternion.Euler(newEuler);
            property.quaternionValue = newQuaternion;
        }
        EditorGUI.EndProperty();

    }

    public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
    {
        return EditorGUIUtility.singleLineHeight * (EditorGUIUtility.wideMode ? 1 : 2);
    }
}
