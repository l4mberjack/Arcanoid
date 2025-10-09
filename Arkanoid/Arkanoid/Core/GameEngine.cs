using Arkanoid.GameObjects;
using Arkanoid.Interfaces;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;

namespace Arkanoid.Core
{
    /// <summary>
    /// Класс игрового движка
    /// </summary>
    public class GameEngine : IGameEngine
    {
        public IEnumerable<IGameObject> Objects => objects;

        private List<IGameObject> objects = new();
        private List<Brick> bricks = new();

        private Paddle paddle;
        private Ball ball;

        public bool isRunning = false;

        /// <summary>
        /// Конструктор движка игры
        /// </summary>
        public GameEngine(int formWidth, int formHeight)
        {
            paddle = new Paddle(new Point(formWidth / 2 - 50, formHeight - 50));

            ball = new Ball(new Point(formWidth / 2, formHeight - 70));

            objects.Add(paddle);
            objects.Add(ball);

            CreateBricks(formWidth);
        }

        /// <summary>
        /// Запуск игры
        /// </summary>
        public void Start() => isRunning = true;

        public void Reset(int formWidth, int formHeight)
        {
            objects.Clear();
            bricks.Clear();
            isRunning = false;

            paddle = new Paddle(new Point(formWidth / 2 - 50, formHeight - 50));
            ball = new Ball(new Point(formWidth / 2, formHeight - 70));

            objects.Add(paddle);
            objects.Add(ball);

            CreateBricks(formWidth);
        }

        /// <summary>
        /// Проверка хода игры, обновление блоков
        /// </summary>
        public void Update(int formWidth, int formHeight)
        {
            if (!isRunning)
            {
                return;
            }

            foreach (var obj in objects)
            {
                obj.Update();
            }

            CheckCollisions(formWidth, formHeight);
            RemoveDestroyedBricks();

            if (bricks.Count == 0)
            {
                isRunning = false;
                MessageBox.Show("Поздравляем! Вы выиграли!", "Victory");
                Reset(formWidth, formHeight);
            }
        }

        /// <summary>
        /// Движение платформы
        /// </summary>
        public void MovePaddle(int mouseX) => paddle.MoveTo(mouseX);

        private void CreateBricks(int formWidth)
        {
            var startX = 5;
            var startY = 0;
            var spacing = 5;

            var brickWidth = 60;
            var brickHeight = 20;

            var bricksPerRow = formWidth / (brickWidth + spacing);

            for (int row = 0; row < 6; row++)
            {
                for (int col = 0; col < bricksPerRow; col++)
                {
                    var brick = new Brick(new Point(
                        startX + col * (brickWidth + spacing),
                        startY + row * (brickHeight + spacing)
                    ));

                    bricks.Add(brick);
                    objects.Add(brick);
                }
            }
        }

        private void RemoveDestroyedBricks()
        {
            foreach (var brick in bricks.Where(b => b.HealthPoint <= 0).ToList())
            {
                bricks.Remove(brick);
                objects.Remove(brick);
            }
        }

        private void CheckCollisions(int formWidth, int formHeight)
        {
            if (ball.Bounds.IntersectsWith(paddle.Bounds))
            {
                ball.Position = new Point(
                    ball.Position.X,
                    paddle.Bounds.Top - ball.Radius * 2
                    );

                ball.BounceVertical();

                // Отскоки
                int hitPos = (ball.Bounds.X + ball.Bounds.Width / 2) - paddle.Bounds.X;
                float offset = (float)(hitPos - paddle.Bounds.Width / 2) / (paddle.Bounds.Width / 2);
                ball.SpeedX += offset * 4f;
            }

            foreach (var brick in bricks)
            {
                if (ball.Bounds.IntersectsWith(brick.Bounds))
                {
                    ball.BounceVertical();
                    brick.HealthPoint--;
                    break;
                }
            }

            // Мяч упал ниже экрана — сброс игры
            if (ball.Bounds.Bottom >= formHeight)
            {
                isRunning = false;
                Reset(formWidth, formHeight);
            }

            // Левый/правый край
            if (ball.Bounds.Left <= 0)
            {
                ball.Position = new Point(ball.Radius, ball.Position.Y);
                ball.BounceHorizontal();
            }
            else if (ball.Bounds.Right >= formWidth)
            {
                ball.Position = new Point(formWidth - ball.Radius, ball.Position.Y);
                ball.BounceHorizontal();
            }

            // Верхний край
            if (ball.Bounds.Top <= 0)
            {
                ball.Position = new Point(ball.Position.X, ball.Radius);
                ball.BounceVertical();
            }
        }
    }
}
