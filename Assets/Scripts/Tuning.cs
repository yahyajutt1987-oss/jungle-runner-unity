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

    // Art display sizes (height in world units; width keeps the sprite ratio).
    // Each sprite is scaled uniformly so its height equals this value.
    public const float PlayerArtHeight = 0.6f;
    public const float GuardianArtHeight = 1.2f;
    public const float LogArtHeight = 0.32f;
    public const float ThornArtHeight = 0.2f;
    public const float CoinArtHeight = 0.28f;
    public const float BottleArtHeight = 0.34f;
    public const float LanternArtHeight = 1.4f;
    public const float BackgroundArtHeight = 6.6f;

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

    // Stage speed bonus added to runner speed (stage 1, 2, 3)
    public static readonly float[] StageSpeedBonus =
        { 0f, 0.25f, 0.5f };

    // Chaser (werewolf) tuning
    public static readonly float[] FollowGaps =
        { 3.0f, 1.0f, 0.8f };

    public const int CatchDanger = 2;
    public const float DangerDecayTime = 5f;
    public const float TiredDangerTime = 6f;
    public const float ChaserMoveSpeed = 4f;

    // Level layout
    public const float LevelStartX = 28f;
    public const float LevelEndX = 295f;

    public static readonly float[] BlockSpacing = { 10f, 7f, 5f };
    public static readonly int[] ThornEvery = { 4, 3, 2 };
    public static readonly int[] BottleEvery = { 3, 5, 8 };

    // Hurdle / pickup sizes (Y points up; floor is at y = 0)
    public const float LogWidth = 0.4f;
    public const float LogHeight = 0.3f;
    public const float ThornWidth = 0.4f;
    public const float ThornHeight = 0.15f;
    public const float PickupSize = 0.24f;

    public const int LogStaminaCost = 10;
    public const int BottleStamina = 40;
}