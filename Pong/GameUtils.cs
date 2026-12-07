namespace Pong;

public static class GameUtils
{
    public static string GetHLSLPath(string shaderName) =>
      $"Content/Shaders/HLSL/{shaderName}.hlsl";

    public static string GetTexturePath(string textureName) =>
        $"Content/Textures/{textureName}";
}

public static class Dimensions
{
    public const int GAME_WIDTH = 802;
    public const int GAME_HEIGHT = 455;
}
