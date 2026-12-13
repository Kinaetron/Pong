using MoonTools.ECS;
using Pong.Components;

namespace Pong.Systems;

public class Motion : MoonTools.ECS.System
{
    private readonly Filter _velocityFilter;

    public Motion(World world)
        :base(world)
    {
        _velocityFilter = FilterBuilder
            .Include<Velocity>()
            .Include<Position>()
            .Build();
    }

    public override void Update(TimeSpan delta)
    {
        foreach(var entity in _velocityFilter.Entities)
        {
            var position = Get<Position>(entity).Value;
            var velocity = Get<Velocity>(entity).Value;

            position += velocity * (float)delta.TotalSeconds;

            Set(entity, new Position(position));
        }
    }
}
