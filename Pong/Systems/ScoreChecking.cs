using MoonTools.ECS;
using Pong.Components;
using Pong.Messages;

namespace Pong.Systems;

public class ScoreChecking : MoonTools.ECS.System
{
    private const int _pointsToWin = 10;
    private readonly Filter _scoreFilter;

    public ScoreChecking(World world)
        :base(world)
    {
        _scoreFilter = FilterBuilder
            .Include<Score>()
            .Build();
    }

    public override void Update(TimeSpan delta)
    {
        foreach(var entity in _scoreFilter.Entities)
        {
            var score = Get<Score>(entity).Value;

            if(score >= _pointsToWin) 
            {
                var batEntity = OutRelationSingleton<HasBat>(entity);
                var playerIndex = Get<Player>(batEntity).Index;

                Send(new EndGame(playerIndex));
            }
        }
    }
}
