using UnityEngine;

public class PacmanVisual : MonoBehaviour
{
    private const string IS_MOVING = "isMoving";
    private const string DIE = "die";
    private Animator pacmanAnimator;
    private GridMovement pacmanGridMovement;

    private void Awake()
    {
        pacmanAnimator = GetComponent<Animator>();
    }

    private void Start()
    {
        pacmanGridMovement = Pacman.Instance.GetPacmanGridMovement();

        pacmanGridMovement.OnEntityMoved += PacmanGridMovement_OnEntityMoved;
        Pacman.Instance.OnPacmanDies += Pacman_OnPacmanDies;
    }

    private void Pacman_OnPacmanDies(object sender, System.EventArgs e)
    {
        pacmanAnimator.SetTrigger(DIE);
        transform.localRotation = Quaternion.identity;
    }

    private void PacmanGridMovement_OnEntityMoved(object sender, System.EventArgs e)
    {
        pacmanAnimator.SetBool(IS_MOVING, pacmanGridMovement.IsEntityMoving());

        if (pacmanGridMovement.IsEntityMoving())
        {
            Vector3 moveDirection = Pacman.Instance.GetPacmanCurrentMoveDirection();
            float angle = Vector2.SignedAngle(Vector3.right, moveDirection);
            transform.localRotation = Quaternion.Euler(0f, 0f, angle);
        }
    }
}
