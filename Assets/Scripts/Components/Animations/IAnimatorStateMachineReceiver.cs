using UnityEngine;
using SoulsLike.Gameplay.Characters;

namespace SoulsLike.Gameplay.Animation
{
    public interface IAnimatorStateMachineReceiver
    {
        void OnEnter(AnimatorStateInfo stateInfo, int layerIndex, StateMachineName stateMachineName);
        void OnExit(AnimatorStateInfo stateInfo, int layerIndex, StateMachineName stateMachineName);
        void OnQueueCheck(AnimatorStateInfo stateInfo, int layerIndex, StateMachineName stateMachineName);
        void OnProgress(AnimatorStateInfo stateInfo, int layerIndex, StateMachineName stateMachineName);
    }
}
