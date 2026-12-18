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
    private readonly Font _font;
    private readonly TextBatch _textBatch;
    private readonly GraphicsPipeline _fontPipeline;
    private readonly MoonTools.ECS.Filter _matchTimeFilter;
    private readonly MoonTools.ECS.Filter _scoreFilter;

    public TextRenderer(World world, GraphicsDevice device, TitleStorage storage, TextureFormat format)
        :base(world)
    {
        _textBatch = new TextBatch(device);
        _font = Font.Load(device, storage, GameUtils.GetFontPath("SofiaSans.ttf"));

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
                        BlendState = ColorTargetBlendState.PremultipliedAlphaBlend
                    }
                ]
            }
        };

        _fontPipeline = GraphicsPipeline.Create(device, fontPipelineCreateInfo);

        _matchTimeFilter = FilterBuilder
            .Include<Text>()
            .Include<MatchTime>()
            .Include<Position>()
            .Build();

        _scoreFilter = FilterBuilder
            .Include<Text>()
            .Include<Score>()
            .Include<Position>()
            .Build();
    }

    public void Add(CommandBuffer commandBuffer)
    {
        _textBatch.Start();

        foreach(var timeEntity in _matchTimeFilter.Entities)
        {
            var text = Get<Text>(timeEntity);
            var position = Get<Position>(timeEntity).Value;
            var matchTime = Get<MatchTime>(timeEntity);

            _textBatch.Add(
                _font,
                matchTime.Value.ToString(@"mm\:ss"),
                text.Size,
                Matrix4x4.CreateTranslation(position.X, position.Y, 0),
                text.Color,
                HorizontalAlignment.Center,
                VerticalAlignment.Middle);
        }

        foreach(var scoreEntity in _scoreFilter.Entities)
        {
            var text = Get<Text>(scoreEntity);
            var position = Get<Position>(scoreEntity).Value;
            var score = Get<Score>(scoreEntity);

            _textBatch.Add(
                _font,
                score.Value.ToString(),
                text.Size,
                Matrix4x4.CreateTranslation(position.X, position.Y, 0),
                text.Color,
                HorizontalAlignment.Center,
                VerticalAlignment.Middle);
        }

        _textBatch.UploadBufferData(commandBuffer);
    }

    public void Render(RenderPass renderPass)
    {
        renderPass.BindGraphicsPipeline(_fontPipeline);
        _textBatch.Render(renderPass, GameUtils.GetProjectionMatrix());
    }
}
