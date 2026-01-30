using System.Collections.Generic;
using System.Linq;
using SnakeGame.StaticData;
using SnakeGame.StaticData.Boosters;
using UnityEngine;

namespace SnakeGame.Infrastructure.Services.StaticData
{
    public class StaticDataService : IStaticDataService
    {
        private const string StaticDataSnakePath = "StaticData/SnakeConfig";
        private const string StaticDataBoosters = "StaticData/Boosters";

        public SnakeConfig SnakeConfig { get; private set; }
        public Dictionary<SnakeSegmentType, SnakeSegmentConfig> SnakeSegments { get; private set; }
        public List<BoosterConfig> Boosters { get; private set; }

        public void LoadData()
        {
            SnakeConfig = Resources.Load<SnakeConfig>(StaticDataSnakePath);
            SnakeSegments = SnakeConfig.SegmentsConfig.ToDictionary(config => config.Type);
            
            Boosters = Resources.LoadAll<BoosterConfig>(StaticDataBoosters).ToList();
        }
    }
}
