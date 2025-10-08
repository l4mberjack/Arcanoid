namespace Arkanoid.Interfaces
{
    /// <summary>
    /// Интерфейс коллизии 
    /// </summary>
    internal interface ICollidable
    {
        void OnCollision(IGameObject gameObject);
    }
}
