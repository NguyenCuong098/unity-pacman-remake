using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class GhostPathfindingLogic : MonoBehaviour
{
    private Vector2Int[] possibleInputs = { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right };
    private GridMovement gridMovement;

    private void Awake()
    {
        gridMovement = GetComponent<GridMovement>();
    }

    public Vector2Int CalculateNextInput(Vector3Int startingPosition, Vector3Int targetPosition)
    {
        float minDistance = float.MaxValue;
        Vector2Int inputVector = Vector2Int.zero;

        for (int i = 0; i < possibleInputs.Length; i++)
        {
            Vector3Int possibleDirection = new Vector3Int(possibleInputs[i].x, possibleInputs[i].y, 0);
            Vector3Int possiblePosition = startingPosition + possibleDirection;

            if (IsReversingDirection(possibleDirection)) { continue; }
            if (!gridMovement.IsTileWalkable(possiblePosition)) { continue; }

            Vector3 vectorToTargetPosition = targetPosition - possiblePosition;
            float distanceToTargetPosition = vectorToTargetPosition.sqrMagnitude;

            if (distanceToTargetPosition < minDistance)
            {
                inputVector = possibleInputs[i];
                minDistance = distanceToTargetPosition;
            }
        }

        return inputVector;
    }

    public List<Vector2Int> CalculateRandomInputs(Vector3Int startingPosition)
    {
        List<Vector2Int> inputList = new List<Vector2Int>();

        for (int i = 0; i < possibleInputs.Length; i++)
        {
            Vector3Int possibleDirection = new Vector3Int(possibleInputs[i].x, possibleInputs[i].y, 0);
            Vector3Int possiblePosition = startingPosition + possibleDirection;

            if (IsReversingDirection(possibleDirection)) { continue; }
            if (!gridMovement.IsTileWalkable(possiblePosition)) { continue; }

            inputList.Add(possibleInputs[i]);
        }

        return inputList;
    }

    public Vector2Int CalculateAlternatingUpDownInput(Vector3Int startingPosition, Vector3Int startingDirection)
    {
        Vector3Int moveDirection = gridMovement.GetCurrentMoveDirection();

        if (moveDirection != Vector3Int.up && moveDirection != Vector3Int.down)
        {
            return new Vector2Int(startingDirection.x, startingDirection.y);
        }

        Vector3Int nextPosition = startingPosition + moveDirection;

        if (!gridMovement.IsTileWalkable(nextPosition))
        {
            moveDirection = -moveDirection;
        }

        return new Vector2Int(moveDirection.x, moveDirection.y);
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