using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Ghost : MonoBehaviour
{
    public enum GhostState
    {
        Scatter,
        Chase,
        Frighten,
        Dead,
    }

    [SerializeField] private Transform favoriteCorner;
    [SerializeField] private Transform spawnDoor;

    private GhostState ghostState;
    private GhostPathfindingLogic ghostPathfindingLogic;
    private GridMovement gridMovement;
    private Vector2Int inputVector;
    private bool forcedReverse = false;

    private void Awake()
    {
        ghostPathfindingLogic = GetComponent<GhostPathfindingLogic>();
        gridMovement = GetComponent<GridMovement>();
    }

    private void Start()
    {
        GameManager.Instance.OnStateChanged += GameManager_OnStateChanged;
    }

    private void GameManager_OnStateChanged(object sender, GameManager.OnStateChangedEventArgs e)
    {
        if (ghostState != GhostState.Dead)
        {
            ghostState = e.ghostStateEventArgs;
        }

        forcedReverse = true;

        SetGhostSpeed();
    }

    private void Update()
    {
        GhostBehavior();
    }

    public GhostState GetCurrentGhostState()
    {
        return ghostState;
    }

    public void Die()
    {
        ghostState = GhostState.Dead;
        forcedReverse = true;

        SetGhostSpeed();
    }

    private void GhostBehavior()
    {
        Vector3Int targetPosition = Vector3Int.zero;
        switch (ghostState)
        {
            case GhostState.Chase:
                targetPosition = Pacman.Instance.GetVector3IntPacmanPosition();
                MoveLogic(targetPosition);
                break;
            case GhostState.Scatter:
                targetPosition = Vector3Int.RoundToInt(favoriteCorner.position);
                MoveLogic(targetPosition);
                break;
            case GhostState.Frighten:
                RandomizeMoveLogic();
                break;
            case GhostState.Dead:
                targetPosition = Vector3Int.RoundToInt(spawnDoor.position);
                MoveLogic(targetPosition);
                break;
        }
    }

    private void MoveLogic(Vector3Int targetPosition)
    {
        CheckForcedReverse();

        if (transform.position == gridMovement.GetTargetTile())
        {
            inputVector = ghostPathfindingLogic.CalculateNextInput(Vector3Int.RoundToInt(transform.position), targetPosition);
        }

        gridMovement.HandleGridMovement(inputVector);
    }

    private void RandomizeMoveLogic()
    {
        CheckForcedReverse();

        if (transform.position == gridMovement.GetTargetTile())
        {
            List<Vector2Int> inputList = ghostPathfindingLogic.CalculateRandomInputs(Vector3Int.RoundToInt(transform.position));
            int index = Random.Range(0, inputList.Count);
            inputVector = inputList[index];
        }

        gridMovement.HandleGridMovement(inputVector);
    }

    private void CheckForcedReverse()
    {
        if (forcedReverse)
        {
            gridMovement.ReverseCurrentMovement();
            forcedReverse = false;
        }
    }

    private void SetGhostSpeed()
    {
        switch (ghostState)
        {
            case GhostState.Chase:
                gridMovement.SetMoveSpeed(5f);
                break;
            case GhostState.Scatter:
                gridMovement.SetMoveSpeed(5f);
                break;
            case GhostState.Frighten:
                gridMovement.SetMoveSpeed(2.5f);
                break;
            case GhostState.Dead:
                gridMovement.SetMoveSpeed(10f);
                break;
        }
    }

    private void OnDestroy()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnStateChanged -= GameManager_OnStateChanged;
        }
    }
}
