using NUnit.Framework;

public class ChaserBrainTests
{
    [Test]
    public void Decide_ReturnsPounce_WhenGapIsSmall()
    {
        Assert.AreEqual(ChaserBrain.ChaserAction.Pounce, ChaserBrain.Decide(0.5f));
        Assert.AreEqual(ChaserBrain.ChaserAction.Chase, ChaserBrain.Decide(3f));
    }

    [Test]
    public void Speed_ReturnsChaserSpeed_ForChase()
    {
        Assert.AreEqual(Tuning.ChaserSpeeds[2], ChaserBrain.Speed(ChaserBrain.ChaserAction.Chase, 3), 0.001f);
    }

    [Test]
    public void NextX_Clamps_At_MaxChaseGap()
    {
        float result = ChaserBrain.NextX(0f, 10f, 1, 1f);
        // Speed(Chase, 1) = 1.7, so 0 + 1.7 = 1.7, clamped to pipX - MaxChaseGap = 10 - 6 = 4.
        Assert.AreEqual(4f, result, 0.001f);
    }

    [Test]
    public void NextX_Moves_Chaser_Forward()
    {
        float result = ChaserBrain.NextX(5f, 8f, 1, 1f);
        // gap = 3, Decide = Chase, speed = 1.7, 5 + 1.7 = 6.7. Not clamped (minX = 2).
        Assert.AreEqual(6.7f, result, 0.001f);
    }

    [Test]
    public void Caught_ReturnsTrue_WhenWithinCatchGap()
    {
        Assert.IsTrue(ChaserBrain.Caught(9.8f, 10f));
        Assert.IsFalse(ChaserBrain.Caught(9f, 10f));
    }
}