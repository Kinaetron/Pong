using MoonWorks.Graphics;
using System.Numerics;

namespace Pong.Components;

public readonly record struct TextureId(int Value);
public readonly record struct Flip(bool Value);
public readonly record struct Depth(float Value);
public readonly record struct Text(int Id, int Size, Color Color);
public readonly record struct MatchTime(TimeSpan Value);
public readonly record struct Player(int Index);
public readonly record struct Accerlation(float Value);
public readonly record struct MaxSpeed(float Value);
public readonly record struct Solid();
public readonly record struct Ball();
public readonly record struct Timer(float Value);
public readonly record struct Freeze();
public readonly record struct DestroyAtSideOfScreen();
public readonly record struct Score(int Value);
public readonly record struct HasLeftScore();
public readonly record struct HasRightScore();
public readonly record struct Rectangle(int X, int Y, int Width, int Height)
{
    public int Left => X;
    public int Right => X + Width;
    public int Top => Y;
    public int Bottom => Y + Height;

    public bool Intersects(Rectangle other)
    {
        return other.Left < Right &&
               Left < other.Right &&
               other.Top < Bottom &&
               Top < other.Bottom;
    }

    public Rectangle GetWorldRectangle(Position position)
    {
        return new Rectangle(
            position.X + X,
            position.Y + Y,
            Width,
            Height);
    }
}

public readonly record struct Velocity
{
    public readonly Vector2 Value;

    public readonly float X =>
        Value.X;

    public readonly float Y => 
        Value.Y;

    public Velocity(Vector2 velocity) =>
        Value = velocity;
}

public readonly record struct Position
{
    private readonly Vector2 _rawPosition;
    public readonly int X;
    public readonly int Y;

    public Position(float x, float y)
    {
        _rawPosition = new Vector2(x, y);
        X = (int)float.Round(x);
        Y = (int)float.Round(y);
    }

    public Position(int x, int y)
    {
        _rawPosition = new Vector2(x, y);
        X = x;
        Y = y;
    }

    public Position(Vector2 v)
    {
        _rawPosition = v;
        X = (int)float.Round(v.X);
        Y = (int)float.Round(v.Y);
    }

    public static Position operator +(Position a, Vector2 b) =>
      new(a._rawPosition + b);

    public readonly Vector2 Value =>
       _rawPosition;
}