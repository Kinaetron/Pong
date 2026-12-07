using MoonWorks.Graphics;
using MoonWorks.Storage;
using System.Numerics;
using System.Runtime.InteropServices;
using Buffer = MoonWorks.Graphics.Buffer;
using CommandBuffer = MoonWorks.Graphics.CommandBuffer;

namespace Pong.Graphics;

public sealed class SpriteBatch : IDisposable
{
    private bool _begun;
    private readonly GraphicsDevice _device;
    private readonly TitleStorage _titleStorage;
    private readonly GraphicsPipeline _renderPipeline;
    private readonly TransferBuffer _spriteDataTransferBuffer;
    private readonly Buffer _spriteDataBuffer;
    private const int MAX_SPRITE_COUNT = 8192;
    Matrix4x4 _camera = Matrix4x4.Identity;

    [StructLayout(LayoutKind.Explicit, Size = 48)]
    struct SpriteInstance
    {
        [FieldOffset(0)] public Vector2 Position;
        [FieldOffset(8)] public Vector2 Size;
        [FieldOffset(16)] public Vector4 UvRect;
        [FieldOffset(32)] public Vector4 Color;
    }
    private struct BatchEntry
    {
        public SpriteInstance Instance;
        public Texture Texture;
        public float Depth;
        public int Order;
    }

    private int _count;
    private readonly BatchEntry[] _entries = new BatchEntry[MAX_SPRITE_COUNT];

    public SpriteBatch(GraphicsDevice device, TitleStorage storage, TextureFormat targetFormat)
    {
        _device = device;
        _titleStorage = storage;

        var vertShader = ShaderCross.Create(
            device,
            storage,
            GameUtils.GetHLSLPath("PullSpriteBatch.vert"),
            "main",
            ShaderCross.ShaderFormat.HLSL,
            ShaderStage.Vertex);

        var fragShader = ShaderCross.Create(
           device,
           storage,
           GameUtils.GetHLSLPath("TexturedQuadColor.frag"),
           "main",
           ShaderCross.ShaderFormat.HLSL,
           ShaderStage.Fragment
       );

        var renderPipelineCreateInfo = new GraphicsPipelineCreateInfo
        {
            TargetInfo = new GraphicsPipelineTargetInfo
            {
                ColorTargetDescriptions = [
                   new ColorTargetDescription
                    {
                        Format = targetFormat,
                        BlendState = ColorTargetBlendState.NonPremultipliedAlphaBlend
                    }
               ]
            },
            DepthStencilState = DepthStencilState.Disable,
            MultisampleState = MultisampleState.None,
            PrimitiveType = PrimitiveType.TriangleList,
            RasterizerState = RasterizerState.CCW_CullNone,
            VertexInputState = VertexInputState.Empty,
            VertexShader = vertShader,
            FragmentShader = fragShader
        };

        _renderPipeline = GraphicsPipeline.Create(_device, renderPipelineCreateInfo);

        _spriteDataTransferBuffer = TransferBuffer.Create<SpriteInstance>(
           _device,
           TransferBufferUsage.Upload,
           MAX_SPRITE_COUNT
       );

        _spriteDataBuffer = Buffer.Create<SpriteInstance>(
            _device,
            BufferUsageFlags.GraphicsStorageRead,
            MAX_SPRITE_COUNT
        );
    }

    public void Begin(Matrix4x4 camera)
    {
        if (_begun) {
            throw new InvalidOperationException("Begin called twice without End.");
        }

        _count = 0;
        _begun = true;
        _camera = camera;
    }

    public void Draw(Texture texture, Vector2 position, Vector2? size = null, float depth = 0f,
                    Color? tint = null, bool flipX = false)
    {
        if (!_begun) {
            throw new InvalidOperationException("Draw called before Begin.");
        }

        if (_count >= MAX_SPRITE_COUNT) {
            throw new InvalidOperationException($"Sprite batch is full ({MAX_SPRITE_COUNT} sprites).");
        }

        var uvRect = new Vector4(
          0,
          0,
          1.0f,
          1.0f);

        if (flipX)
        {
            uvRect.X += uvRect.Z;
            uvRect.Z = -uvRect.Z;
        }

        _entries[_count] = new BatchEntry
        {
            Depth = depth,
            Order = _count,
            Texture = texture,
            Instance = new SpriteInstance
            {
                Position = new Vector2(MathF.Round(position.X), MathF.Round(position.Y)),
                Size = size ?? new Vector2(texture.Width, texture.Height),
                UvRect = uvRect,
                Color = (tint ?? Color.White).ToVector4()
            }
        };

        _count++;
    }

    public void End(CommandBuffer command, Texture target)
    {
        if (!_begun) {
            throw new InvalidOperationException("End call before Begin.");
        }

        _begun = false;

        if (_count == 0) {
            return;
        }

        Array.Sort(_entries, 0, _count, EntryComparer);
        UploadInstances(command);
        DrawInstances(command, target);
    }

    public Texture CreateTexture(string path)
    {
        var texturePath = GameUtils.GetTexturePath(path);

        using var uploader = new ResourceUploader(_device);
        var texture = uploader.CreateTexture2DFromCompressed(_titleStorage, texturePath, TextureUsageFlags.Sampler)
            ?? throw new FileNotFoundException($"Could not load texture '{texturePath}'");

        uploader.Upload();
        return texture;
    }

    private static readonly IComparer<BatchEntry> EntryComparer =
   Comparer<BatchEntry>.Create((a, b) =>
   {
       var byDepth = a.Depth.CompareTo(b.Depth);
       return byDepth != 0 ? byDepth : a.Order.CompareTo(b.Order);
   });

    private void UploadInstances(CommandBuffer command)
    {
        var data = _spriteDataTransferBuffer.Map<SpriteInstance>(true);
        for (int i = 0; i < _count; i++) {
            data[i] = _entries[i].Instance;
        }
        _spriteDataTransferBuffer.Unmap();

        var copyPass = command.BeginCopyPass();
        copyPass.UploadToBuffer<SpriteInstance>(
            _spriteDataTransferBuffer, _spriteDataBuffer, 0, 0, (uint)_count, true);
        command.EndCopyPass(copyPass);
    }

    private void DrawInstances(CommandBuffer command, Texture target)
    {
        var renderPass = command.BeginRenderPass(new ColorTargetInfo(target, LoadOp.Load));

        command.PushVertexUniformData(_camera);
        renderPass.BindGraphicsPipeline(_renderPipeline);
        renderPass.BindVertexStorageBuffers(_spriteDataBuffer);

        var start = 0;
        while (start < _count)
        {
            var texture = _entries[start].Texture;

            var end = start + 1;
            while (end < _count && _entries[end].Texture == texture) {
                end++;
            }

            renderPass.BindFragmentSamplers(new TextureSamplerBinding(texture, _device.PointSampler));
            renderPass.DrawPrimitives((uint)(end - start) * 6, 1, (uint)start * 6, 0);
            start = end;
        }

        command.EndRenderPass(renderPass);
    }

    public void Dispose()
    {
        _renderPipeline.Dispose();
        _spriteDataTransferBuffer.Dispose();
        _spriteDataBuffer.Dispose();
    }
}
