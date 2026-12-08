public enum GuardAction
{
    Patrol,
    Chase,
    TurnBack
}

public struct Senses
{
    public float DistToPlayer;
    public bool PlayerVisible;
    public bool EdgeAhead;
}

public static class GuardBrain
{
    public static GuardAction Decide(Senses s, GuardAction current)
    {
        if (s.EdgeAhead)
        {
            return GuardAction.TurnBack;
        }

        float range = current == GuardAction.Chase ? Tuning.LoseRange : Tuning.SightRange;

        if (s.PlayerVisible && s.DistToPlayer <= range)
        {
            return GuardAction.Chase;
        }

        return GuardAction.Patrol;
    }
}
