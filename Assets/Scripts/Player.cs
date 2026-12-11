using UnityEngine;

public class Player
{
    public Vector2 Position;
    public Vector2 Velocity;

    public bool IsOnGround { get; private set; }

    private readonly Platform[] platforms;

    public Player()
    {
        Position = Vector2.zero;
        Velocity = Vector2.zero;
        IsOnGround = true;

        platforms = new Platform[Tuning.PlatformLefts.Length];
        for (int i = 0; i < Tuning.PlatformLefts.Length; i++)
        {
            platforms[i] = new Platform(
                Tuning.PlatformLefts[i], Tuning.PlatformTops[i],
                Tuning.PlatformWidth, Tuning.PlatformHeight);
        }
    }

    public void Move(float horizontalInput, float dt)
    {
        Position.x += horizontalInput * Tuning.MoveSpeed * dt;
    }

    public void Run(float speed, float dt)
    {
        Position.x += speed * dt;
    }

    public void Restart()
    {
        Position = Vector2.zero;
        Velocity = Vector2.zero;
        IsOnGround = true;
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

        // Move X separately
        Position.x += Velocity.x * dt;

        // Move Y separately, remembering where the feet/head were last frame
        float prevFeet = Position.y;
        float prevHead = Position.y + Tuning.PlayerHeight;
        Position.y += Velocity.y * dt;

        IsOnGround = false;

        // Floor
        if (Position.y <= 0f)
        {
            Position.y = 0f;
            Velocity.y = 0f;
            IsOnGround = true;
            return;
        }

        for (int i = 0; i < platforms.Length; i++)
        {
            CheckPlatform(platforms[i], prevFeet, prevHead);
        }
    }

    private void CheckPlatform(Platform p, float prevFeet, float prevHead)
    {
        float left = Position.x - Tuning.PlayerWidth * 0.5f;
        float right = Position.x + Tuning.PlayerWidth * 0.5f;
        if (!p.OverlapsHorizontal(left, right))
        {
            return;
        }

        // Land when falling onto the top surface
        if (Velocity.y < 0f && prevFeet >= p.Top && Position.y <= p.Top)
        {
            Position.y = p.Top;
            Velocity.y = 0f;
            IsOnGround = true;
            return;
        }

        // Head bump when rising into the underside
        if (Velocity.y > 0f && prevHead <= p.Bottom && Position.y + Tuning.PlayerHeight >= p.Bottom)
        {
            Position.y = p.Bottom - Tuning.PlayerHeight;
            Velocity.y = 0f;
        }
    }
}