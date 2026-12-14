using MoonWorks.Math;
using System.Numerics;

namespace Pong;

public static class GameUtils
{
    private static readonly Random _random = new();

    public static string GetHLSLPath(string shaderName) =>
      $"Content/Shaders/HLSL/{shaderName}.hlsl";

    public static string GetTexturePath(string textureName) =>
        $"Content/Textures/{textureName}";

    public static string GetFontPath(string textureName) =>
        $"Content/Fonts/{textureName}";

    public static Matrix4x4 GetProjectionMatrix()
    {
        return Matrix4x4.CreateOrthographicOffCenter(
            0,
            Dimensions.GAME_WIDTH,
            Dimensions.GAME_HEIGHT,
            0,
            0.01f,
            1000
        );
    }

    public static Vector2 RandomDirection()
    {
        var randomAngle = _random.NextDouble() * MathHelper.TwoPi;
        return new Vector2((float)Math.Cos(randomAngle), (float)Math.Sin(randomAngle));
    }
}

public static class Dimensions
{
    public const int GAME_WIDTH = 802;
    public const int GAME_HEIGHT = 455;
}

public static class Time
{
    public const float TargetFrameRate = 60.0f;
}

public ref struct IntegerEnumerator
{
    private int _i;
    private readonly int _end;
    private readonly int _increment;

    public readonly IntegerEnumerator GetEnumerator() =>
        this;

    public IntegerEnumerator(int start, int end)
    {
        _i = start;
        _end = end;

        if (_end >= start) {
            _increment = 1;
        }
        else if (end < start) {
            _increment = -1;
        }
        else {
            _increment = 0;
        }
    }

    public bool MoveNext()
    {
        _i += _increment;
        return (_increment > 0 && _i <= _end) || (_increment < 0 && _i >= _end);
    }

    public readonly int Current =>
       _i;
}