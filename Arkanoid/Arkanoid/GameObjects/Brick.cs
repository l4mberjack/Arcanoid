using Arkanoid.Interfaces;

namespace Arkanoid.GameObjects
{
    /// <summary>
    /// Разрушаемый кирпич
    /// </summary>
    public class Brick : IGameObject
    {
        /// <summary>
        /// Цвет кирпича
        /// </summary>
        public Color Color { get; set; } = Color.Chocolate;

        /// <summary>
        /// Размер кирпича
        /// </summary>
        public Size Size { get; } = new Size(60, 20);

        /// <summary>
        /// Здоровье кирпича
        /// </summary>
        public int HealthPoint { get; set; } = 1;

        /// <summary>
        /// Позиция кирпича
        /// </summary>
        public Point Position { get; private set; }

        /// <summary>
        /// Границы кирпича
        /// </summary>
        public Rectangle Bounds => new Rectangle(Position, Size);

        /// <summary>
        /// Конструктор кирпича
        /// </summary>
        public Brick(Point position)
        {
            Position = position;
        }

        /// <summary>
        /// Отрисовка кирпича
        /// </summary>
        public void Draw(Graphics g)
        {
            using var brush = new SolidBrush(Color);
            g.FillRectangle(brush, Bounds);
            g.DrawRectangle(Pens.Black, Bounds);
        }

        public void Update() { }
    }
}
