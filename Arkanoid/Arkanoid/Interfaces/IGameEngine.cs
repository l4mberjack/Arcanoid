namespace Arkanoid.Interfaces
{
    /// <summary>
    /// Интерфейс движка игры
    /// </summary>
    public interface IGameEngine
    {
        IEnumerable<IGameObject> Objects { get; }

        void Update(int formWidth, int formHeight);

        void Reset(int formWidth, int formHeight);

        void MovePaddle(int mouseX);

        void Start();
    }
}
