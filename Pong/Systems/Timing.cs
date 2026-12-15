using MoonTools.ECS;
using Pong.Components;
using Timer = Pong.Components.Timer;

namespace Pong.Systems;

public class Timing : MoonTools.ECS.System
{
    private readonly Filter _timerFilter;

    public Timing(World world)
        :base(world)
    {
        _timerFilter = FilterBuilder
            .Include<Timer>()
            .Build();
    }

    public override void Update(TimeSpan delta)
    {
        foreach (var entity in _timerFilter.Entities)
        {
            var timer = Get<Timer>(entity);
            var time = timer.Value - (float)delta.TotalSeconds;

            if(time <= 0)
            {
                if(Has<Freeze>(entity))
                {
                    Remove<Freeze>(entity);
                    Remove<Timer>(entity);

                    return;
                }
            }

            Set(entity, new Timer(time));
        }
    }
}
