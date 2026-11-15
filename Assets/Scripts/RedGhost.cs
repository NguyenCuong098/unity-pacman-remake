
using UnityEngine;

public class RedGhost : Ghost
{
    protected override void SetChaseTarget()
    {
        targetPosition = Pacman.Instance.GetVector3IntPacmanPosition();
    }

    public Vector3Int GetRedGhostVector3IntPosition()
    {
        return Vector3Int.RoundToInt(transform.position);
    }
}
