public class ChaserBrain
{
    public enum ChaserAction { Chase, Pounce }

    public static ChaserAction Decide(float gap)
    {
        if (gap <= Tuning.PounceGap)
        {
            return ChaserAction.Pounce;
        }
        return ChaserAction.Chase;
    }

    public static float Speed(ChaserAction action, int stage)
    {
        if (action == ChaserAction.Pounce)
        {
            return Tuning.PounceSpeed;
        }
        return Tuning.ChaserSpeeds[stage - 1];
    }

    public static float NextX(float chaserX, float pipX, int stage, float dt)
    {
        float gap = pipX - chaserX;
        chaserX += Speed(Decide(gap), stage) * dt;
        // Never let the chaser be more than MaxChaseGap behind Pip.
        float minX = pipX - Tuning.MaxChaseGap;
        if (chaserX < minX)
        {
            chaserX = minX;
        }
        return chaserX;
    }

    public static bool Caught(float chaserX, float pipX)
    {
        return pipX - chaserX <= Tuning.CatchGap;
    }
}