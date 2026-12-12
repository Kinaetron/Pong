using MoonTools.ECS;
using MoonWorks;
using MoonWorks.Graphics;
using Pong.Components;
using Pong.Graphics;
using System.Numerics;

namespace Pong;

public class PongGame : Game
{
    private readonly World _world;
    private readonly SpriteBatch _spriteBatch;
    private readonly TextRenderer _textRenderer;
    private readonly SpriteRenderer _spriteRenderer;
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
        ShaderCross.Initialize();

        _world = new World();
        _spriteBatch = new SpriteBatch(
            GraphicsDevice, 
            RootTitleStorage, 
            MainWindow.SwapchainFormat);

        _spriteRenderer = new SpriteRenderer(_world, _spriteBatch);
        _textRenderer = new TextRenderer(_world, GraphicsDevice, RootTitleStorage, MainWindow.SwapchainFormat);

        var board = _world.CreateEntity();
        _world.Set(board, new TextureId(_spriteRenderer.CreateTexture("Board.png")));
        _world.Set(board, new Position(Vector2.Zero));
        _world.Set(board, new Depth(0));
        _world.Set(board, new Flip(false));

        var scoreBarId = new TextureId(_spriteRenderer.CreateTexture("ScoreBar.png"));

        var scoreBarLeft = _world.CreateEntity();
        _world.Set(scoreBarLeft, scoreBarId);
        _world.Set(scoreBarLeft, new Position(new Vector2(0, 0)));
        _world.Set(scoreBarLeft, new Depth(1));
        _world.Set(scoreBarLeft, new Flip(false));

        var scoreBarRight = _world.CreateEntity();
        _world.Set(scoreBarRight, scoreBarId);
        _world.Set(scoreBarRight, new Position(new Vector2(461, 0)));
        _world.Set(scoreBarRight, new Depth(1));
        _world.Set(scoreBarRight, new Flip(true));
    }

    protected override void Step()
    {
    }

    protected override void Update(TimeSpan delta)
    {
        _world.FinishUpdate();
    }

    protected override void Draw(double alpha)
    {
        CommandBuffer commandBuffer = GraphicsDevice.AcquireCommandBuffer();
        Texture swapchainTexture = commandBuffer.AcquireSwapchainTexture(MainWindow);

        var clear = commandBuffer.BeginRenderPass(new ColorTargetInfo(swapchainTexture, Color.Black));

        if (swapchainTexture is not null) 
        {
            _spriteRenderer.Render(commandBuffer, swapchainTexture, clear);
            _textRenderer.Render(commandBuffer, clear);
        }

        commandBuffer.EndRenderPass(clear);
        GraphicsDevice.Submit(commandBuffer);
    }
}
