using NUnit.Framework;

public class GameStateTests
{
    [Test]
    public void Pip_On_Goal_Is_Won()
    {
        GameResult result = GameRules.Check(
            Tuning.GoalX, Tuning.GoalY,
            Tuning.GoalX + 10f, Tuning.GoalY,
            Tuning.GoalX, Tuning.GoalY);
        Assert.AreEqual(GameResult.Won, result);
    }

    [Test]
    public void Pip_On_Guard_Is_Lost()
    {
        GameResult result = GameRules.Check(
            0f, 0f,
            0f, 0f,
            Tuning.GoalX, Tuning.GoalY);
        Assert.AreEqual(GameResult.Lost, result);
    }

    [Test]
    public void Pip_Far_From_Both_Is_Playing()
    {
        GameResult result = GameRules.Check(
            0f, 0f,
            10f, 0f,
            Tuning.GoalX, Tuning.GoalY);
        Assert.AreEqual(GameResult.Playing, result);
    }

    [Test]
    public void Pip_Below_LoseY_Is_Lost()
    {
        GameResult result = GameRules.Check(
            0f, Tuning.LoseY - 1f,
            10f, 0f,
            Tuning.GoalX, Tuning.GoalY);
        Assert.AreEqual(GameResult.Lost, result);
    }

    [Test]
    public void Pip_Point_25_To_Side_Of_Guard_Is_Lost()
    {
        GameResult result = GameRules.Check(
            0.25f, 0f,
            0f, 0f,
            Tuning.GoalX, Tuning.GoalY);
        Assert.AreEqual(GameResult.Lost, result);
    }

    [Test]
    public void OutsideLimits_BelowMin_IsTrue()
    {
        Assert.IsTrue(GameRules.OutsideLimits(2.0f, 2.5f, 9.0f));
    }

    [Test]
    public void OutsideLimits_InsideRange_IsFalse()
    {
        Assert.IsFalse(GameRules.OutsideLimits(5.0f, 2.5f, 9.0f));
    }
}
