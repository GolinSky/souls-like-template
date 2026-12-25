using UnityEngine;

namespace SoulsLike.Gameplay.Enemy
{
    /// <summary>Moves and turns one enemy within the limits of its behaviour profile (stationary, locked facing).</summary>
    public sealed class EnemySteering
    {
        private readonly EnemyActor _actor;
        private readonly EnemyNavigationMotor _motor;

        public EnemySteering(EnemyActor actor, EnemyNavigationMotor motor)
        {
            _actor = actor;
            _motor = motor;
        }

        public void MoveTo(Vector3 position)
        {
            if (_actor.BehaviourProfile.RemainsStationary)
            {
                _motor.Stop();
                return;
            }

            _motor.SetDestination(position);
        }

        public void Face(Vector3 position, float turnSpeed, float deltaTime)
        {
            if (_actor.BehaviourProfile.LocksFacing)
            {
                return;
            }

            _motor.Face(position, turnSpeed, deltaTime);
        }

        public void Rotate(float degrees, float deltaTime)
        {
            if (_actor.BehaviourProfile.LocksFacing)
            {
                return;
            }

            _motor.Rotate(degrees, deltaTime);
        }
    }
}
