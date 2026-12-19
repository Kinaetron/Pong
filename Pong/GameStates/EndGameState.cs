using MoonWorks.Graphics;
using MoonWorks.Graphics.Font;
using System.Numerics;

namespace Pong.GameStates;

public class EndGameState : IGameState
{
    private readonly Font _font;
    private readonly PongGame _game;
    private readonly int _winnerIndex;
    private readonly TextBatch _textBatch;
    private readonly GraphicsPipeline _fontPipeline;

    public EndGameState(
        PongGame game, 
        int winnerIndex)
    {
        _game = game;
        _winnerIndex = winnerIndex;
        _textBatch = new TextBatch(_game.GraphicsDevice);
        _font = Font.Load(
            _game.GraphicsDevice, 
            _game.RootTitleStorage, 
            GameUtils.GetFontPath("SofiaSans.ttf"));

        var fontPipelineCreateInfo = new GraphicsPipelineCreateInfo
        {
            VertexShader = _game.GraphicsDevice.TextVertexShader,
            FragmentShader = _game.GraphicsDevice.TextFragmentShader,
            VertexInputState = _game.GraphicsDevice.TextVertexInputState,
            PrimitiveType = PrimitiveType.TriangleList,
            RasterizerState = RasterizerState.CCW_CullNone,
            MultisampleState = MultisampleState.None,
            DepthStencilState = DepthStencilState.Disable,
            TargetInfo = new GraphicsPipelineTargetInfo
            {
                ColorTargetDescriptions = [
                   new ColorTargetDescription
                    {
                        Format = _game.MainWindow.SwapchainFormat,
                        BlendState = ColorTargetBlendState.PremultipliedAlphaBlend
                    }
               ]
            }
        };

        _fontPipeline = GraphicsPipeline.Create(_game.GraphicsDevice, fontPipelineCreateInfo);
    }

    public void Start()
    {
    }

    public void Update(TimeSpan delta)
    {
        if(_game.Inputs.AnyPressed) {
            _game.SetState(new GameplayState(_game));
        }
    }

    public void Draw(double alpha)
    {
        CommandBuffer cmdbuf = _game.GraphicsDevice.AcquireCommandBuffer();
        Texture swapchainTexture = cmdbuf.AcquireSwapchainTexture(_game.MainWindow);

        if (swapchainTexture != null)
        {
            _textBatch.Start();

            _textBatch.Add(
                _font,
                $"Player {_winnerIndex + 1} Wins !!",
                75,
                Matrix4x4.CreateTranslation(Dimensions.GAME_WIDTH / 2, Dimensions.GAME_HEIGHT / 2, 0),
                Color.White,
                HorizontalAlignment.Center,
                VerticalAlignment.Middle
            );
            _textBatch.UploadBufferData(cmdbuf);
            var renderPass = cmdbuf.BeginRenderPass(
                new ColorTargetInfo(swapchainTexture, Color.Black)
            );

            renderPass.BindGraphicsPipeline(_fontPipeline);
            _textBatch.Render(renderPass, GameUtils.GetProjectionMatrix());
            cmdbuf.EndRenderPass(renderPass);
        }
        _game.GraphicsDevice.Submit(cmdbuf);
    }

    public void End()
    {
    }
}
