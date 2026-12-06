using System;
using System.Collections.Generic;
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

    public event EventHandler<OnStateChangedEventArgs> OnStateChanged;
    public class OnStateChangedEventArgs : EventArgs
    {
        public GhostState ghostState;
    }
    public event EventHandler<OnEnteringAndExitingSpawnEventArgs> OnEnteringAndExitingSpawn;
    public class OnEnteringAndExitingSpawnEventArgs : EventArgs
    {
        public Vector3 direction;
    }
    public event EventHandler OnGhostRevive;

    [SerializeField] protected Transform favoriteCorner;
    [SerializeField] private Transform spawnDoor;
    [SerializeField] private Transform insideSpawn;
    [SerializeField] private Transform ghostVisual;
    [SerializeField] private bool startInSpawn;
    [SerializeField] private Vector3Int startDirectionInSpawn;
    [SerializeField] private int pelletCountToExit;

    protected Vector3Int targetPosition;
    private GhostState ghostState;
    private GhostPathfindingLogic ghostPathfindingLogic;
    private GridMovement gridMovement;
    private Vector2Int inputVector;
    private bool forcedReverse = false;
    private enum DeadPhase { ReturingToSpawn, EnteringSpawn, ExitingSpawn }
    private DeadPhase deadPhase = DeadPhase.ReturingToSpawn;
    private Vector3 defaultVisualPosition = new Vector3(.5f, .5f, 0);
    private bool isCenterInSpawn = false;
    private bool isInSpawn = false;
    private bool haveEnoughPellets = false;

    private void Awake()
    {
        ghostPathfindingLogic = GetComponent<GhostPathfindingLogic>();
        gridMovement = GetComponent<GridMovement>();

        if (startInSpawn)
        {
            isInSpawn = true;
        }
    }

    protected virtual void Start()
    {
        GameManager.Instance.OnGhostStateChanged += GameManager_OnGhostStateChanged;
        Pacman.Instance.OnPelletEaten += Pacman_OnPelletEaten;
    }

    private void Pacman_OnPelletEaten(object sender, Pacman.OnPelletEatenEventArgs e)
    {
        if (!haveEnoughPellets)
        {
            if (pelletCountToExit <= e.pellets)
            {
                haveEnoughPellets = true;
            }
        }
    }

    private void GameManager_OnGhostStateChanged(object sender, GameManager.OnGhostStateChangedEventArgs e)
    {
        if (ghostState == GhostState.Dead) { return; }

        ghostState = e.ghostStateEventArgs;

        OnStateChanged?.Invoke(this, new OnStateChangedEventArgs
        {
            ghostState = ghostState
        });

        if (!isInSpawn)
        {
            forcedReverse = true;
            SetGhostSpeed();
        }
    }

    private void Update()
    {
        if (GameManager.Instance.GetGameState() != GameManager.GameState.Playing) { return; }

        if (!isInSpawn)
        {
            GhostBehavior();
        }
        else
        {
            InsideSpawnLogic();
        }
    }

    public GhostState GetCurrentGhostState()
    {
        return ghostState;
    }

    public void Die()
    {
        ghostState = GhostState.Dead;
        forcedReverse = true;

        deadPhase = DeadPhase.ReturingToSpawn;

        SetGhostSpeed();

        OnStateChanged?.Invoke(this, new OnStateChangedEventArgs
        {
            ghostState = ghostState
        });
    }

    public GridMovement GetGhostGridMovement()
    {
        return gridMovement;
    }

    protected virtual void SetChaseTarget()
    {
        targetPosition = Vector3Int.zero;
    }

    private void GhostBehavior()
    {
        switch (ghostState)
        {
            case GhostState.Chase:
                SetChaseTarget();
                MoveLogic(targetPosition);
                break;
            case GhostState.Scatter:
                MoveLogic(Vector3Int.RoundToInt(favoriteCorner.position));
                break;
            case GhostState.Frighten:
                RandomizeMoveLogic();
                break;
            case GhostState.Dead:
                DeadLogic();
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
            int index = UnityEngine.Random.Range(0, inputList.Count);
            inputVector = inputList[index];
        }

        gridMovement.HandleGridMovement(inputVector);
    }

    private void AlternatingMoveLogic()
    {
        if (transform.position == gridMovement.GetTargetTile())
        {
            inputVector = ghostPathfindingLogic.CalculateAlternatingUpDownInput(Vector3Int.RoundToInt(transform.position), startDirectionInSpawn);
        }

        gridMovement.HandleGridMovement(inputVector);
    }

    private void DeadLogic()
    { 
        switch(deadPhase)
        {
            case DeadPhase.ReturingToSpawn:
                Vector3Int targetPosition = Vector3Int.RoundToInt(spawnDoor.position);
                MoveLogic(targetPosition);

                if (transform.position == spawnDoor.position)
                {
                    deadPhase = DeadPhase.EnteringSpawn;
                }
                break;
            case DeadPhase.EnteringSpawn:
                MoveInsideSpawn();
                break;
            case DeadPhase.ExitingSpawn:
                MoveOutsideSpawn();
                break;
        }
    }

    private void InsideSpawnLogic()
    {
        if (haveEnoughPellets)
        {
            MoveOutsideSpawn();
        }
        else
        {
            AlternatingMoveLogic();
        }
    }

    private void MoveInsideSpawn()
    {
        // Align the ghost visual with the spawn door
        ghostVisual.localPosition = new Vector3(0, .5f, 0);

        float moveSpeed = 5;
        transform.position = Vector3.MoveTowards(transform.position, insideSpawn.position, moveSpeed * Time.deltaTime);

        OnEnteringAndExitingSpawn?.Invoke(this, new OnEnteringAndExitingSpawnEventArgs
        {
            direction = Vector3.down
        });

        if (transform.position == insideSpawn.position)
        {
            deadPhase = DeadPhase.ExitingSpawn;

            if (ghostState == GhostState.Dead)
            {
                OnGhostRevive?.Invoke(this, EventArgs.Empty);
            }
        }
    }

    private void MoveOutsideSpawn()
    {
        if (transform.position == insideSpawn.position)
        {
            isCenterInSpawn = true;
        }

        float moveSpeed = 5;
        if (isCenterInSpawn)
        {
            transform.position = Vector3.MoveTowards(transform.position, spawnDoor.position, moveSpeed * Time.deltaTime);

            OnEnteringAndExitingSpawn?.Invoke(this, new OnEnteringAndExitingSpawnEventArgs
            {
                direction = Vector3.up
            });
        }
        else
        {
            transform.position = Vector3.MoveTowards(transform.position, insideSpawn.position, moveSpeed * Time.deltaTime);

            Vector3 direction = Vector3.zero;
            if (transform.position.x > insideSpawn.position.x)
            {
                direction = Vector3.left;
            }
            else
            {
                direction = Vector3.right;
            }
            OnEnteringAndExitingSpawn?.Invoke(this, new OnEnteringAndExitingSpawnEventArgs
            {
                direction = direction
            });
        }

        if (transform.position == spawnDoor.position)
        {
            ghostVisual.localPosition = defaultVisualPosition;
            gridMovement.ResetGridMovement();
            isInSpawn = false;
            isCenterInSpawn = false;
            SetGhostSpeed();

            deadPhase = DeadPhase.ReturingToSpawn;

            if (ghostState != GhostState.Frighten)
            {
                SetGhostStateToCurrentGhostState();
            }
        }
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

    private void SetGhostStateToCurrentGhostState()
    {
        ghostState = GameManager.Instance.GetCurrentGhostState();
        SetGhostSpeed();
        OnStateChanged?.Invoke(this, new OnStateChangedEventArgs
        {
            ghostState = ghostState
        });
    }

    private void OnDestroy()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnGhostStateChanged -= GameManager_OnGhostStateChanged;
        }
        if (Pacman.Instance != null)
        {
            Pacman.Instance.OnPelletEaten -= Pacman_OnPelletEaten;
        }
    }
}
