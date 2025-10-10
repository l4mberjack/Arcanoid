using Arkanoid.Interfaces;

namespace Arkanoid.GameObjects
{
    /// <summary>
    /// Мяч, отскакивающий от стен, платформы и блоков игры
    /// </summary>
    public class Ball : IGameObject, IUpdatable
    {
        /// <summary>
        /// Позиция мяча
        /// </summary>
        public Point Position { get; set; }

        /// <summary>
        /// Радиус мяча
        /// </summary>
        public int Radius { get; } = 8;

        /// <summary>
        /// Скорость мяча по X
        /// </summary>
        public float SpeedX { get; set; } = 4f;

        /// <summary>
        /// Скорость мяча по Y
        /// </summary>
        public float SpeedY { get; set; } = -4f;

        public Rectangle Bounds => new Rectangle(
            Position.X - Radius,
            Position.Y - Radius,
            Radius * 2,
            Radius * 2
        );

        /// <summary>
        /// Конструктор мяча
        /// </summary>
        /// <param name="start"></param>
        public Ball(Point start)
        {
            Position = start;
        }

        /// <summary>
        /// Обновление позиции мяча
        /// </summary>
        public void Update()
        {
            // Движение мяча
            Position = new Point(
                (int)(Position.X + SpeedX),
                (int)(Position.Y + SpeedY)
            );
        }

        /// <summary>
        /// Вертикальный отскок
        /// </summary>
        public void BounceVertical() => SpeedY = -SpeedY;

        public void BounceHorizontal() => SpeedX = -SpeedX;

        /// <summary>
        /// Отрисовка мяча
        /// </summary>
        public void Draw(Graphics g)
        {
            g.FillEllipse(Brushes.DarkSalmon, Bounds);
        }
    }
}
