namespace Arkanoid.Interfaces
{
    internal interface IGameObject
    {
        void Update();

        void Draw(Graphics g);

        Rectangle Bounds { get; }
    }
}
