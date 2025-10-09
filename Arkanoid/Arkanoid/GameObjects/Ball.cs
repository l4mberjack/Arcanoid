using Arkanoid.Interfaces;

namespace Arkanoid.GameObjects
{
    /// <summary>
    /// Мяч, отскакивающий от стен, платформы и блоков игры
    /// </summary>
    public class Ball : IGameObject
    {
        /// <summary>
        /// Позиция мяча
        /// </summary>
        public Point Position { get; private set; }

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

        public Ball(Point start)
        {
            Position = start;
        }

        public void Update()
        {
            // Движение мяча
            Position = new Point(
                (int)(Position.X + SpeedX),
                (int)(Position.Y + SpeedY)
            );

            // Проверка границ экрана
            if (Position.X - Radius <= 0 || Position.X + Radius >= 800)
            {
                SpeedX = -SpeedX;

            }
            if (Position.Y - Radius <= 0)
            {
                SpeedY = -SpeedY;
            }
        }

        public void BounceVertical() => SpeedY = -SpeedY;

        public void BounceHorizontal() => SpeedX = -SpeedX;

        public void Draw(Graphics g)
        {
            g.FillEllipse(Brushes.White, Bounds);
        }
    }
}
