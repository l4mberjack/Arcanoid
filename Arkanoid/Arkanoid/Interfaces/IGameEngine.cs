namespace Arkanoid.Interfaces
{
    /// <summary>
    /// Интерфейс движка игры
    /// </summary>
    public interface IGameEngine
    {
        /// <summary>
        /// Объекты игры
        /// </summary>
        IEnumerable<IGameObject> Objects { get; }

        /// <summary>
        /// Обновление состояний объектов игры
        /// </summary>
        void Update(int formWidth, int formHeight);

        /// <summary>
        /// Перезапуск игры
        /// </summary>
        void Reset(int formWidth, int formHeight);

        /// <summary>
        /// Двигать платформу
        /// </summary>
        void MovePaddle(int mouseX);

        /// <summary>
        /// Запуск игры 
        /// </summary>
        void Start();
    }
}
