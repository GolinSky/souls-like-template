using UnityEngine;

namespace SoulsLike.Core
{
    internal class Timer : ITimer
    {
        private float _delay;
        private float _endTime;
        private bool _isRunning;
        private readonly System.Func<float> _currentTime;
        
        private float CurrentTime => _currentTime();
        
        public bool IsRunning => _isRunning;
        
        public bool IsComplete => _isRunning && CurrentTime >= _endTime;
        
        public float TimeLeft => _isRunning ? Mathf.Max(0f, _endTime - CurrentTime) : 0f;

        // Presentation only (audio cue spacing). Gameplay timers pass IGameplayClock.
        public Timer(float delay) : this(delay, () => Time.time)
        {
        }

        public Timer(float delay, System.Func<float> currentTime)
        {
            _delay = delay;
            _currentTime = currentTime;
            _isRunning = false;
        }

        public void Start()
        {
            _isRunning = true;
            _endTime = CurrentTime + _delay;
        }

        public void Stop()
        {
            _isRunning = false;
        }

        public void Reset()
        {
            _isRunning = false;
            _endTime = 0f;
        }

        public ITimer ChangeDuration(float newDelay)
        {
            _delay = newDelay;
            return this;
        }
    }
}
