using Arkanoid.Interfaces;

namespace Arkanoid.Input
{
    public class MouseInputHandler : IInputHandler
    {
        private readonly IGameEngine engine;
        public void HandleMouseClick(Point mousePosition) => throw new NotImplementedException();
        public void HandleMouseMove(Point mousePosition) => throw new NotImplementedException();
    }
}
