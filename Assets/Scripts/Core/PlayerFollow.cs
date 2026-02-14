using UnityEngine;

namespace Truth.Core
{
    public class PlayerFollow : MonoBehaviour
    {
        [SerializeField] private Transform player;
        [SerializeField] private Vector3 offset = new Vector3(0f, 0f, -10f);

        // Update is called once per frame
        void Update()
        {
            transform.position = player.position + offset;
        }
    }
}
