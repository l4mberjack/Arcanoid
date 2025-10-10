namespace Arkanoid.Interfaces
{
    /// <summary>
    /// Интерфейс объектов на форме
    /// </summary>
    public interface IGameObject
    {
        void Draw(Graphics g);

        Rectangle Bounds { get; }
    }
}
