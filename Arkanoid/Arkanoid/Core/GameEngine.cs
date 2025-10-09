using Arkanoid.GameObjects;
using Arkanoid.Interfaces;

namespace Arkanoid.Core
{
    /// <summary>
    /// Основной движок игры.
    /// Отвечает за обновление объектов, обработку столкновений
    /// и управлением состояний игры
    /// </summary>
    public class GameEngine : IGameEngine
    {
        public IEnumerable<IGameObject> Objects => objects;

        private List<IGameObject> objects = new();
        private List<Brick> bricks = new();

        private Paddle paddle;
        private Ball ball;

        private bool isRunning = false;

        public GameEngine()
        {
            paddle = new Paddle(new Point(350, 550));
            ball = new Ball(new Point(390, 540));

            objects.Add(paddle);
            objects.Add(ball);
            CreateBricks();
        }

        private void CreateBricks()
        {
            var startX = 50;
            var startY = 50;
            var spacing = 5;

            for (var row = 0; row < 5; row++)
            {
                for (var col = 0; col < 10; col++)
                {
                    var brick = new Brick(new Point(
                        startX + col * (60 + spacing),
                        startY + row * (20 + spacing)
                    ));

                    bricks.Add(brick);
                    objects.Add(brick);
                }
            }
        }

        /// <summary>
        /// Запуск игры
        /// </summary>
        public void Start() => isRunning = true;

        public void Reset()
        {
            objects.Clear();
            bricks.Clear();
            isRunning = false;

            paddle.MoveTo(350);
            ball = new Ball(new Point(390, 540));

            objects.Add(paddle);
            objects.Add(ball);
            CreateBricks();
        }

        public void Update()
        {
            if (!isRunning)
            {

                return;
            }

            foreach (var obj in objects)
            {

                obj.Update();
            }

            CheckCollisions();
            RemoveDestroyedBricks();
        }

        private void RemoveDestroyedBricks()
        {
            foreach (var brick in bricks.Where(b => b.HealthPoint <= 0).ToList())
            {
                bricks.Remove(brick);
                objects.Remove(brick);
            }
        }
        private void CheckCollisions() => throw new NotImplementedException();
    }
}
