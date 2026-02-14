using UnityEngine;
using Truth.Events;
using Truth.Core;

namespace Truth.Inventory
{
    public class InventoryItem : MonoBehaviour
    {
        public ItemInfo info;
        [SerializeField] private GameObject interactPrompt;

        private bool playerInRange;
        private PlayerInput playerInput;

        private void Awake()
        {
            playerInput = FindFirstObjectByType<PlayerInput>();
            interactPrompt = GameObject.FindWithTag("Interactable");
        }

        void Update()
        {
            if (!playerInRange) return;

            if (playerInput.frame.Interact)
            {
                Debug.Log("Collected " + info.itemName);
                EventManager.Instance.inventoryEvents.CollectObject(info);
                Destroy(gameObject);
            }
        }

        void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
                playerInRange = true;
                interactPrompt?.SetActive(true);
            }
        }

        void OnTriggerExit2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
                playerInRange = false;
                interactPrompt?.SetActive(false);
            }
        }
    }
}
