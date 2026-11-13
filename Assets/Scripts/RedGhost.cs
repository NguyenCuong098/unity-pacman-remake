
public class RedGhost : Ghost
{
    protected override void SetChaseTarget()
    {
        targetPosition = Pacman.Instance.GetVector3IntPacmanPosition();
    }
}
