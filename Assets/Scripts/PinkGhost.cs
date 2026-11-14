using UnityEngine;

public class PinkGhost : Ghost
{
    protected override void SetChaseTarget()
    {
        Vector3Int pacmanMoveDirection = Pacman.Instance.GetPacmanCurrentMoveDirection();

        targetPosition = Pacman.Instance.GetVector3IntPacmanPosition() + (pacmanMoveDirection * 4);
    }
}
