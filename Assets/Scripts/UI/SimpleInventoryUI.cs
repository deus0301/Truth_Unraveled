using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Truth.Events;
using Truth.Inventory;

namespace Truth.UI
{
    public class SimpleInventoryUI : MonoBehaviour
    {
        [SerializeField] private Transform weaponsContainer;
        [SerializeField] private Transform cluesContainer;
        [SerializeField] private GameObject itemPrefab;

        void Start()
        {
            if (EventManager.Instance != null)
            {
                EventManager.Instance.inventoryEvents.OnObjectCollected += OnItemCollected;
                EventManager.Instance.inventoryEvents.OnTextClueRead += OnClueRead;

                RebuildFromInventory();
            }
        }

        void OnEnable()
        {
            if (EventManager.Instance != null)
                EventManager.Instance.inventoryEvents.OnInventoryChanged += RebuildFromInventory;
        }

        void OnDisable()
        {
            if (EventManager.Instance != null)
                EventManager.Instance.inventoryEvents.OnInventoryChanged -= RebuildFromInventory;
        }

        void OnDestroy()
        {
            if (EventManager.Instance != null)
            {
                EventManager.Instance.inventoryEvents.OnObjectCollected -= OnItemCollected;
                EventManager.Instance.inventoryEvents.OnTextClueRead -= OnClueRead;
            }
        }

        // ===============================
        // 🔁 FULL REBUILD (NEW)
        // ===============================
        private void RebuildFromInventory()
        {
            ClearWeapons();
            ClearClues();

            PlayerInventory inventory = FindFirstObjectByType<PlayerInventory>();
            if (inventory == null) return;

            foreach (var kvp in inventory.GetCollectedItems())
            {
                if (!kvp.Value) continue;

                ItemInfo item = GetItemInfoById(kvp.Key);
                if (item == null) continue;

                if (item.category == ItemCategory.WEAPON)
                {
                    CreateItemDisplay(item, weaponsContainer);
                }
            }

            foreach (var kvp in inventory.GetDiscoveredTextClues())
            {
                if (!kvp.Value) continue;

                ItemInfo clue = GetItemInfoById(kvp.Key);
                if (clue == null) continue;

                CreateItemDisplay(clue, cluesContainer);
            }
        }

        // ===============================
        // EVENT HANDLERS (UNCHANGED)
        // ===============================
        private void OnItemCollected(ItemInfo item)
        {
            if (item.category == ItemCategory.WEAPON)
            {
                CreateItemDisplay(item, weaponsContainer);
            }
        }

        private void OnClueRead(ItemInfo clue)
        {
            CreateItemDisplay(clue, cluesContainer);
        }

        // ===============================
        // UI SPAWN
        // ===============================
        private void CreateItemDisplay(ItemInfo item, Transform container)
        {
            GameObject display = Instantiate(itemPrefab, container);

            TextMeshProUGUI text = display.GetComponentInChildren<TextMeshProUGUI>();
            if (text != null)
                text.text = item.itemName;

            Image image = display.GetComponentInChildren<Image>();
            if (image != null && item.prefab != null)
            {
                SpriteRenderer sr = item.prefab.GetComponentInChildren<SpriteRenderer>();
                if (sr != null)
                    image.sprite = sr.sprite;
            }
            
            InventoryItemUI itemUI = display.GetComponent<InventoryItemUI>();
            if (itemUI != null)
            {
                itemUI.Setup(item);
            }
        }

        // ===============================
        // CLEAR METHODS (UNCHANGED)
        // ===============================
        public void ClearWeapons()
        {
            if (weaponsContainer == null) return;

            for (int i = weaponsContainer.childCount - 1; i >= 0; i--)
            {
                Destroy(weaponsContainer.GetChild(i).gameObject);
            }
        }

        public void ClearClues()
        {
            if (cluesContainer == null) return;

            for (int i = cluesContainer.childCount - 1; i >= 0; i--)
            {
                Destroy(cluesContainer.GetChild(i).gameObject);
            }
        }

        // ===============================
        // HELPERS
        // ===============================
        private ItemInfo GetItemInfoById(string itemId)
        {
            ItemInfo[] allItems = Resources.LoadAll<ItemInfo>("Items");
            foreach (ItemInfo item in allItems)
            {
                if (item.itemId == itemId)
                    return item;
            }
            return null;
        }
    }
}
