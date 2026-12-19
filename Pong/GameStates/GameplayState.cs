using MoonTools.ECS;
using MoonWorks.Graphics;
using Pong.Components;
using Pong.Graphics;
using Pong.Messages;
using Pong.Systems;
using System.Numerics;

namespace Pong.GameStates;

public class GameplayState : IGameState
{
    private readonly PongGame _game;
    private readonly World _world;
    private readonly SpriteBatch _spriteBatch;
    private readonly TextRenderer _textRenderer;
    private readonly SpriteRenderer _spriteRenderer;
    private readonly MatchTimer _matchTimer;
    private readonly Input _input;
    private readonly PlayerController _playerController;
    private readonly Motion _motion;
    private readonly Timing _timing;
    private readonly Spawner _spawner;
    private readonly ScoreChecking _scoreChecking;
    private readonly Audio _audio;
    public GameplayState(PongGame game)
    {
        _game = game;
        _world = new World();
        _spriteBatch = new SpriteBatch(
            _game.GraphicsDevice,
            _game.RootTitleStorage,
            _game.MainWindow.SwapchainFormat);

        _input = new Input(_world, _game.Inputs);
        _playerController = new PlayerController(_world);
        _spriteRenderer = new SpriteRenderer(_world, _spriteBatch);
        _textRenderer = new TextRenderer(
            _world, 
            _game.GraphicsDevice, 
            _game.RootTitleStorage,
            _game.MainWindow.SwapchainFormat);

        _matchTimer = new MatchTimer(_world);
        _timing = new Timing(_world);
        _spawner = new Spawner(_world, _spriteRenderer);
        _motion = new Motion(_world, _spawner);
        _scoreChecking = new ScoreChecking(_world);
        _audio = new Audio(_world, _game.AudioDevice, _game.RootTitleStorage);
    }

    public void Start()
    {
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
        _world.Set(matchTime, new Text(40, Color.White));

        var batLeft = _world.CreateEntity();
        _world.Set(batLeft, new Player(0));
        _world.Set(batLeft, new InputState());
        _world.Set(batLeft, new Velocity(Vector2.Zero));
        _world.Set(batLeft, new Accerlation(3.0f * Time.TargetFrameRate));
        _world.Set(batLeft, new MaxSpeed(3.0f * Time.TargetFrameRate));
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
        _world.Set(batRight, new Accerlation(3.0f * Time.TargetFrameRate));
        _world.Set(batRight, new MaxSpeed(3.0f * Time.TargetFrameRate));
        _world.Set(batRight, new TextureId(_spriteRenderer.CreateTexture("Player2.png")));
        _world.Set(batRight, new Position(new Vector2(750, 175)));
        _world.Set(batRight, new Depth(2));
        _world.Set(batRight, new Flip(false));
        _world.Set(batRight, new Rectangle(0, 0, 17, 120));
        _world.Set(batRight, new Solid());

        var scoreLeft = _world.CreateEntity();
        _world.Set(scoreLeft, new Position(new Vector2(250, 25)));
        _world.Set(scoreLeft, new Text(40, Color.White));
        _world.Set(scoreLeft, new Score(0));
        _world.Relate(scoreLeft, batLeft, new HasBat());

        var scoreRight = _world.CreateEntity();
        _world.Set(scoreRight, new Position(new Vector2(550, 25)));
        _world.Set(scoreRight, new Text(40, Color.White));
        _world.Set(scoreRight, new Score(0));
        _world.Relate(scoreRight, batRight, new HasBat());

        var topBorder = _world.CreateEntity();
        _world.Set(topBorder, new Position(Vector2.Zero));
        _world.Set(topBorder, new Rectangle(0, 0, Dimensions.GAME_WIDTH, 50));
        _world.Set(topBorder, new Solid());

        var bottomBorder = _world.CreateEntity();
        _world.Set(bottomBorder, new Position(new Vector2(0, Dimensions.GAME_HEIGHT - 5)));
        _world.Set(bottomBorder, new Rectangle(0, 0, Dimensions.GAME_WIDTH, 50));
        _world.Set(bottomBorder, new Solid());

        var leftBorder = _world.CreateEntity();
        _world.Set(leftBorder, new Position(new Vector2(-100, 0)));
        _world.Set(leftBorder, new Rectangle(0, 0, 50, Dimensions.GAME_HEIGHT + 50));
        _world.Set(leftBorder, new OutOfBounds());
        _world.Relate(leftBorder, scoreRight, new HasScore());

        var rightBorder = _world.CreateEntity();
        _world.Set(rightBorder, new Position(new Vector2(Dimensions.GAME_WIDTH + 100, 0)));
        _world.Set(rightBorder, new Rectangle(0, 0, 50, Dimensions.GAME_HEIGHT + 50));
        _world.Set(rightBorder, new OutOfBounds());
        _world.Relate(rightBorder, scoreLeft, new HasScore());

        _spawner.BallSpawn();
    }

    public void Update(TimeSpan delta)
    {
        _timing.Update(delta);
        _input.Update(delta);
        _playerController.Update(delta);
        _motion.Update(delta);
        _audio.Update(delta);
        _matchTimer.Update(delta);
        _scoreChecking.Update(delta);

        if(_world.SomeMessage<EndGame>())
        {
            var endGameMessage = _world.ReadMessage<EndGame>();

            _world.FinishUpdate();
            _world.Dispose();
            _game.SetState(new EndGameState(_game, endGameMessage.WinnerIndex));
            return;
        }

        _world.FinishUpdate();
    }

    public void Draw(double alpha)
    {
        CommandBuffer commandBuffer = _game.GraphicsDevice.AcquireCommandBuffer();
        Texture swapchainTexture = commandBuffer.AcquireSwapchainTexture(_game.MainWindow);

        _textRenderer.Add(commandBuffer);

        if (swapchainTexture is not null)
        {
            var clear = commandBuffer.BeginRenderPass(new ColorTargetInfo(swapchainTexture, Color.Black));
            _spriteRenderer.Render(commandBuffer, swapchainTexture, clear);
            _textRenderer.Render(clear);
            commandBuffer.EndRenderPass(clear);
        }

        _game.GraphicsDevice.Submit(commandBuffer);
    }

    public void End()
    {
    }
}
