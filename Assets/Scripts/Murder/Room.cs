using UnityEngine;

namespace Truth.Murder
{
    public class Room : MonoBehaviour
    {
        [SerializeField] private string roomId; 
        [SerializeField] private Transform[] spawnPoints;
        
        public string RoomId => roomId;
        
        public Vector3 GetRandomSpawnPoint()
        {
            if (spawnPoints.Length == 0)
                return transform.position;
                
            return spawnPoints[Random.Range(0, spawnPoints.Length)].position;
        }
        
        public Transform[] GetSpawnPoints()
        {
            return spawnPoints;
        }
    }
}