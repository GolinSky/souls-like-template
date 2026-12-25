using UnityEngine;
using SoulsLike.Gameplay.Characters;

namespace SoulsLike.Gameplay.Animation
{
    public struct AnimatorStateMachineDto
    {
        public AnimatorStateInfo StateInfo { get; set; }
        public int LayerIndex { get; set; }
        public StateMachineName StateMachineName { get; set; }
        public StateMachineState State { get; set; }
    }
}
