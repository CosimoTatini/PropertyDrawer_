using UnityEngine;

public class CommentAttribute : PropertyAttribute
{
    public readonly string comment;

    public CommentAttribute(string comment)
    {
        this.comment = comment;
    }
}
