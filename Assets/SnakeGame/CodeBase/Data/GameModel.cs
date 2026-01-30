using System;
using SnakeGame.Data.Snake;

namespace SnakeGame.Data
{
    [Serializable]
    public class GameModel
    {
        public SnakeModel SnakeModel { get; set; }
        public BoostersData BoostersData { get; set; }
    }
}
