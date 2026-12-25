namespace Prospector.Utility.Timer
{
    public static class TimerFactory
    {
        public static ITimer ConstructTimer(float delay = 0f)
        {
            return new Timer(delay);
        }

        public static ITimer ConstructTimer(float delay, System.Func<float> currentTime)
        {
            return new Timer(delay, currentTime);
        }
    }
}
