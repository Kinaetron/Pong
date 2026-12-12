using MoonTools.ECS;
using MoonWorks.Graphics;
using Pong.Components;

using CommandBuffer = MoonWorks.Graphics.CommandBuffer;

namespace Pong.Graphics;

public class SpriteRenderer : Renderer
{
    private int _textureId = 0;
    private readonly SpriteBatch _spriteBatch;
    private readonly Dictionary<int, Texture> _textureDictionary = [];
    private readonly MoonTools.ECS.Filter _spriteFilter;

    public SpriteRenderer(
        World world,
        SpriteBatch spriteBatch) :
       base(world)
    {
        _spriteBatch = spriteBatch;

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

    public void Render(CommandBuffer commandBuffer, Texture swapchainTexture, RenderPass renderPass)
    {
        _spriteBatch.Begin(GameUtils.GetProjectionMatrix());
        foreach (var entity in _spriteFilter.Entities)
        {
            var textureId = Get<TextureId>(entity).Value;
            var position = Get<Position>(entity).Value;
            var depth = Get<Depth>(entity).Value;
            var flip = Get<Flip>(entity).Value;

            _spriteBatch.Draw(_textureDictionary[textureId], position, depth: depth, flipX: flip);
        }

        _spriteBatch.End(commandBuffer, swapchainTexture, renderPass);
    }
}
