using UnityEngine;

namespace DancingLine.Extension
{
    public static class MathExtension
    {
        public static bool ApproximatelyTo(this Vector3 a, Vector3 b, float tolerance)
        {
            return Mathf.Abs(a.x - b.x) <= tolerance &&
                Mathf.Abs(a.y - b.y) <= tolerance &&
                Mathf.Abs(a.z - b.z) <= tolerance;
        }

        public static bool ApproximatelyTo_Y(this Quaternion a, Quaternion b, float angleTolerance_degrees)
        {
            Vector3 forwardA = a * Vector3.forward;
            Vector3 forwardB = b * Vector3.forward;
            forwardA.y = 0;
            forwardB.y = 0;
            return Vector3.Angle(forwardA.normalized, forwardB.normalized) <= angleTolerance_degrees;
        }

        public static bool ApproximatelyTo(this Quaternion a, Quaternion b, float angleTolerance_degrees)
        {
            return Quaternion.Angle(a, b) <= angleTolerance_degrees;
        }

    }
}