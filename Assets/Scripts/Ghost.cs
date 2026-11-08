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
        ghostState = e.ghostStateEventArgs;
        forcedReverse = true;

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
        Debug.Log(ghostState);
    }

    private void Update()
    {
        GhostBehavior();
    }

    private void GhostBehavior()
    {
        Vector3Int targetPosition = Vector3Int.zero;
        switch (ghostState)
        {
            case GhostState.Chase:
                targetPosition = Pacman.Instance.GetVector3IntPacmanPosition();
                ChaseLogic(targetPosition);
                break;
            case GhostState.Scatter:
                targetPosition = Vector3Int.RoundToInt(favoriteCorner.position);
                ScatterLogic(targetPosition);
                break;
            case GhostState.Frighten:
                FrightenLogic();
                break;
            case GhostState.Dead:

                break;
        }
    }

    private void ChaseLogic(Vector3Int targetPosition)
    {
        CheckForcedReverse();

        if (transform.position == gridMovement.GetTargetTile())
        {
            inputVector = ghostPathfindingLogic.CalculateNextInput(Vector3Int.RoundToInt(transform.position), targetPosition);
        }
        gridMovement.HandleGridMovement(inputVector);
    }

    private void ScatterLogic(Vector3Int targetPosition)
    {
        CheckForcedReverse();

        if (transform.position == gridMovement.GetTargetTile())
        {
            inputVector = ghostPathfindingLogic.CalculateNextInput(Vector3Int.RoundToInt(transform.position), targetPosition);
        }
        gridMovement.HandleGridMovement(inputVector);
    }

    private void FrightenLogic()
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

    private void OnDestroy()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnStateChanged -= GameManager_OnStateChanged;
        }
    }
}
