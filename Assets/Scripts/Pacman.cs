using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class Pacman : MonoBehaviour
{
    public static Pacman Instance { get; private set; }
    public event EventHandler OnPowerPelletEaten;
    public event EventHandler<OnPelletEatenEventArgs> OnPelletEaten;
    public class OnPelletEatenEventArgs : EventArgs
    {
        public int pellets;
    }
    public event EventHandler OnPacmanDies;
    public event EventHandler OnFirstInput;

    [SerializeField] private LayerMask pelletLayer;

    private Vector2Int inputDirection = Vector2Int.zero;
    private GridMovement gridMovement;
    private bool isDead = false;
    private int pelletsConsumed = 0;
    private bool hasMoved = false;

    private void Awake()
    {
        Instance = this;
        gridMovement = GetComponent<GridMovement>();
    }

    private void Update()
    {
        if (!isDead)
        {
            HandleInput();

            if(GameManager.Instance.GetGameState() != GameManager.GameState.Playing) { return; }

            gridMovement.HandleGridMovement(inputDirection);

            CheckGhostCollision();

            if (transform.position == gridMovement.GetTargetTile())
            {
                EatPellets();
            }
        }
    }

    public Vector3Int GetVector3IntPacmanPosition()
    {
        return Vector3Int.RoundToInt(transform.position);
    }

    public Vector3Int GetPacmanCurrentMoveDirection()
    {
        return gridMovement.GetCurrentMoveDirection();
    }

    public GridMovement GetPacmanGridMovement()
    {
        return gridMovement;
    }

    private void HandleInput()
    {
        if (Keyboard.current.wKey.isPressed)
        {
            inputDirection = Vector2Int.up;
        }
        if (Keyboard.current.sKey.isPressed)
        {
            inputDirection = Vector2Int.down;
        }
        if (Keyboard.current.aKey.isPressed)
        {
            inputDirection = Vector2Int.left;
        }
        if (Keyboard.current.dKey.isPressed)
        {
            inputDirection = Vector2Int.right;
        }

        if (!hasMoved && inputDirection != Vector2Int.zero)
        {
            OnFirstInput?.Invoke(this, EventArgs.Empty);
            hasMoved = true;
        }
    }

    private void EatPellets()
    {
        // Pacman visual is misaligned compare to the parent object to align with the map
        Vector3 currentPosition = transform.position + new Vector3(.5f, .5f, 0);

        float circleRadius = .3f;
        Collider2D collider = Physics2D.OverlapCircle(currentPosition, circleRadius, pelletLayer);

        if (collider != null)
        {
            if (collider.TryGetComponent<Pellet>(out Pellet pellet))
            {
                switch (pellet.GetPelletType())
                {
                    case Pellet.PelletType.Normal_Pellet:
                        
                        break;
                    case Pellet.PelletType.Power_Pellet:
                        OnPowerPelletEaten?.Invoke(this, EventArgs.Empty);
                        break;
                }

                Destroy(collider.gameObject);
                pelletsConsumed++;

                OnPelletEaten?.Invoke(this, new OnPelletEatenEventArgs
                {
                    pellets = pelletsConsumed
                });
            }
        }
    }

    private void CheckGhostCollision()
    {
        Ghost[] ghosts = GameManager.Instance.GetGhosts();
        for (int i = 0; i < ghosts.Length; i++)
        {
            if (ghosts[i].GetCurrentGhostState() == Ghost.GhostState.Dead) { continue; }

            Vector3 vectorToGhost = ghosts[i].transform.position - transform.position;
            float distanceToGhost = vectorToGhost.sqrMagnitude;

            if (distanceToGhost >= .5f) { continue; }

            if (ghosts[i].GetCurrentGhostState() == Ghost.GhostState.Frighten)
            {
                ghosts[i].Die();
            }
            else
            {
                OnPacmanDies?.Invoke(this, EventArgs.Empty);
                isDead = true;
            }
        }
    }
}
