using MoonWorks.Graphics;
using System.Numerics;

namespace Pong.Components;

public readonly record struct TextureId(int Value);
public readonly record struct Position(Vector2 Value);
public readonly record struct Flip(bool Value);
public readonly record struct Depth(float Value);
public readonly record struct Text(int Id, int Size, Color Color);
public readonly record struct MatchTime(TimeSpan Value);
public readonly record struct Player(int Index);
public readonly record struct Accerlation(float Value);
public readonly record struct MaxSpeed(float Value);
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