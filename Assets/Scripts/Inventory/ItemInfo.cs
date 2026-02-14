using UnityEngine;

namespace Truth.Inventory
{    
    public enum ItemCategory
    {
        WEAPON,
        IDENTIFIER,
        TEXT_CLUE
    }

    [CreateAssetMenu(fileName = "New Item", menuName = "Inventory/Item")]
    public class ItemInfo : ScriptableObject
    {
        public string itemId;
        public string itemName;
        public GameObject prefab;
        public ItemCategory category;
        
        public string textContent;
        public bool isInteractableOnly;
        public string suspectId;
    }
}

