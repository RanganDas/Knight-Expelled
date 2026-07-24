using UnityEngine;

public class Ladder : MonoBehaviour
{
    [Header("Exit Points")]
    [Tooltip("Place a child empty GameObject slightly onto the platform at the top of the ladder.")]
    public Transform topExitPoint;

    [Tooltip("Place a child empty GameObject at the bottom floor level.")]
    public Transform bottomExitPoint;


}