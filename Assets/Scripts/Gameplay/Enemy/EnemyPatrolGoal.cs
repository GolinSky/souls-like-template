namespace SoulsLike.Gameplay.Enemy
{
    /// <summary>Owns the patrol route: the current point and the wait at it. Without a route the enemy stands idle.</summary>
    public sealed class EnemyPatrolGoal
    {
        private readonly EnemyActor _actor;
        private readonly EnemyNavigationMotor _motor;
        private readonly EnemySteering _steering;

        private float _patrolWaitUntil;
        private int _patrolIndex;
        private bool _waitingAtPatrolPoint;

        public EnemyPatrolGoal(
            EnemyActor actor,
            EnemyNavigationMotor motor,
            EnemySteering steering)
        {
            _actor = actor;
            _motor = motor;
            _steering = steering;
        }

        public void Decide(float now)
        {
            if (!_actor.HasPatrolPositions)
            {
                _motor.Stop();
                return;
            }

            if (!_waitingAtPatrolPoint
                && _motor.IsWithin(
                    _actor.PatrolPoints[_patrolIndex],
                    _actor.BehaviourProfile.ArrivalDistance))
            {
                _waitingAtPatrolPoint = true;
                _patrolWaitUntil = now + _actor.BehaviourProfile.PatrolWaitSeconds;
            }

            if (_waitingAtPatrolPoint && now < _patrolWaitUntil)
            {
                _motor.Stop();
                return;
            }

            if (_waitingAtPatrolPoint)
            {
                _waitingAtPatrolPoint = false;
                _patrolIndex = (_patrolIndex + 1) % _actor.PatrolPoints.Count;
            }

            _steering.MoveTo(_actor.PatrolPoints[_patrolIndex]);
        }
    }
}
