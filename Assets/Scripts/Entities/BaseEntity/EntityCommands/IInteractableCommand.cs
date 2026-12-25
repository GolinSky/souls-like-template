using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using SoulsLike.Gameplay.World;

namespace SoulsLike.Gameplay.Entities
{
    public interface IInteractableCommand : IEntityComponent, IInteractable
    {
        Transform GetInteractionAnchor(IEntity actor);
    }
}
