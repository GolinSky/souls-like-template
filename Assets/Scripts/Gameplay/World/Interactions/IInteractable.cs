using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using SoulsLike.Gameplay.Entities;

namespace SoulsLike.Gameplay.World
{
    public interface IInteractable
    {
        bool CanInteract(IEntity actor);
        InteractionPrompt GetPrompt(IEntity actor);
        InteractionPrompt GetFailurePrompt(IEntity actor);
        UniTask InteractAsync(IEntity actor, CancellationToken token);
        Transform InteractionAnchor { get; }
    }
}
