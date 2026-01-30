using System.Collections.Generic;
using SnakeGame.StaticData;
using SnakeGame.StaticData.Boosters;

namespace SnakeGame.Infrastructure.Services.StaticData
{
    public interface IStaticDataService: IService
    {
        void LoadData();
        SnakeConfig SnakeConfig { get; }
        Dictionary<SnakeSegmentType, SnakeSegmentConfig> SnakeSegments { get; }
        List<BoosterConfig> Boosters { get; }
    }
}
