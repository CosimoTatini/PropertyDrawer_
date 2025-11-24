using UnityEngine;
using UnityEditor;

[CustomPropertyDrawer(typeof(CommentAttribute))]
public class CommentDrawer : PropertyDrawer
{
    private const float _padding = 5f;   

    public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
    {
        CommentAttribute commentAttribute = (CommentAttribute)attribute;
        
        float width=  EditorGUIUtility.currentViewWidth>0 ? EditorGUIUtility.currentViewWidth : 300f;

        float helpBoxHeight= EditorStyles.helpBox.CalcHeight(new GUIContent(commentAttribute.comment), width);

        return helpBoxHeight+ _padding+ EditorGUI.GetPropertyHeight(property, label);
    }

    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        CommentAttribute commentAttribute = (CommentAttribute)attribute;

        float helpBoxHeight= EditorStyles.helpBox.CalcHeight(new GUIContent(commentAttribute.comment), position.width);

        Rect helpBox = new Rect(position.x, position.y, position.width, helpBoxHeight);

        Rect propertyRect = new Rect(position.x, position.y + helpBoxHeight + _padding, position.width,position.height-helpBoxHeight-_padding);

        EditorGUI.HelpBox(helpBox, commentAttribute.comment, MessageType.Info);

        EditorGUI.PropertyField(propertyRect, property, label,true);
    }
    
}
