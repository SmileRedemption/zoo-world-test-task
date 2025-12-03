using UnityEngine;

namespace Utilities
{
    public static class VectorExtension
    {
        public static Vector3 RotateY(this Vector3 v, float radians)
        {
            var cos = Mathf.Cos(radians);
            var sin = Mathf.Sin(radians);
            return new Vector3(v.x * cos - v.z * sin, v.y, v.x * sin + v.z * cos);
        }
    }
}