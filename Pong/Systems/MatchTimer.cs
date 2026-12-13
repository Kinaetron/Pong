using MoonTools.ECS;
using Pong.Components;
using Pong.Graphics;
namespace Pong.Systems;

internal class MatchTimer : MoonTools.ECS.System
{
    private readonly TextRenderer _textRenderer;
    private readonly Filter _filter;

    public MatchTimer(World world, TextRenderer textRenderer) 
        : base(world)
    {
        _textRenderer = textRenderer;

        _filter = FilterBuilder
            .Include<Text>()
            .Include<MatchTime>()
            .Build();
    }

    public override void Update(TimeSpan delta)
    {
        foreach (var matchEntity in _filter.Entities)
        {
            var text = Get<Text>(matchEntity);
            var matchTime = Get<MatchTime>(matchEntity).Value;

            matchTime += delta;

            _textRenderer.UpdateString(text.Id, matchTime.ToString(@"mm\:ss"));

            Set(matchEntity, new MatchTime(matchTime));
            Set(matchEntity, new Text(text.Id, text.Size, text.Color));
        }
    }
}
