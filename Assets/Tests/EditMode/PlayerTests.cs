using NUnit.Framework;
using UnityEngine;

public class PlayerTests
{
    [Test]
    public void Jump_Peaks_Around_0_96_Units()
    {
        Assert.AreEqual(5.88f, Tuning.JumpSpeed, 0.001f);

        var player = new Player();
        player.Jump();

        float dt = 1f / 60f;
        float maxHeight = 0f;

        for (int i = 0; i < 90; i++)
        {
            player.Update(dt);
            if (player.Position.y > maxHeight)
            {
                maxHeight = player.Position.y;
            }
        }

        Assert.AreEqual(0.96f, maxHeight, 0.05f);
    }

    [Test]
    public void Pip_Lands_On_Platform1_Top()
    {
        var player = new Player { Position = new Vector2(3.6f, 2.0f) };
        float dt = 1f / 60f;
        for (int i = 0; i < 300; i++)
        {
            player.Update(dt);
        }

        Assert.AreEqual(0.8f, player.Position.y, 0.01f);
        Assert.AreEqual(0f, player.Velocity.y, 0.01f);
        Assert.IsTrue(player.IsOnGround);
    }

    [Test]
    public void Pip_Bumps_Head_On_Platform1_Underside()
    {
        var player = new Player { Position = new Vector2(3.6f, 0f) };
        player.Jump();

        float dt = 1f / 60f;
        float maxHead = 0f;
        float maxPositionY = 0f;

        for (int i = 0; i < 300; i++)
        {
            player.Update(dt);
            float head = player.Position.y + Tuning.PlayerHeight;
            if (head > maxHead) maxHead = head;
            if (player.Position.y > maxPositionY) maxPositionY = player.Position.y;
        }

        Assert.AreEqual(0.64f, maxHead, 0.02f);
        Assert.LessOrEqual(maxPositionY, 0.75f);
        Assert.AreEqual(0f, player.Position.y, 0.001f);
    }

    [Test]
    public void Restart_Returns_Pip_To_Origin()
    {
        var player = new Player { Position = new Vector2(3.6f, 2.0f) };
        player.Jump();

        float dt = 1f / 60f;
        for (int i = 0; i < 30; i++)
        {
            player.Move(1f, dt);
            player.Update(dt);
        }

        player.Restart();

        Assert.AreEqual(0f, player.Position.x, 0.001f);
        Assert.AreEqual(0f, player.Position.y, 0.001f);
        Assert.AreEqual(0f, player.Velocity.x, 0.001f);
        Assert.AreEqual(0f, player.Velocity.y, 0.001f);
        Assert.IsTrue(player.IsOnGround);
    }

    [Test]
    public void Pip_Dropped_On_Platform10_Lands_At_Top()
    {
        var player = new Player { Position = new Vector2(23.9f, 3f) };
        float dt = 1f / 60f;
        for (int i = 0; i < 300; i++)
        {
            player.Update(dt);
        }

        Assert.AreEqual(1.4f, player.Position.y, 0.01f);
        Assert.AreEqual(0f, player.Velocity.y, 0.01f);
        Assert.IsTrue(player.IsOnGround);
    }
}