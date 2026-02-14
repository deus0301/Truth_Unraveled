using UnityEngine;
using System.Collections.Generic;
using Truth.Events;
using Truth.Saving;
using UnityEngine.UI;

namespace Truth.Inventory
{
    public class PlayerInventory : MonoBehaviour, ISaveable
    {
        public Dictionary<string, bool> collectedItems;      // Weapons & physical identifier
        public Dictionary<string, bool> discoveredTextClues; // Text clues read
        
        void Awake()
        {
            collectedItems = new Dictionary<string, bool>();
            discoveredTextClues = new Dictionary<string, bool>();
        }

        void Start()
        {
            EventManager.Instance.inventoryEvents.OnObjectCollected += AddCollectedItem;
            EventManager.Instance.inventoryEvents.OnTextClueRead += MarkTextClueAsRead;
        }
        
        void OnDestroy()
        {
            if (EventManager.Instance != null)
            {
                EventManager.Instance.inventoryEvents.OnObjectCollected -= AddCollectedItem;
                EventManager.Instance.inventoryEvents.OnTextClueRead -= MarkTextClueAsRead;
            }
        }

        private void AddCollectedItem(ItemInfo item)
        {
            collectedItems[item.itemId] = true;
        }
        
        private void MarkTextClueAsRead(ItemInfo clue)
        {
            discoveredTextClues[clue.itemId] = true;
        }
        
        public void RemoveAllIdentifiers()
        {
            List<string> toRemove = new List<string>();
            foreach (var kvp in collectedItems)
            {
                ItemInfo info = GetItemInfoById(kvp.Key);
                if (info != null && info.category == ItemCategory.IDENTIFIER)
                {
                    toRemove.Add(kvp.Key);
                }
            }
            
            foreach (string id in toRemove)
            {
                collectedItems[id] = false;
            }
        }
        
        public void RemoveMostWeapons()
        {
            List<string> weaponIds = new List<string>();
            foreach (var kvp in collectedItems)
            {
                ItemInfo info = GetItemInfoById(kvp.Key);
                if (info != null && info.category == ItemCategory.WEAPON && kvp.Value)
                {
                    weaponIds.Add(kvp.Key);
                }
            }
            
            int keepCount = Random.Range(1, 3);
            for (int i = 0; i < weaponIds.Count - keepCount; i++)
            {
                int randomIndex = Random.Range(0, weaponIds.Count);
                collectedItems[weaponIds[randomIndex]] = false;
                weaponIds.RemoveAt(randomIndex);
            }
        }

        private ItemInfo GetItemInfoById(string itemId)
        {
            ItemInfo[] allItems = Resources.LoadAll<ItemInfo>("Items");
            foreach (ItemInfo item in allItems)
            {
                if (item.itemId == itemId)
                {
                    return item;
                }
            }
            return null;
        }

        public bool HasCollected(string itemId)
        {
            return collectedItems.ContainsKey(itemId) && collectedItems[itemId];
        }

        public bool HasCollectedTextClue(string itemId)
        {
            return discoveredTextClues.ContainsKey(itemId) && discoveredTextClues[itemId];
        }
        
        public void ClearDiscoveredTextClues()
        {
            discoveredTextClues.Clear();
        }

        public object CaptureState()
        {
            return new SaveData
            {
                collectedItems = new Dictionary<string, bool>(collectedItems),
                discoveredTextClues = new Dictionary<string, bool>(discoveredTextClues)
            };
        }

        public void RestoreState(object state)
        {
            if (state is SaveData data)
            {
                collectedItems = new Dictionary<string, bool>(data.collectedItems);
                discoveredTextClues = new Dictionary<string, bool>(data.discoveredTextClues);
            }
            if (EventManager.Instance != null)
            {
                EventManager.Instance.inventoryEvents.InventoryChanged();
            }
        }

        public Dictionary<string, bool> GetCollectedItems()
        {
            return collectedItems;
        }

        public Dictionary<string, bool> GetDiscoveredTextClues()
        {
            return discoveredTextClues;
        }

        
        [System.Serializable]
        private class SaveData
        {
            public Dictionary<string, bool> collectedItems;
            public Dictionary<string, bool> discoveredTextClues;
        }
    }
}