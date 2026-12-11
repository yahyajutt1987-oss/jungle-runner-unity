using NUnit.Framework;

public class RunnerStateTests
{
    [Test]
    public void Stamina_Drains_About_85_After_10_Seconds()
    {
        var state = new RunnerState();
        float dt = 1f / 60f;

        for (int i = 0; i < 600; i++)
        {
            state.Update(dt);
        }

        Assert.AreEqual(85f, state.Stamina, 1f);
    }

    [Test]
    public void Stamina_Never_Goes_Below_Zero()
    {
        var state = new RunnerState();
        float dt = 1f / 60f;

        // Drain far longer than needed to reach zero.
        for (int i = 0; i < 10000; i++)
        {
            state.Update(dt);
        }

        Assert.GreaterOrEqual(state.Stamina, 0f);
        Assert.AreEqual(0f, state.Stamina, 0.001f);
    }

    [Test]
    public void Speed_FullStamina_Is_MaxRunSpeed_ZeroStamina_Is_MinRunSpeed()
    {
        var state = new RunnerState();

        Assert.AreEqual(Tuning.MaxRunSpeed, state.Speed(), 0.001f);

        state.Stamina = 0f;
        Assert.AreEqual(Tuning.MinRunSpeed, state.Speed(), 0.001f);
    }

    [Test]
    public void AddStamina_Clamps_At_MaxStamina()
    {
        var state = new RunnerState();
        state.AddStamina(500f);
        Assert.AreEqual(Tuning.MaxStamina, state.Stamina, 0.001f);
    }

    [Test]
    public void Stage_Returns_Correct_Stage_For_X()
    {
        Assert.AreEqual(1, RunnerState.Stage(50f));
        Assert.AreEqual(2, RunnerState.Stage(150f));
        Assert.AreEqual(3, RunnerState.Stage(250f));
    }

    [Test]
    public void Score_With_Three_Coins_Is_30()
    {
        var state = new RunnerState();
        state.AddCoin();
        state.AddCoin();
        state.AddCoin();

        Assert.AreEqual(30, state.Score());
    }

    [Test]
    public void SpeedAt_FullStamina_Includes_Stage_Bonus()
    {
        var state = new RunnerState();
        // Stamina is MaxStamina by default.

        Assert.AreEqual(2.6f, state.SpeedAt(50f), 0.001f);
        Assert.AreEqual(3.1f, state.SpeedAt(250f), 0.001f);
    }

    [Test]
    public void SpeedAt_ZeroStamina_Includes_Stage_Bonus()
    {
        var state = new RunnerState();
        state.Stamina = 0f;

        Assert.AreEqual(1.65f, state.SpeedAt(150f), 0.001f);
    }
}
