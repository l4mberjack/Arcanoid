namespace Arkanoid.Interfaces
{
    /// <summary>
    /// Обработчик событий мыши
    /// </summary>
    public interface IInputHandler
    {
        void HandleMouseMove(Point mousePosition);

        void HandleMouseClick(Point mousePosition);
    }
}
