using System;

[Serializable]
public class RunnerState
{
    public float Stamina = Tuning.MaxStamina;
    public int Coins;

    public void Update(float dt)
    {
        Stamina -= Tuning.StaminaDrain * dt;
        if (Stamina < 0f)
        {
            Stamina = 0f;
        }
    }

    public float Speed()
    {
        return Tuning.MinRunSpeed
            + (Tuning.MaxRunSpeed - Tuning.MinRunSpeed) * Stamina / Tuning.MaxStamina;
    }

    public float SpeedAt(float x)
    {
        return Speed() + Tuning.StageSpeedBonus[Stage(x) - 1];
    }

    public void AddStamina(float amount)
    {
        Stamina += amount;
        if (Stamina > Tuning.MaxStamina)
        {
            Stamina = Tuning.MaxStamina;
        }
    }

    public void AddCoin()
    {
        Coins += 1;
    }

    public int Score()
    {
        return Coins * Tuning.CoinValue;
    }

    public static int Stage(float x)
    {
        if (x < Tuning.Stage2StartX)
        {
            return 1;
        }
        if (x < Tuning.Stage3StartX)
        {
            return 2;
        }
        return 3;
    }

    public static string StageName(int stage)
    {
        switch (stage)
        {
            case 2: return "Medium";
            case 3: return "Hard";
            default: return "Easy";
        }
    }

    public void Reset()
    {
        Stamina = Tuning.MaxStamina;
        Coins = 0;
    }
}
