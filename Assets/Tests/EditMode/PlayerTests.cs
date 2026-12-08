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
}