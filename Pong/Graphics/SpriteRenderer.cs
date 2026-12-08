using MoonTools.ECS;
using MoonWorks;
using MoonWorks.Graphics;
using Pong.Components;
using System.Numerics;

namespace Pong.Graphics;

public class SpriteRenderer : Renderer
{
    private int _textureId = 0;
    private readonly SpriteBatch _spriteBatch;
    private readonly GraphicsDevice _device;
    private readonly Window _window;
    private readonly Dictionary<int, Texture> _textureDictionary = [];
    private readonly MoonTools.ECS.Filter _spriteFilter;

    public SpriteRenderer(
        World world,
        SpriteBatch spriteBatch,
        GraphicsDevice device,
        Window window
        ) :
       base(world)
    {
        _spriteBatch = spriteBatch;
        _device = device;
        _window = window;

        _spriteFilter = FilterBuilder
           .Include<TextureId>()
           .Include<Position>()
           .Include<Depth>()
           .Include<Flip>()
           .Build();
    }

    public int CreateTexture(string filePath)
    {
        var texture = _spriteBatch.CreateTexture(filePath);
        _textureDictionary.Add(_textureId, texture);
        return _textureId++;
    }

    public void Render()
    {
        CommandBuffer cmdbuf = _device.AcquireCommandBuffer();
        Texture swapchainTexture = cmdbuf.AcquireSwapchainTexture(_window);

        if (swapchainTexture != null)
        {
            var clear = cmdbuf.BeginRenderPass(new ColorTargetInfo(swapchainTexture, Color.Black));
            cmdbuf.EndRenderPass(clear);

            _spriteBatch.Begin(GetProjectionMatrix());
            foreach(var entity in _spriteFilter.Entities)
            {
                var textureId = Get<TextureId>(entity).Value;
                var position = Get<Position>(entity).Value;
                var depth = Get<Depth>(entity).Value;
                var flip = Get<Flip>(entity).Value;

                _spriteBatch.Draw(_textureDictionary[textureId], position, depth: depth, flipX: flip);
            }

            _spriteBatch.End(cmdbuf, swapchainTexture);

        }

        _device.Submit(cmdbuf);
    }

    private static Matrix4x4 GetProjectionMatrix()
    {
        return Matrix4x4.CreateOrthographicOffCenter(
            0,
            Dimensions.GAME_WIDTH,
            Dimensions.GAME_HEIGHT,
            0,
            0.01f,
            1000
        );
    }
}
