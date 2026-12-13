using MoonTools.ECS;
using MoonWorks.Input;
using Pong.Components;

namespace Pong.Systems;

public struct InputState
{
    public ButtonState Up { get; set; }
    public ButtonState Down { get; set; }
}

public class ControlSet
{
    public VirtualButton Up { get; set; } = new EmptyButton();
    public VirtualButton Down { get; set; } = new EmptyButton();
}

public class Input : MoonTools.ECS.System
{
    private readonly Inputs _inputs;
    private readonly Filter _playerFilter;
    private readonly ControlSet _playerOneKeyboard;
    private readonly ControlSet _playerOneGamepad;

    public Input(World world, Inputs inputs) 
        : base(world)
    {
        _inputs = inputs;

        _playerFilter = FilterBuilder
            .Include<Player>()
            .Build();

        _playerOneKeyboard = new ControlSet();
        _playerOneGamepad  = new ControlSet();

        _playerOneKeyboard.Up = _inputs.Keyboard.Button(KeyCode.Up);
        _playerOneKeyboard.Down = _inputs.Keyboard.Button(KeyCode.Down);

        _playerOneKeyboard.Up = _inputs.GetGamepad(0).LeftYDown;
        _playerOneKeyboard.Down = _inputs.GetGamepad(0).LeftYUp;
    }

    public override void Update(TimeSpan timeSpan)
    {
        foreach(var playerEntity in _playerFilter.Entities)
        {
            var inputState = InputState(_playerOneKeyboard, _playerOneGamepad);
            Set(playerEntity, inputState);
        }
    }

    private static InputState InputState(ControlSet controlSet, ControlSet altControlSet)
    {
        return new InputState
        {
            Up = controlSet.Up.State | altControlSet.Up.State,
            Down = controlSet.Down.State | altControlSet.Down.State,
        };
    }
}
