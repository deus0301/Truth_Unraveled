using Truth.Inventory;
using UnityEngine;

namespace Truth.Murder
{
    [CreateAssetMenu(fileName = "New Suspect", menuName = "Game/Suspect")]
    public class SuspectInfo : ScriptableObject
    {
        public string suspectId;
        public string suspectName;
        public Sprite portrait;
        
        public GameObject identifierPrefab;
        public Sprite identifierSprite;     
        public string identifierName;       
        public string identifierDescription;
        
        public ItemInfo textClueA;
        public ItemInfo textClueB;
    }
}