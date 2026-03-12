using UnityEngine;

namespace ImasconoVR
{
    public static class VrUtils
    {
        /// <summary>
        /// Checks the distance between two Vector3 points.
        /// </summary>
        /// <param name="pointA">The first point.</param>
        /// <param name="pointB">The second point.</param>
        /// <returns>The distance between the two points.</returns>
        public static float CheckDistance(Vector3 pointA, Vector3 pointB)
        {
            return Vector3.Distance(pointA, pointB);
        }
    }
}