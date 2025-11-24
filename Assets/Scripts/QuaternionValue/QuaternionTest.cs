using UnityEngine;

public class QuaternionTest : MonoBehaviour
{
    [Header("Rotation")]
    public Quaternion PlayerRotation;

    [Space]
    public Vector3 StandardRotation;


    private void Update()
    {
        transform.rotation= PlayerRotation;
    }

}
