using UnityEngine;

public class CyanGhost : Ghost
{
    private Ghost redGhost;

    protected override void Start()
    {
        Ghost[] ghosts = GameManager.Instance.GetGhosts();

        for (int i = 0; i < ghosts.Length; i++)
        {
            if (ghosts[i] is RedGhost)
            {
                redGhost = ghosts[i];
                break;
            }
        }

        base.Start();
    }

    protected override void SetChaseTarget()
    {
        if (redGhost == null)
        {
            Debug.LogError("Can't find red ghost");
            return;
        }

        Vector3Int pacmanPosition = Pacman.Instance.GetVector3IntPacmanPosition();
        Vector3Int pacmanMoveDirection = Pacman.Instance.GetPacmanCurrentMoveDirection();

        Vector3Int twoTileAheadPacman = pacmanPosition + (pacmanMoveDirection * 2);

        targetPosition = Vector3Int.RoundToInt(twoTileAheadPacman + (twoTileAheadPacman - redGhost.transform.position));
    }
}
