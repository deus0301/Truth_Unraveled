using UnityEngine;
using Truth.Inventory;
using System;

namespace Truth.Events
{
    public class InventoryEvents
    {
        public event Action<ItemInfo> OnObjectCollected;
        public event Action<ItemInfo> OnTextClueRead;
        public event Action OnInventoryChanged;

        public void CollectObject(ItemInfo item)
        {
            OnObjectCollected?.Invoke(item);
        }
        public void ReadTextClue(ItemInfo clue)
        {
            OnTextClueRead?.Invoke(clue);
        }
        public void InventoryChanged()
        {
            OnInventoryChanged?.Invoke();
        }
    }
}