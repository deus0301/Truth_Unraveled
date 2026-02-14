using UnityEngine;

namespace Truth.Saving
{
    [System.Serializable]
    public struct SerializableVector2
    {
        float x, y;

        public SerializableVector2(Vector2 vector)
        {
            x = vector.x;
            y = vector.y;
        }

        public Vector2 ToVector2()
        {
            return new Vector2(x, y);
        }
    }
}