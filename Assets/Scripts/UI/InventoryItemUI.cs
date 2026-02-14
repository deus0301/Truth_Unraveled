using UnityEngine;
using UnityEngine.UI;
using Truth.Inventory;

namespace Truth.UI
{
    public class InventoryItemUI : MonoBehaviour
    {
        private ItemInfo item;

        public void Setup(ItemInfo itemInfo)
        {
            item = itemInfo;

            GetComponent<Button>().onClick.AddListener(OnClick);
        }

        private void OnClick()
        {
            Debug.Log("InventoryItemUI: Clicked on item " + item.itemName);
            if (item.category == ItemCategory.TEXT_CLUE)
            {
                TextClueUI.Instance.ShowClue(item);
            }
        }
    }
}
