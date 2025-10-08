namespace Arkanoid.Interfaces
{
    internal interface IGameEngine
    {
        IEnumerable<IGameObject> Objects { get; }

        void Update();

        void Reset();
    }
}
