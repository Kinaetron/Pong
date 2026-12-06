using MoonWorks;
using MoonWorks.Graphics;
using Pong.Graphics;
using System.Numerics;

namespace Pong;

public class PongGame : Game
{
    private readonly Texture _textTexture;
    private readonly Texture _renderTarget;
    private readonly SpriteBatch _spriteBatch;
    public PongGame(
       AppInfo appInfo,
       WindowCreateInfo windowCreateInfo,
       FramePacingSettings framePacingSettings
       ) : base(
           appInfo,
           windowCreateInfo,
           framePacingSettings,
           ShaderFormat.SPIRV | ShaderFormat.DXIL | ShaderFormat.MSL | ShaderFormat.DXBC)
    {
        _textTexture = LoadAndUpload("Ball.png");

        _renderTarget = Texture.Create2D(
          GraphicsDevice,
          1920,
          1080,
          MainWindow.SwapchainFormat,
          TextureUsageFlags.ColorTarget | TextureUsageFlags.Sampler);

        _spriteBatch = new SpriteBatch(GraphicsDevice, RootTitleStorage, _renderTarget.Format);
    }

    protected override void Step()
    {
    }

    protected override void Update(TimeSpan delta)
    {
    }

    protected override void Draw(double alpha)
    {
        CommandBuffer cmdbuf = GraphicsDevice.AcquireCommandBuffer();
        Texture swapchainTexture = cmdbuf.AcquireSwapchainTexture(MainWindow);

        if (swapchainTexture != null)
        {
            var clear = cmdbuf.BeginRenderPass(new ColorTargetInfo(_renderTarget, Color.Black));
            cmdbuf.EndRenderPass(clear);

            _spriteBatch.Begin(GetProjectionMatrix());
            _spriteBatch.Draw(_textTexture, new Vector2(10, 10));
            _spriteBatch.End(cmdbuf, swapchainTexture);

        }
        GraphicsDevice.Submit(cmdbuf);
    }

    private Texture LoadAndUpload(string path)
    {
        var texturePath = GameUtils.GetTexturePath(path);

        using var uploader = new ResourceUploader(GraphicsDevice);
        var texture = uploader.CreateTexture2DFromCompressed(RootTitleStorage, texturePath, TextureUsageFlags.Sampler)
            ?? throw new FileNotFoundException($"Could not load texture '{texturePath}'");

        uploader.Upload();
        return texture;
    }

    private Matrix4x4 GetProjectionMatrix()
    {
        return Matrix4x4.CreateOrthographicOffCenter(
            0,
            1920,
            1080,
            0,
            0.01f,
            1000
        );
    }
}
