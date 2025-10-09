namespace Arkanoid.Interfaces
{
    public interface IGameEngine
    {
        IEnumerable<IGameObject> Objects { get; }

        void Update();

        void Reset();
    }
}
