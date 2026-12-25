using NumericsVector2 = System.Numerics.Vector2;
using UnityEngine;

namespace SoulsLike.Extensions
{
    /// <summary>Converts runtime vectors for Unity-facing component APIs.</summary>
    public static class Vector2Ext
    {
        public static Vector2 ToUnityVector2(this NumericsVector2 value)
        {
            return new Vector2(value.X, value.Y);
        }
    }
}
