using System.Collections.Generic;
using UnityEngine;

namespace SoulsLike.Ui.Base
{
    /// <summary>Smooths a bar fill and replays it on the trailing bar one second later.</summary>
    public sealed class TrailingFill
    {
        private const float TRAILING_DELAY = 1f;
        private const float FILL_LERP_SPEED = 10f;

        private readonly Queue<PendingFill> _pendingFills = new();
        private float _elapsedTime;

        public float Target { get; private set; } = 1f;
        public float Current { get; private set; } = 1f;
        public float Trailing { get; private set; } = 1f;

        public void SetTarget(float current, float max)
        {
            Target = Mathf.Clamp01(max > 0f ? current / max : 0f);
        }

        public void Reset()
        {
            _pendingFills.Clear();
            _elapsedTime = 0f;
            Target = 1f;
            Current = 1f;
            Trailing = 1f;
        }

        public void Tick(float deltaTime)
        {
            _elapsedTime += deltaTime;

            float previous = Current;
            Current = Mathf.Lerp(Current, Target, deltaTime * FILL_LERP_SPEED);
            if (Mathf.Approximately(Current, Target))
            {
                Current = Target;
            }

            if (Current != previous)
            {
                _pendingFills.Enqueue(new PendingFill(Current, _elapsedTime + TRAILING_DELAY));
            }

            while (_pendingFills.Count > 0 && _pendingFills.Peek().ApplyAt <= _elapsedTime)
            {
                Trailing = _pendingFills.Dequeue().Value;
            }
        }

        private readonly struct PendingFill
        {
            public PendingFill(float value, float applyAt)
            {
                Value = value;
                ApplyAt = applyAt;
            }

            public float Value { get; }
            public float ApplyAt { get; }
        }
    }
}
