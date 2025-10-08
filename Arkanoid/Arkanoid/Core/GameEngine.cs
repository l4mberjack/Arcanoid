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
        IEnumerable<IGameObject> IGameEngine.Objects => objects;
        private List<IGameObject> objects = new List<IGameObject>();

        private Paddle paddle;
        private Ball ball;

        private bool isRunnig = false;

        public GameEngine()
        {
            paddle = new Paddle(new Point(350, 550));
            ball = new Ball(new Point(390, 550));
            objects.Add((IGameObject)paddle);
            objects.Add((IGameObject)ball);

        }


        public void Reset() => throw new NotImplementedException();
        public void Update() => throw new NotImplementedException();
    }
}
