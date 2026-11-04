using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Tilemaps;

public class Pacman : MonoBehaviour
{
    [SerializeField] private LayerMask pelletLayer;

    public static Pacman Instance { get; private set; }

    private Vector2Int inputDirection;
    private GridMovement gridMovement;

    private void Awake()
    {
        Instance = this;
        gridMovement = GetComponent<GridMovement>();
    }

    private void Update()
    {
        HandleInput();
        gridMovement.HandleGridMovement(inputDirection);
        EatPellets();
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
                    case PelletType.Normal_Pellet:
                        Debug.Log("Normal Pellet");
                        break;
                    case PelletType.Power_Pellet:
                        Debug.Log("Power Pellet");
                        break;
                }
            }
            Destroy(collider.gameObject);
        }
    }

    public Vector3Int GetVector3IntPacmanPosition()
    {
        return Vector3Int.RoundToInt(transform.position);
    }
}
