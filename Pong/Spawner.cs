using MoonTools.ECS;
using MoonWorks.Math;
using Pong.Components;
using Pong.Graphics;
using System.Numerics;
using Timer = Pong.Components.Timer;

namespace Pong;

public class Spawner : Manipulator
{
    private readonly System.Random _random;
    private readonly SpriteRenderer _spriteRenderer;

    public Spawner(World world, SpriteRenderer spriteRenderer)
        :base(world)
    {
        _random = new System.Random();
        _spriteRenderer = spriteRenderer;
    }

    public Entity BallSpawn()
    {
        var ball = CreateEntity();
        Set(ball, new Ball());
        Set(ball, new Position(new Vector2(387, 220)));
        Set(ball, new Velocity(ServeDirection(_random.Next(2) == 0 ? -1 : 1) * 5.0f * Time.TargetFrameRate));
        Set(ball, new TextureId(_spriteRenderer.CreateTexture("Ball.png")));
        Set(ball, new Depth(2));
        Set(ball, new Flip(false));
        Set(ball, new Rectangle(0, 0, 30, 30));
        Set(ball, new Solid());
        Set(ball, new Timer(3.0f));
        Set(ball, new Freeze());
        Set(ball, new DestroyAtSideOfScreen());

        return ball;
    }

    private Vector2 ServeDirection(int side)
    {
        float angle = ((float)_random.NextDouble() * 2f - 1f) * MathHelper.PiOver4;
        return new Vector2(MathF.Cos(angle) * side, MathF.Sin(angle));
    }
}
