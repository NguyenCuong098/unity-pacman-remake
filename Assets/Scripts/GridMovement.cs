using System;
using UnityEngine;
using UnityEngine.Tilemaps;

public class GridMovement : MonoBehaviour
{
    public event EventHandler OnEntityMoved;

    [SerializeField] private float moveSpeed = 5f;
    
    private Vector3Int currectMoveDirection;
    private Vector3Int nextMoveDirection;
    private Vector3Int targetTile;
    private bool isMoving = false;

    private void Awake()
    {
        targetTile = Vector3Int.RoundToInt(transform.position);
    }

    public void HandleGridMovement(Vector2Int inputDirection)
    {
        if (transform.position == targetTile)
        {
        
            nextMoveDirection = new Vector3Int(inputDirection.x, inputDirection.y, 0);
            Vector3 nextTile = transform.position + nextMoveDirection;

            if (IsTileWalkable(nextTile))
            {
                targetTile = Vector3Int.RoundToInt(nextTile);
                currectMoveDirection = nextMoveDirection;

                if (currectMoveDirection != Vector3Int.zero)
                {
                    isMoving = true;
                }
            }
            else
            {
                nextTile = transform.position + currectMoveDirection;

                if (!IsTileWalkable(nextTile))
                {
                    nextTile = Vector3Int.RoundToInt(transform.position);
                    isMoving = false;
                }

                targetTile = Vector3Int.RoundToInt(nextTile);
            }

            OnEntityMoved?.Invoke(this, EventArgs.Empty);
        }

        transform.position = Vector3.MoveTowards(transform.position, targetTile, moveSpeed * Time.deltaTime);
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

    public Vector3Int GetTargetTile()
    {
        return targetTile;
    }

    public void ReverseCurrentMovement()
    {
        targetTile = targetTile - currectMoveDirection;
        currectMoveDirection = -currectMoveDirection;
    }

    public void SetMoveSpeed(float moveSpeed)
    {
        this.moveSpeed = moveSpeed;
    }

    public void ResetGridMovement()
    {
        targetTile = Vector3Int.RoundToInt(transform.position);
        currectMoveDirection = Vector3Int.zero;
    }

    public bool IsEntityMoving()
    {
        return isMoving;
    }
}
