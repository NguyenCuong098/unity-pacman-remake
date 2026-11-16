using UnityEngine;

public class OrangeGhost : Ghost
{
    protected override void SetChaseTarget()
    {
        Vector3Int vectorToPacman = Vector3Int.RoundToInt(Pacman.Instance.GetVector3IntPacmanPosition() - transform.position);
        float distanceToPacman = vectorToPacman.sqrMagnitude;

        if (distanceToPacman > 64)
        {
            targetPosition = Pacman.Instance.GetVector3IntPacmanPosition();
        }
        else
        {
            targetPosition = Vector3Int.RoundToInt(favoriteCorner.position);
        }
    }
}
