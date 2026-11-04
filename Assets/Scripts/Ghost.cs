using UnityEngine;

public class Ghosts : MonoBehaviour
{
    private Vector2Int[] possibleInputs = { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right };
    private GridMovement gridMovement;
    private Vector2Int inputVector;

    private void Awake()
    {
        gridMovement = GetComponent<GridMovement>();
    }

    private void Update()
    {
        gridMovement.HandleGridMovement(inputVector);

        if (transform.position == gridMovement.GetTargetPosition())
        {
            CalculateNextPosition(Vector3Int.RoundToInt(transform.position));
        }
    }

    private void CalculateNextPosition(Vector3Int startingPosition)
    {
        float minDistance = float.MaxValue;

        for (int i = 0; i < possibleInputs.Length; i++)
        {
            Vector3Int possibleDirection = new Vector3Int(possibleInputs[i].x, possibleInputs[i].y, 0);
            Vector3Int possiblePosition = startingPosition + possibleDirection;

            if (IsReversingDirection(possibleDirection)) { continue; }
            if (!gridMovement.IsTileWalkable(possiblePosition)) { continue; }

            Vector3 vectorToPacman = Pacman.Instance.GetVector3IntPacmanPosition() - possiblePosition;
            float distanceToPacman = vectorToPacman.sqrMagnitude;

            if (distanceToPacman < minDistance)
            {
                inputVector = possibleInputs[i];
                minDistance = distanceToPacman;
            }
        }
    }

    private bool IsReversingDirection(Vector3 direction)
    {
        if (direction == -gridMovement.GetCurrentMoveDirection())
        {
            return true;
        }
        return false;
    }
}