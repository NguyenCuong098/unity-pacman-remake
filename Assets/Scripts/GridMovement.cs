using TMPro;
using UnityEngine;
using UnityEngine.Tilemaps;

public class GridMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    
    private Vector3Int currectMoveDirection;
    private Vector3Int nextMoveDirection;
    private Vector3Int targetPosition;

    private void Awake()
    {
        targetPosition = Vector3Int.RoundToInt(transform.position);
    }

    public void HandleGridMovement(Vector2Int inputDirection)
    {
        if (transform.position == targetPosition)
        {
        
            nextMoveDirection = new Vector3Int(inputDirection.x, inputDirection.y, 0);
            Vector3 nextPosition = transform.position + nextMoveDirection;

            if (IsTileWalkable(nextPosition))
            {
                targetPosition = Vector3Int.RoundToInt(nextPosition);
                currectMoveDirection = nextMoveDirection;
            }
            else
            {
                nextPosition = transform.position + currectMoveDirection;

                if (!IsTileWalkable(nextPosition))
                {
                    nextPosition = Vector3Int.RoundToInt(transform.position);
                }

                targetPosition = Vector3Int.RoundToInt(nextPosition);
            }
        }

        transform.position = Vector3.MoveTowards(transform.position, targetPosition, moveSpeed * Time.deltaTime);
    }

    public bool IsTileWalkable(Vector3 tilePosition)
    {
        Tilemap wallTileMap = GameManager.Instance.GetWallTileMap();

        Vector3Int cellPosition = wallTileMap.WorldToCell(tilePosition);

        TileBase tile = wallTileMap.GetTile(cellPosition);
        if (tile == null)
        {
            return true;
        }
        return false;
    }

    public Vector3Int GetCurrentMoveDirection()
    {
        return currectMoveDirection;
    }

    public Vector3Int GetTargetPosition()
    {
        return targetPosition;
    }
}
