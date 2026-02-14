using UnityEngine;
using Truth.Events;

namespace Truth.Inventory
{
    public class TextClueInteractable : MonoBehaviour
    {
        public ItemInfo clueInfo;
        [SerializeField] private GameObject interactPrompt;
        
        private bool playerInRange = false;

        private void Awake() {
            interactPrompt = GameObject.FindWithTag("Interactable");
        }

        void Start()
        {
            if(!interactPrompt.activeSelf) return;
            interactPrompt.SetActive(false);
        }

        void Update()
        {
            if (!playerInRange) return;

            if (FindFirstObjectByType<Control.PlayerController>().frameInput.Interact)
            {
                ShowClueText();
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
        
        private void ShowClueText()
        {
            EventManager.Instance.inventoryEvents.ReadTextClue(clueInfo);
            Destroy(gameObject);
        }
    }
}
