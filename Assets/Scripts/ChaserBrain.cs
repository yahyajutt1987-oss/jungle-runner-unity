public class ChaserBrain
{
    public int Danger;

    private float calmTimer;
    private float tiredTimer;

    public void Hit()
    {
        Danger += 1;
        calmTimer = 0f;
    }

    public void Fall()
    {
        Danger = Tuning.CatchDanger;
    }

    public void Update(float dt, float stamina)
    {
        if (stamina > 0f)
        {
            calmTimer += dt;
            if (calmTimer >= Tuning.DangerDecayTime && Danger > 0)
            {
                Danger -= 1;
                calmTimer = 0f;
            }
            tiredTimer = 0f;
        }
        else
        {
            calmTimer = 0f;
            tiredTimer += dt;
            while (tiredTimer >= Tuning.TiredDangerTime)
            {
                Danger += 1;
                tiredTimer -= Tuning.TiredDangerTime;
            }
        }
    }

    public bool Caught => Danger >= Tuning.CatchDanger;

    public float TargetGap()
    {
        int index = Danger;
        if (index > Tuning.FollowGaps.Length - 1)
        {
            index = Tuning.FollowGaps.Length - 1;
        }
        return Tuning.FollowGaps[index];
    }

    public void Reset()
    {
        Danger = 0;
        calmTimer = 0f;
        tiredTimer = 0f;
    }
}