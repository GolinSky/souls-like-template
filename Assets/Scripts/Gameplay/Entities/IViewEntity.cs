namespace SoulsLike.Gameplay.Entities
{
    public interface IViewEntity : IEntityComponent
    {
        long Id { get; }
        EntityType EntityType { get; }
    }
}
