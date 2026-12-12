using MoonTools.ECS;
using MoonWorks.Graphics;
using MoonWorks.Graphics.Font;
using MoonWorks.Storage;
using Pong.Components;
using System.Numerics;
using CommandBuffer = MoonWorks.Graphics.CommandBuffer;

namespace Pong.Graphics;

public class TextRenderer : Renderer
{
    private int _stringId = 0;
    private Font _font;
    private TextBatch _textBatch;
    private GraphicsPipeline _fontPipeline;
    private Dictionary<int, string> _stringToID;

    private MoonTools.ECS.Filter _textFilter;

    public TextRenderer(World world, GraphicsDevice device, TitleStorage storage, TextureFormat format)
        :base(world)
    {
        _textBatch = new TextBatch(device);
        _font = Font.Load(device, storage, GameUtils.GetFontPath("Teko-SemiBold.ttf"));
        _stringToID = [];

        var fontPipelineCreateInfo = new GraphicsPipelineCreateInfo
        {
            VertexShader = device.TextVertexShader,
            FragmentShader = device.TextFragmentShader,
            VertexInputState = device.TextVertexInputState,
            PrimitiveType = PrimitiveType.TriangleList,
            RasterizerState = RasterizerState.CCW_CullNone,
            MultisampleState = MultisampleState.None,
            DepthStencilState = DepthStencilState.Disable,
            TargetInfo = new GraphicsPipelineTargetInfo
            {
                ColorTargetDescriptions = [
                    new ColorTargetDescription
                    {
                        Format = format,
                        BlendState = ColorTargetBlendState.Opaque
                    }
                ]
            }
        };

        _fontPipeline = GraphicsPipeline.Create(device, fontPipelineCreateInfo);

        _textFilter = FilterBuilder
            .Include<Text>()
            .Include<Position>()
            .Build();
    }

    public int RegisterString(string value)
    {
        _stringToID.Add(_stringId, value);
        return _stringId++;
    }

    public void UpdateString(int position, string value) {
        _stringToID[position] = value;
    }

    public void Render(CommandBuffer commandBuffer, RenderPass renderPass)
    {
        _textBatch.Start();

        foreach (var entity in _textFilter.Entities)
        {
            var text = Get<Text>(entity);
            var position = Get<Position>(entity).Value;
            _textBatch.Add(
                _font,
                _stringToID[text.Id],
                text.Size,
                Matrix4x4.CreateTranslation(position.X, position.Y, 0),
                Color.White,
                HorizontalAlignment.Center,
                VerticalAlignment.Middle);
        }

        _textBatch.UploadBufferData(commandBuffer);
        renderPass.BindGraphicsPipeline(_fontPipeline);
        _textBatch.Render(renderPass, GameUtils.GetProjectionMatrix());
    }
}
