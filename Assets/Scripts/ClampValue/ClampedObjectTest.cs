
using UnityEngine;

public class ClampedObjectTest : MonoBehaviour
{
    [Header("Health")]

    [Clamp(0, 100)]
    public int health = 100;

    [Header("Speed")]

    [Clamp(-1.0f, 1.0f)]
    public float normalSpeed = 0f;

    [Header("Error")]
    public string CharacterName= "Paolo";

    private void Start()
    {
        Debug.Log($"Health: {health}, Normal Speed: {normalSpeed}, Name: {name}");
    }
}
