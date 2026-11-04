using UnityEngine;

public class Ghosts : MonoBehaviour
{
    private Vector2Int[] possibleDirections = { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right };
    private GridMovement gridMovement;

    private void Awake()
    {
        gridMovement = GetComponent<GridMovement>();
    }


}
