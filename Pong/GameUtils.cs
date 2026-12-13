using System.Numerics;

namespace Pong;

public static class GameUtils
{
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
