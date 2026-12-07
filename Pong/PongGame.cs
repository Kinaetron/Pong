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

        _spriteRenderer = new SpriteRenderer(_world, _spriteBatch, GraphicsDevice, MainWindow);

        var board = _world.CreateEntity();
        _world.Set(board, new TextureId(_spriteRenderer.CreateTexture("Board.png")));
        _world.Set(board, new Position(new Vector2(0, 0)));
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
        _spriteRenderer.Render();
    }
}
