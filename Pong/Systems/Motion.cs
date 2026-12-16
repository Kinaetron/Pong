using MoonTools.ECS;
using Pong.Components;
using Pong.Graphics;
using System.Numerics;

namespace Pong.Systems;

public class Motion : MoonTools.ECS.System
{
    private readonly Filter _solidFilter;
    private readonly Filter _velocityFilter;
    private readonly TextRenderer _textRenderer;
    private readonly Spawner _spawner;

    public Motion(
        World world, 
        TextRenderer textRenderer,
        Spawner spawner)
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

        _spawner = spawner;
        _textRenderer = textRenderer;
    }

    public override void Update(TimeSpan delta)
    {
        foreach(var entity in _velocityFilter.Entities)
        {
            if(Has<Freeze>(entity)) {
                continue;
            }

            var position = Get<Position>(entity);
            if(Has<Ball>(entity) && Has<Rectangle>(entity) && Has<Solid>(entity))
            {
                var velocity = Get<Velocity>(entity);
                var (newPosition, hitX, hitY) = SweepTest(entity, (float)delta.TotalSeconds);

                Set(entity, new Velocity(new Vector2(
                    hitX ? -velocity.X : velocity.X, 
                    hitY ? -velocity.Y : velocity.Y)));

                Set(entity, newPosition);
            }
            else if (Has<Rectangle>(entity) && Has<Solid>(entity))
            {
                var result = SweepTest(entity, (float)delta.TotalSeconds);
                Set(entity, result.position);
            }
            else
            {
                var velocity = Get<Velocity>(entity);
                var scaledVelocity = velocity.Value * (float)delta.TotalSeconds;

                Set(entity, position + scaledVelocity);
            }

            if(Has<DestroyAtSideOfScreen>(entity))
            {
                if((position.X > Dimensions.GAME_WIDTH + 20) && HasOutRelation<HasLeftScore>(entity))
                {
                    var leftEntity = OutRelationSingleton<HasLeftScore>(entity);
                    var rightEntity = OutRelationSingleton<HasRightScore>(entity);

                    var score = Get<Score>(leftEntity).Value + 1;
                    var text = Get<Text>(leftEntity);

                    _textRenderer.UpdateString(text.Id, score.ToString());
                    Set(leftEntity, new Score(score));

                    Destroy(entity);

                    var newBall = _spawner.BallSpawn();
                    Relate(newBall, leftEntity, new HasLeftScore());
                    Relate(newBall, rightEntity, new HasRightScore());
                }

                if((position.X < -30) && HasOutRelation<HasRightScore>(entity))
                {
                    var leftEntity = OutRelationSingleton<HasLeftScore>(entity);
                    var rightEntity = OutRelationSingleton<HasRightScore>(entity);

                    var score = Get<Score>(rightEntity).Value + 1;
                    var text = Get<Text>(rightEntity);

                    _textRenderer.UpdateString(text.Id, score.ToString());
                    Set(rightEntity, new Score(score));

                    Destroy(entity);

                    var newBall = _spawner.BallSpawn();
                    Relate(newBall, leftEntity, new HasLeftScore());
                    Relate(newBall, rightEntity, new HasRightScore());
                }
            }
        }
    }

    private (Position position, bool hitX, bool hitY) SweepTest(Entity entity, float deltaTime)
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
        bool hitX = false;
        bool hitY = false;

        foreach (var x in xEnum)
        {
            var newPostion = new Position(x, position.Y);
            var worldRectangle = rectangle.GetWorldRectangle(newPostion);

            (var other, var hit) = CheckSolidCollision(entity, worldRectangle);
            if (hit && Has<Solid>(other) && Has<Solid>(entity))
            {
                movement.X = mostRecentValidXPosition - position.X;
                hitX = true;
                break;
            }

            mostRecentValidXPosition = x;
        }

        foreach (var y in yEnum)
        {
            var newPostion = new Position(mostRecentValidXPosition, y);
            var worldRectangle = rectangle.GetWorldRectangle(newPostion);

            (var other, var hit) = CheckSolidCollision(entity, worldRectangle);
            if (hit && Has<Solid>(other) && Has<Solid>(entity))
            {
                movement.Y = mostRecentValidYPosition - position.Y;
                hitY = true;
                break;
            }

            mostRecentValidYPosition = y;
        }

        return (position + movement, hitX, hitY);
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
