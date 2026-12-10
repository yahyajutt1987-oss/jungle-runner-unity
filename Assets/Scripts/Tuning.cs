using UnityEngine;

public static class Tuning
{
    public const float MoveSpeed = 2.2f;
    public const float Gravity = 18f;
    public const float JumpSpeed = 5.88f;

    // Guard vision
    public const float SightRange = 2.2f;
    public const float LoseRange = 3.0f;

    // Pip size (Position is feet / bottom centre)
    public const float PlayerWidth = 0.32f;
    public const float PlayerHeight = 0.48f;

    // Platforms (1.28 x 0.16)
    public const float PlatformWidth = 1.28f;
    public const float PlatformHeight = 0.16f;

    public const float Platform1Left = 3.0f;
    public const float Platform1Top = 0.8f;
    public const float Platform2Left = 5.2f;
    public const float Platform2Top = 1.5f;
    public const float Platform3Left = 7.4f;
    public const float Platform3Top = 0.8f;

    // Guard
    public const float PatrolSpeed = 0.6f;
    public const float ChaseSpeed = 1.1f;
    public const float EdgeProbe = 0.16f;

    // Goal / lose state
    public const float GoalX = 8.4f;
    public const float GoalY = 0.8f;
    public const float LoseY = -2f;
}