using UnityEngine;
using UnityEngine.EventSystems;
using static Ghost;

public class GhostVisual : MonoBehaviour
{
    [SerializeField] private GameObject ghostSprite;
    [SerializeField] private GameObject eyesSprite;
    [SerializeField] private GameObject frightenGhostSprite;
    [SerializeField] private Sprite eyesUp;
    [SerializeField] private Sprite eyesDown;
    [SerializeField] private Sprite eyesRight;
    [SerializeField] private Sprite eyesLeft;

    private Ghost ghost;
    private GridMovement ghostGridMovement;
    private SpriteRenderer eyesSpriteRenderer;

    private void Awake()
    {
        eyesSpriteRenderer = eyesSprite.GetComponent<SpriteRenderer>();
        ghost = GetComponentInParent<Ghost>();
    }

    private void Start()
    {
        ghostGridMovement = ghost.GetGhostGridMovement();

        ghost.OnStateChanged += Ghost_OnStateChanged;
        ghost.OnGhostRevive += Ghost_OnGhostRevive;
        ghost.OnEnteringAndExitingSpawn += Ghost_OnEnteringAndExitingSpawn;
        ghostGridMovement.OnEntityMoved += GhostGridMovement_OnEntityMoved;
    }

    private void Ghost_OnEnteringAndExitingSpawn(object sender, OnEnteringAndExitingSpawnEventArgs e)
    {
        SetEyesDirection(e.direction);
    }

    private void Ghost_OnGhostRevive(object sender, System.EventArgs e)
    {
        ghostSprite.SetActive(true);
        eyesSprite.SetActive(true);
        frightenGhostSprite.SetActive(false);
    }

    private void Ghost_OnStateChanged(object sender, Ghost.OnStateChangedEventArgs e)
    {
        if (e.ghostState == Ghost.GhostState.Frighten)
        {
            ghostSprite.SetActive(false);
            eyesSprite.SetActive(false);
            frightenGhostSprite.SetActive(true);
        }
        else if (e.ghostState == Ghost.GhostState.Dead)
        {
            ghostSprite.SetActive(false);
            eyesSprite.SetActive(true);
            frightenGhostSprite.SetActive(false);
        }
        else
        {
            ghostSprite.SetActive(true);
            eyesSprite.SetActive(true);
            frightenGhostSprite.SetActive(false);
        }
    }

    private void GhostGridMovement_OnEntityMoved(object sender, System.EventArgs e)
    {
        if (ghostGridMovement.IsEntityMoving())
        {
            Vector3 moveDirection = ghostGridMovement.GetCurrentMoveDirection();

            SetEyesDirection(moveDirection);
        }
    }

    private void SetEyesDirection(Vector3 moveDirection)
    {
        if (moveDirection == Vector3.up)
        {
            eyesSpriteRenderer.sprite = eyesUp;
        }
        if (moveDirection == Vector3.down)
        {
            eyesSpriteRenderer.sprite = eyesDown;
        }
        if (moveDirection == Vector3.right)
        {
            eyesSpriteRenderer.sprite = eyesRight;
        }
        if (moveDirection == Vector3.left)
        {
            eyesSpriteRenderer.sprite = eyesLeft;
        }
    }

    private void OnDestroy()
    {
        if (ghost != null)
        {
            ghost.OnStateChanged -= Ghost_OnStateChanged;
            ghost.OnGhostRevive -= Ghost_OnGhostRevive;
            ghost.OnEnteringAndExitingSpawn -= Ghost_OnEnteringAndExitingSpawn;
        }

        if (ghostGridMovement != null)
        {
            ghostGridMovement.OnEntityMoved -= GhostGridMovement_OnEntityMoved;
        }
    }
}
