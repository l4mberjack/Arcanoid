
using Arkanoid.Interfaces;

namespace Arkanoid.GameObjects
{
    /// <summary>
    /// Мяч, отскакивающий от стен, платформы и блоков игры
    /// </summary>
    public class Ball : IGameObject
    {
        private Point point;

        /// <summary>
        /// Позиция шара по X
        /// </summary>
        public int PositionX { get; set; }

        /// <summary>
        /// Позиция шара по Y
        /// </summary>
        public int PositionY { get; set; }

        public Rectangle Bounds => throw new NotImplementedException();

        public Ball(Point point)
        {
            this.point = point;
            PositionX = point.X;
            PositionY = point.Y;
        }

        public void Update() => throw new NotImplementedException();
        public void Draw(Graphics g) => throw new NotImplementedException();
    }
}
