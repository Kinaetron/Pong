using MoonTools.ECS;
using MoonWorks;
using MoonWorks.Graphics;
using MoonWorks.Math;
using Pong.Components;
using Pong.Graphics;
using Pong.Systems;
using System.Numerics;

using Timer = Pong.Components.Timer;

namespace Pong;

public class PongGame : Game
{
    private readonly World _world;
    private readonly SpriteBatch _spriteBatch;
    private readonly TextRenderer _textRenderer;
    private readonly SpriteRenderer _spriteRenderer;
    private readonly MatchTimer _matchTimer;
    private readonly Input _input;
    private readonly PlayerController _playerController;
    private readonly Motion _motion;
    private static readonly System.Random _random = new();
    private readonly Timing _timing;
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

        _input = new Input(_world, Inputs);
        _playerController = new PlayerController(_world);
        _motion = new Motion(_world);
        _spriteRenderer = new SpriteRenderer(_world, _spriteBatch);
        _textRenderer = new TextRenderer(_world, GraphicsDevice, RootTitleStorage, MainWindow.SwapchainFormat);

        _matchTimer = new MatchTimer(_world, _textRenderer);

        _timing = new Timing(_world);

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

        var matchTime = _world.CreateEntity();
        _world.Set(matchTime, new MatchTime(TimeSpan.Zero));
        _world.Set(matchTime, new Position(new Vector2(400, 25)));
        _world.Set(matchTime, new Text(_textRenderer.RegisterString("0:00"), 40, Color.White));

        var batLeft = _world.CreateEntity();
        _world.Set(batLeft, new Player(0));
        _world.Set(batLeft, new InputState());
        _world.Set(batLeft, new Velocity(Vector2.Zero));
        _world.Set(batLeft, new Accerlation(5.0f * Time.TargetFrameRate));
        _world.Set(batLeft, new MaxSpeed(5.0f * Time.TargetFrameRate));
        _world.Set(batLeft, new TextureId(_spriteRenderer.CreateTexture("Player1.png")));
        _world.Set(batLeft, new Position(new Vector2(30, 175)));
        _world.Set(batLeft, new Depth(2));
        _world.Set(batLeft, new Flip(false));
        _world.Set(batLeft, new Rectangle(0, 0, 17, 120));
        _world.Set(batLeft, new Solid());

        var batRight = _world.CreateEntity();
        _world.Set(batRight, new Player(1));
        _world.Set(batRight, new InputState());
        _world.Set(batRight, new Velocity(Vector2.Zero));
        _world.Set(batRight, new Accerlation(5.0f * Time.TargetFrameRate));
        _world.Set(batRight, new MaxSpeed(5.0f * Time.TargetFrameRate));
        _world.Set(batRight, new TextureId(_spriteRenderer.CreateTexture("Player2.png")));
        _world.Set(batRight, new Position(new Vector2(750, 175)));
        _world.Set(batRight, new Depth(2));
        _world.Set(batRight, new Flip(false));
        _world.Set(batRight, new Rectangle(0, 0, 17, 120));
        _world.Set(batRight, new Solid());

        var topBorder = _world.CreateEntity();
        _world.Set(topBorder, new Position(Vector2.Zero));
        _world.Set(topBorder, new Rectangle(0, 0, Dimensions.GAME_WIDTH, 50));
        _world.Set(topBorder, new Solid());

        var bottomBorder = _world.CreateEntity();
        _world.Set(bottomBorder, new Position(new Vector2(0, Dimensions.GAME_HEIGHT - 5)));
        _world.Set(bottomBorder, new Rectangle(0, 0, Dimensions.GAME_WIDTH, 50));
        _world.Set(bottomBorder, new Solid());

        var ball = _world.CreateEntity();
        _world.Set(ball, new Position(new Vector2(387, 220)));
        _world.Set(ball, new Velocity(ServeDirection(_random.Next(2) == 0 ? -1 : 1) * 5.0f * Time.TargetFrameRate));
        _world.Set(ball, new TextureId(_spriteRenderer.CreateTexture("Ball.png")));
        _world.Set(ball, new Depth(2));
        _world.Set(ball, new Flip(false));
        _world.Set(ball, new Rectangle(0, 0, 30, 30));
        _world.Set(ball, new Solid());
        _world.Set(ball, new CanBounceOff());
        _world.Set(ball, new Timer(3.0f));
        _world.Set(ball, new Freeze());
    }

    protected override void Step()
    {
    }

    protected override void Update(TimeSpan delta)
    {
        _timing.Update(delta);
        _input.Update(delta);
        _playerController.Update(delta);
        _motion.Update(delta);
        _matchTimer.Update(delta);
        _world.FinishUpdate();
    }

    protected override void Draw(double alpha)
    {
        CommandBuffer commandBuffer = GraphicsDevice.AcquireCommandBuffer();
        Texture swapchainTexture = commandBuffer.AcquireSwapchainTexture(MainWindow);

        _textRenderer.Add(commandBuffer);

        if (swapchainTexture is not null) 
        {
            var clear = commandBuffer.BeginRenderPass(new ColorTargetInfo(swapchainTexture, Color.Black));
            _spriteRenderer.Render(commandBuffer, swapchainTexture, clear);
            _textRenderer.Render(clear);
            commandBuffer.EndRenderPass(clear);
        }

        GraphicsDevice.Submit(commandBuffer);
    }

    public static Vector2 ServeDirection(int side)
    {
        float angle = ((float)_random.NextDouble() * 2f - 1f) * MathHelper.PiOver4;
        return new Vector2(MathF.Cos(angle) * side, MathF.Sin(angle));
    }
}
