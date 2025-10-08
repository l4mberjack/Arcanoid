namespace Arkanoid.Interfaces
{
    /// <summary>
    /// Обработчик событий мыши
    /// </summary>
    internal interface IInputHandler
    {
        void HandleMouseMove(Point mousePosition);

        void HandleMouseClick(Point mousePosition);
    }
}
