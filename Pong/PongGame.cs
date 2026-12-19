using MoonWorks;
using MoonWorks.Graphics;
using Pong.GameStates;

namespace Pong;

public class PongGame : Game
{
    private IGameState _currentState;
    private readonly GameplayState _gameplayState;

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
        Inputs.Mouse.Hide();
        ShaderCross.Initialize();

        _gameplayState = new GameplayState(this);
        SetState(_gameplayState);
    }

    protected override void Step()
    {
    }

    protected override void Update(TimeSpan delta)
    {
       _gameplayState.Update(delta);
    }

    protected override void Draw(double alpha)
    {
        _gameplayState.Draw(alpha);
    }

    public void SetState(IGameState gameState)
    {
        _currentState?.End();

        gameState.Start();
        _currentState = gameState;
    }
}
