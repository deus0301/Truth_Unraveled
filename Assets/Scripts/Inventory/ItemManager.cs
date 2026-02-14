using UnityEngine;
using System.Collections.Generic;

namespace Truth.Inventory
{
    public class ItemManager : MonoBehaviour
    {
        public Dictionary<string, bool> itemMap;

            void Start()
            {
                itemMap = CreateItemMap();
            }

            private Dictionary<string, bool> CreateItemMap()
            {
                ItemInfo[] itemInfos = Resources.LoadAll<ItemInfo>("Items");

                Dictionary<string, bool> _items = new Dictionary<string, bool>();
                
                for (int i = 0; i < itemInfos.Length; i++)
                {
                    ItemInfo info = itemInfos[i];
                    
                    if (info == null)
                    {
                        continue;
                    }
                    
                    if (string.IsNullOrEmpty(info.itemId))
                    {
                        continue;
                    }
                    
                    if(_items.ContainsKey(info.itemId))
                    {
                        continue;
                    }
                    
                    _items[info.itemId] = false;
                }
            
                return _items;
            }
    }
}
