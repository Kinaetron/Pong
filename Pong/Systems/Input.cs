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
    private readonly ControlSet _playerTwoKeyboard;
    private readonly ControlSet _playerTwoGamepad;

    public Input(World world, Inputs inputs) 
        : base(world)
    {
        _inputs = inputs;

        _playerFilter = FilterBuilder
            .Include<Player>()
            .Build();

        _playerOneKeyboard = new ControlSet();
        _playerOneGamepad  = new ControlSet();
        _playerTwoKeyboard = new ControlSet();
        _playerTwoGamepad = new ControlSet();

        _playerOneKeyboard.Up   = _inputs.Keyboard.Button(KeyCode.W);
        _playerOneKeyboard.Down = _inputs.Keyboard.Button(KeyCode.S);
        _playerOneGamepad.Up    = _inputs.GetGamepad(0).LeftYUp;
        _playerOneGamepad.Down  = _inputs.GetGamepad(0).LeftYDown;

        _playerTwoKeyboard.Up   = _inputs.Keyboard.Button(KeyCode.Up);
        _playerTwoKeyboard.Down = _inputs.Keyboard.Button(KeyCode.Down);
        _playerTwoGamepad.Up    = _inputs.GetGamepad(1).LeftYUp;
        _playerTwoGamepad.Down  = _inputs.GetGamepad(1).LeftYDown;
    }

    public override void Update(TimeSpan timeSpan)
    {
        foreach(var playerEntity in _playerFilter.Entities)
        {
            var index = Get<Player>(playerEntity).Index;
            var controlSet = index == 0 ? _playerOneKeyboard : _playerTwoKeyboard;
            var altControlSet = index == 0 ? _playerOneGamepad : _playerTwoGamepad;

            var inputState = InputState(controlSet, altControlSet);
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
