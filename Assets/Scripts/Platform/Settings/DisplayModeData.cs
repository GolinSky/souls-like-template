using System;

namespace SoulsLike.Platform.Settings
{
    [Serializable]
    public sealed class DisplayModeData
    {
        public int Width;
        public int Height;
        public uint RefreshRateNumerator;
        public uint RefreshRateDenominator;
    }
}
