using System.Numerics;

namespace Pong.Components;

public readonly record struct TextureId(int Value);
public readonly record struct Position(Vector2 Value);
public readonly record struct Flip(bool Value);
public readonly record struct Depth(float Value);
public readonly record struct Text(int Id, int Size);
public readonly record struct MatchTime(TimeSpan Value);