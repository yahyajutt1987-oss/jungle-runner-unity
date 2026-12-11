using NUnit.Framework;

public class ChaserBrainTests
{
    [Test]
    public void NewBrain_DangerZero_GapThree_NotCaught()
    {
        var brain = new ChaserBrain();
        Assert.AreEqual(0, brain.Danger);
        Assert.AreEqual(3f, brain.TargetGap(), 0.001f);
        Assert.IsFalse(brain.Caught);
    }

    [Test]
    public void TwoHits_GapZeroPointEight()
    {
        var brain = new ChaserBrain();
        brain.Hit();
        brain.Hit();
        Assert.AreEqual(0.8f, brain.TargetGap(), 0.001f);
    }

    [Test]
    public void ThreeHits_Caught()
    {
        var brain = new ChaserBrain();
        brain.Hit();
        brain.Hit();
        brain.Hit();
        Assert.IsTrue(brain.Caught);
    }

    [Test]
    public void HitThenCalm_DangerBackToZero()
    {
        var brain = new ChaserBrain();
        brain.Hit();
        brain.Update(8f, 50f);
        Assert.AreEqual(0, brain.Danger);
    }

    [Test]
    public void ExhaustedOneDanger_GrowsDanger()
    {
        var brain = new ChaserBrain();
        brain.Update(6f, 0f);
        Assert.AreEqual(1, brain.Danger);
    }

    [Test]
    public void Fall_Caught()
    {
        var brain = new ChaserBrain();
        brain.Fall();
        Assert.IsTrue(brain.Caught);
    }

    [Test]
    public void ExhaustedRepeatedly_CaughtAfterEighteenTicks()
    {
        var brain = new ChaserBrain();
        for (int i = 0; i < 18; i++)
        {
            brain.Update(1f, 0f);
        }
        Assert.IsTrue(brain.Caught);
    }

    [Test]
    public void TwoHits_Caught()
    {
        var brain = new ChaserBrain();
        brain.Hit();
        brain.Hit();
        Assert.IsTrue(brain.Caught);
    }

    [Test]
    public void HitThenFiveSeconds_DangerBackToZero()
    {
        var brain = new ChaserBrain();
        brain.Hit();
        brain.Update(5f, 50f);
        Assert.AreEqual(0, brain.Danger);
    }
}