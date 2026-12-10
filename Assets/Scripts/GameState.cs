public enum GameResult { Playing, Won, Lost }

public static class GameRules
{
    public static bool Overlaps(float ax, float ay, float bx, float by)
    {
        return System.Math.Abs(ax - bx) < Tuning.PlayerWidth
            && System.Math.Abs(ay - by) < Tuning.PlayerHeight;
    }

    public static bool OutsideLimits(float x, float minX, float maxX)
    {
        return x < minX || x > maxX;
    }

    public static GameResult Check(float pipX, float pipY, float guardX, float guardY, float goalX, float goalY)
    {
        if (Overlaps(pipX, pipY, guardX, guardY) || pipY < Tuning.LoseY)
        {
            return GameResult.Lost;
        }
        if (Overlaps(pipX, pipY, goalX, goalY))
        {
            return GameResult.Won;
        }
        return GameResult.Playing;
    }
}
