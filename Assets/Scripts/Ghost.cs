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
        ghostState = e.ghostState;
    }

    private void Update()
    {
        GhostBehavior();
    }

    private void GhostBehavior()
    {
        switch (ghostState)
        {
            case GhostState.Chase:
                GhostLogic(Pacman.Instance.GetVector3IntPacmanPosition());
                Debug.Log(ghostState);
                break;
            case GhostState.Scatter:
                GhostLogic(Vector3Int.RoundToInt(favoriteCorner.position));
                Debug.Log(ghostState);
                break;
            case GhostState.Frighten:

                break;
            case GhostState.Dead:

                break;
        }
    }

    private void GhostLogic(Vector3Int targetPosition)
    {
        if (transform.position == gridMovement.GetTargetTile())
        {
            inputVector = ghostPathfindingLogic.CalculateNextInput(Vector3Int.RoundToInt(transform.position), targetPosition);
        }

        gridMovement.HandleGridMovement(inputVector);
    }
}
