using MoonTools.ECS;
using Pong.Components;
namespace Pong.Systems;

internal class MatchTimer : MoonTools.ECS.System
{
    private readonly Filter _filter;

    public MatchTimer(World world) 
        : base(world)
    {
        _filter = FilterBuilder
            .Include<Text>()
            .Include<MatchTime>()
            .Build();
    }

    public override void Update(TimeSpan delta)
    {
        foreach (var matchEntity in _filter.Entities)
        {
            var matchTime = Get<MatchTime>(matchEntity).Value;

            matchTime += delta;

            Set(matchEntity, new MatchTime(matchTime));
        }
    }
}
