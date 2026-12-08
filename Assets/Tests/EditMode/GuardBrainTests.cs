using NUnit.Framework;

public class GuardBrainTests
{
    [Test]
    public void Visible_At_SightRange_While_Patrolling_Chases()
    {
        var senses = new Senses { DistToPlayer = 2.0f, PlayerVisible = true, EdgeAhead = false };
        Assert.AreEqual(GuardAction.Chase, GuardBrain.Decide(senses, GuardAction.Patrol));
    }

    [Test]
    public void Beyond_SightRange_While_Patrolling_Patrols()
    {
        var senses = new Senses { DistToPlayer = 2.5f, PlayerVisible = true, EdgeAhead = false };
        Assert.AreEqual(GuardAction.Patrol, GuardBrain.Decide(senses, GuardAction.Patrol));
    }

    [Test]
    public void Within_LoseRange_While_Chasing_Chases()
    {
        var senses = new Senses { DistToPlayer = 2.5f, PlayerVisible = true, EdgeAhead = false };
        Assert.AreEqual(GuardAction.Chase, GuardBrain.Decide(senses, GuardAction.Chase));
    }

    [Test]
    public void Not_Visible_Patrols()
    {
        var senses = new Senses { DistToPlayer = 1.0f, PlayerVisible = false, EdgeAhead = false };
        Assert.AreEqual(GuardAction.Patrol, GuardBrain.Decide(senses, GuardAction.Patrol));
    }

    [Test]
    public void Edge_Ahead_Turns_Back()
    {
        var senses = new Senses { DistToPlayer = 1.0f, PlayerVisible = true, EdgeAhead = true };
        Assert.AreEqual(GuardAction.TurnBack, GuardBrain.Decide(senses, GuardAction.Patrol));
    }
}
