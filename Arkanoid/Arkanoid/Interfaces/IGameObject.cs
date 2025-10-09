namespace Arkanoid.Interfaces
{
    public interface IGameObject
    {
        void Update();

        void Draw(Graphics g);

        Rectangle Bounds { get; }
    }
}
