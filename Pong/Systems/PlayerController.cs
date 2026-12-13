using MoonTools.ECS;
using Pong.Components;
using System.Numerics;
namespace Pong.Systems;

public class PlayerController : MoonTools.ECS.System
{
    private readonly Filter _playerFilter;

    public PlayerController(World world)
        :base(world)
    {
        _playerFilter = FilterBuilder
            .Include<Player>()
            .Include<Velocity>()
            .Include<Accerlation>()
            .Include<MaxSpeed>()
            .Build();
    }

    public override void Update(TimeSpan delta)
    {
        foreach (var entity in _playerFilter.Entities)
        {
            var inputState = Get<InputState>(entity);
            var velocity = Get<Velocity>(entity).Value;
            var maxSpeed = Get<MaxSpeed>(entity).Value;
            var accerlation = Get<Accerlation>(entity).Value;

            if (inputState.Down.IsDown) {
                velocity.Y += accerlation;
            }
            else if (inputState.Up.IsDown) {
                velocity.Y -= accerlation;
            }
            else {
                velocity = Vector2.Zero;
            }

            velocity.Y = Math.Clamp(velocity.Y, -maxSpeed, maxSpeed);
            Set(entity, new Velocity(velocity));
        }
    }
}
