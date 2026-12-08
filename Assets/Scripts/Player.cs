using UnityEngine;

public class Player
{
    public Vector2 Position { get; private set; }
    public Vector2 Velocity { get; private set; }

    public bool IsOnGround => Position.y <= 0f;

    public Player()
    {
        Position = Vector2.zero;
        Velocity = Vector2.zero;
    }

    public void Move(float horizontalInput, float dt)
    {
        Position.x += horizontalInput * Tuning.MoveSpeed * dt;
    }

    public void Jump()
    {
        if (IsOnGround)
        {
            Velocity.y = Tuning.JumpSpeed;
        }
    }

    public void Update(float dt)
    {
        Velocity.y -= Tuning.Gravity * dt;
        Position.y += Velocity.y * dt;

        if (Position.y <= 0f)
        {
            Position.y = 0f;
            Velocity.y = 0f;
        }
    }
}