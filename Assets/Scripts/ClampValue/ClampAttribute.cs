using UnityEngine;

public class ClampAttribute : PropertyAttribute
{
    public float Min { get; private set; }

    public float Max { get; private set; }

    public ClampAttribute(float min, float max)
    {
        Min = min;
        Max = max;
    }
}
