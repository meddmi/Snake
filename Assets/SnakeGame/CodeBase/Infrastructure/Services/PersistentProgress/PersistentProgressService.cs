using SnakeGame.Data;

namespace SnakeGame.Infrastructure.Services.PersistentProgress
{
    public class PersistentProgressService : IPersistentProgressService
    {
        public GameModel Progress { get; set; }
    }
}
