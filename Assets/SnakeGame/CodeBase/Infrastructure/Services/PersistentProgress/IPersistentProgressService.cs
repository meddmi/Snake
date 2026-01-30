using SnakeGame.Data;

namespace SnakeGame.Infrastructure.Services.PersistentProgress
{
    public interface IPersistentProgressService: IService
    {
        GameModel Progress { get; set; }
    }
}