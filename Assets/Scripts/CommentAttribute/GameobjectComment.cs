using UnityEngine;

public class GameobjectComment : MonoBehaviour
{
    [Header ("Player info")]

    [Comment ("This is player speed")]

    public float playerSpeed = 5.0f;

    [Comment ("This is player ID")]

    public int playerID = 1;

    [Comment ("This is player name")]

    public string playerName = "Gianfranco";

    [Comment ("This is player favourite color")]

    public Color playerColor = Color.blue;
}
