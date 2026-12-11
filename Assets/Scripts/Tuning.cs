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

    public static readonly float[] PlatformLefts =
        { 3.0f, 5.2f, 7.4f, 9.6f, 11.8f, 14.2f, 16.6f, 18.8f, 21.0f, 23.4f };

    public static readonly float[] PlatformTops =
        { 0.8f, 1.5f, 0.8f, 1.4f, 2.0f, 1.4f, 0.8f, 1.5f, 2.1f, 1.4f };

    // Camera clamp (units)
    public static readonly float CameraMinX = 4f;
    public static readonly float CameraMaxX = 21f;

    // Guard
    public const float PatrolSpeed = 0.6f;
    public const float ChaseSpeed = 1.1f;
    public const float EdgeProbe = 0.16f;

    // Floor guard patrol limits (Y points up; floor is at y = 0)
    public const float FloorGuardStartX = 8.0f;
    public const float FloorGuardMinX = 2.5f;
    public const float FloorGuardMaxX = 9.0f;

    // Goal / lose state
    public const float GoalX = 300.0f;
    public const float GoalY = 0f;
    public const float LoseY = -2f;

    // Runner / stamina / camera
    public const float MaxStamina = 100f;
    public const float StaminaDrain = 1.5f;
    public const float MinRunSpeed = 1.4f;
    public const float MaxRunSpeed = 2.6f;
    public const int CoinValue = 10;

    // Camera
    public const float CameraLookAhead = 2f;

    // Stage boundaries (X)
    public const float Stage2StartX = 100f;
    public const float Stage3StartX = 200f;

    // Chaser (werewolf) tuning
    public static readonly float[] ChaserSpeeds =
        { 1.7f, 1.8f, 1.9f };

    public const float PounceSpeed = 2.4f;
    public const float PounceGap = 1.0f;
    public const float MaxChaseGap = 6f;
    public const float ChaserStartGap = 4f;
    public const float CatchGap = 0.3f;
}