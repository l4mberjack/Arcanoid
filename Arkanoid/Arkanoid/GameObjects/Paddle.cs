
using Arkanoid.Interfaces;

namespace Arkanoid.GameObjects
{
    /// <summary>
    /// Платформа игрока
    /// </summary>
    public class Paddle : IGameObject
    {
        private Point point;

        /// <summary>
        /// Позиция платформы по X
        /// </summary>
        public int PositionX { get; set; }

        /// <summary>
        /// Позиция платформы по Y
        /// </summary>
        public int PositionY { get; set; }

        public Rectangle Bounds => throw new NotImplementedException();

        public Paddle(Point point)
        {
            this.point = point;
            PositionX = point.X;
            PositionY = point.Y;
        }

        public void Update() => throw new NotImplementedException();
        public void Draw(Graphics g) => throw new NotImplementedException();
    }
}
