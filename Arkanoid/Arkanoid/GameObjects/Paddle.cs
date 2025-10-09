using Arkanoid.Interfaces;

namespace Arkanoid.GameObjects
{
    /// <summary>
    /// Платформа игрока
    /// </summary>
    public class Paddle : IGameObject
    {
        /// <summary>
        /// Позиция платформы
        /// </summary>
        public Point Position { get; private set; }

        /// <summary>
        /// Размер платформы
        /// </summary>
        public Size Size { get; } = new Size(100, 15);

        /// <summary>
        /// Скорость платформы
        /// </summary>
        public int Speed { get; } = 10;

        /// <summary>
        /// Границы платформы
        /// </summary>
        public Rectangle Bounds => new Rectangle(Position, Size);


        /// <summary>
        /// Конструктор платформы
        /// </summary>
        public Paddle(Point point)
        {
            Position = point;
        }

        public void Update() { }

        public void Draw(Graphics g)
        {
            g.FillRectangle(Brushes.CadetBlue, Bounds);
        }

        /// <summary>
        /// Движение платформы
        /// </summary>
        public void MoveTo(int mouseX)
        {
            // Центр платформы по X должен совпадать с положением мыши
            var newX = mouseX - Size.Width / 2;

            // Ограничение по размеру окна
            newX = Math.Max(0, Math.Min(newX, 800 - Size.Width));

            Position = new Point(newX, Position.Y);
        }
    }
}
