using NUnit.Framework;

public class LevelLayoutTests
{
    [Test]
    public void FirstItem_AtOrAfterLevelStartX()
    {
        var items = LevelLayout.Build();
        Assert.GreaterOrEqual(items[0].X, Tuning.LevelStartX);
    }

    [Test]
    public void NoItem_BeyondLevelEndXPlusFive()
    {
        var items = LevelLayout.Build();
        foreach (var item in items)
        {
            Assert.LessOrEqual(item.X, Tuning.LevelEndX + 5f);
        }
    }

    [Test]
    public void MoreHurdles_HardStageThanEasyStage()
    {
        var items = LevelLayout.Build();
        int easyHurdles = 0;
        int hardHurdles = 0;
        foreach (var item in items)
        {
            if (item.Kind != ItemKind.Log && item.Kind != ItemKind.Thorns) continue;
            if (item.X >= 0f && item.X <= 100f) easyHurdles++;
            if (item.X >= 200f && item.X <= 300f) hardHurdles++;
        }
        Assert.Greater(hardHurdles, easyHurdles);
    }

    [Test]
    public void EveryStage_HasAtLeastOneBottle()
    {
        var items = LevelLayout.Build();
        for (int stage = 1; stage <= 3; stage++)
        {
            bool hasBottle = false;
            foreach (var item in items)
            {
                if (item.Kind != ItemKind.Bottle) continue;
                if (RunnerState.Stage(item.X) == stage)
                {
                    hasBottle = true;
                    break;
                }
            }
            Assert.IsTrue(hasBottle, $"Stage {stage} has no bottle");
        }
    }

    [Test]
    public void Hits_OverlappingXAndFeetBelowItem_IsTrue()
    {
        Assert.IsTrue(LevelLayout.Hits(5f, 0f, 5f, 0.4f, 0.3f));
    }

    [Test]
    public void Hits_FeetAtOrAboveItem_IsFalse()
    {
        Assert.IsFalse(LevelLayout.Hits(5f, 0.5f, 5f, 0.4f, 0.3f));
    }
}
