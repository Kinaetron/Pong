using MoonTools.ECS;
using Pong.Components;
using System.Numerics;

namespace Pong.Systems;

public class Motion : MoonTools.ECS.System
{
    private readonly Filter _solidFilter;
    private readonly Filter _velocityFilter;

    public Motion(World world)
        :base(world)
    {
        _solidFilter = FilterBuilder
            .Include<Position>()
            .Include<Rectangle>()
            .Include<Solid>()
            .Build();

        _velocityFilter = FilterBuilder
            .Include<Velocity>()
            .Include<Position>()
            .Build();
    }

    public override void Update(TimeSpan delta)
    {
        foreach(var entity in _velocityFilter.Entities)
        {
            var position = Get<Position>(entity);

            if (Has<Rectangle>(entity) && Has<Solid>(entity))
            {
                var result = SweepTest(entity, (float)delta.TotalSeconds);
                Set(entity, result);
            }
            else
            {
                var velocity = Get<Velocity>(entity);
                var scaledVelocity = velocity.Value * (float)delta.TotalSeconds;

                Set(entity, position + scaledVelocity);
            }
        }
    }

    private Position SweepTest(Entity entity, float deltaTime)
    {
        var velocity = Get<Velocity>(entity);
        var position = Get<Position>(entity);
        var rectangle = Get<Rectangle>(entity);

        var movement = new Vector2(velocity.X, velocity.Y) * deltaTime;
        var targetPosition = position + movement;

        var xEnum = new IntegerEnumerator(position.X, targetPosition.X);
        var yEnum = new IntegerEnumerator(position.Y, targetPosition.Y);

        int mostRecentValidXPosition = position.X;
        int mostRecentValidYPosition = position.Y;

        foreach(var x in xEnum)
        {
            var newPostion = new Position(x, position.Y);
            var worldRectangle = rectangle.GetWorldRectangle(newPostion);

            (var other, var hit) = CheckSolidCollision(entity, worldRectangle);
            if (hit && Has<Solid>(other) && Has<Solid>(entity))
            {
                movement.X = mostRecentValidXPosition - position.X;
                position = position.SetX(position.X);
                break;
            }

            mostRecentValidXPosition = x;
        }

        foreach (var y in yEnum)
        {
            var newPostion = new Position(position.X, y);
            var worldRectangle = rectangle.GetWorldRectangle(newPostion);

            (var other, var hit) = CheckSolidCollision(entity, worldRectangle);
            if (hit && Has<Solid>(other) && Has<Solid>(entity))
            {
                movement.Y = mostRecentValidYPosition - position.Y;
                position = position.SetY(position.Y);
                break;
            }

            mostRecentValidYPosition = y;
        }

        return position + movement;
    }

    private (Entity other, bool hit) CheckSolidCollision(Entity otherEntity, Rectangle rectangle)
    {
        foreach(var entity in _solidFilter.Entities)
        {
            if(entity == otherEntity) {
                continue;
            }

            var position = Get<Position>(entity);
            var collider = Get<Rectangle>(entity);
            var worldCollider = collider.GetWorldRectangle(position);

            if (rectangle.Intersects(worldCollider)) {
                return (entity, true);
            }
        }

        return (default, false);
    }
}
