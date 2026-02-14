using UnityEngine;
using TMPro;
using UnityEngine.UI;
using Truth.Inventory;
using Truth.Events;

namespace Truth.UI
{
    public class TextClueUI : MonoBehaviour
    {
        public static TextClueUI Instance;

        [SerializeField] private GameObject panel;
        [SerializeField] private TextMeshProUGUI titleText;
        [SerializeField] private TextMeshProUGUI contentText;
        [SerializeField] private Button closeButton;

        private bool isOpen = false;

        void Awake()
        {
            if (Instance != null)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;

            panel.SetActive(false);
            closeButton.onClick.AddListener(ClosePanel);
        }

        void OnEnable()
        {
            if (EventManager.Instance != null)
                EventManager.Instance.inventoryEvents.OnTextClueRead += ShowClue;
        }

        void OnDisable()
        {
            if (EventManager.Instance != null)
                EventManager.Instance.inventoryEvents.OnTextClueRead -= ShowClue;
        }

        public void ShowClue(ItemInfo clue)
        {
            if (clue == null)
            {
                Debug.LogWarning("TextClueUI: Attempted to show null clue");
                return;
            }

            Debug.Log("TextClueUI: Showing clue " + clue.itemName);

            titleText.text = clue.itemName;
            contentText.text = clue.textContent;

            panel.SetActive(true);
            isOpen = true;

            Time.timeScale = 0f;
        }

        private void ClosePanel()
        {
            panel.SetActive(false);
            isOpen = false;
            Time.timeScale = 1f;
        }
    }
}
