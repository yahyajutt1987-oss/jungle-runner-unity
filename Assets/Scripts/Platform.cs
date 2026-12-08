public class Platform
{
    public float Left;
    public float Right;
    public float Top;
    public float Bottom;

    public Platform(float left, float top, float width, float height)
    {
        Left = left;
        Top = top;
        Right = left + width;
        Bottom = top - height;
    }

    public bool OverlapsHorizontal(float left, float right)
    {
        return right > Left && left < Right;
    }
}