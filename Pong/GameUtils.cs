namespace Pong;

public static class EngineUtils
{
    public static string GetHLSLPath(string shaderName) =>
      $"Content/Shaders/HLSL/{shaderName}.hlsl";

    public static string GetTexturePath(string textureName) =>
        $"Content/Textures/{textureName}";
}
