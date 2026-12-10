using UnityEngine;

public class Player
{
    public Vector2 Position;
    public Vector2 Velocity;

    public bool IsOnGround { get; private set; }

    private readonly Platform platform1;
    private readonly Platform platform2;
    private readonly Platform platform3;

    public Player()
    {
        Position = Vector2.zero;
        Velocity = Vector2.zero;
        IsOnGround = true;

        platform1 = new Platform(Tuning.Platform1Left, Tuning.Platform1Top, Tuning.PlatformWidth, Tuning.PlatformHeight);
        platform2 = new Platform(Tuning.Platform2Left, Tuning.Platform2Top, Tuning.PlatformWidth, Tuning.PlatformHeight);
        platform3 = new Platform(Tuning.Platform3Left, Tuning.Platform3Top, Tuning.PlatformWidth, Tuning.PlatformHeight);
    }

    public void Move(float horizontalInput, float dt)
    {
        Position.x += horizontalInput * Tuning.MoveSpeed * dt;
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

        CheckPlatform(platform1, prevFeet, prevHead);
        CheckPlatform(platform2, prevFeet, prevHead);
        CheckPlatform(platform3, prevFeet, prevHead);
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