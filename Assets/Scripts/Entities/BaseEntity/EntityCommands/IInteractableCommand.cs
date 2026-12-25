using System.Threading;
using Cysharp.Threading.Tasks;
using SoulsLike.Interactions;
using UnityEngine;

namespace SoulsLike.Gameplay.Entities
{
    public interface IInteractableCommand : IEntityComponent, IInteractable
    {
        Transform GetInteractionAnchor(IEntity actor);
    }
}
