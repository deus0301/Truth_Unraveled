using UnityEngine;
using Truth.Game;
using Truth.Control;

namespace Truth.UI
{
    public class GuessInteractable : MonoBehaviour
    {
        [SerializeField] private GuessUI guessUI;
        [SerializeField] private GameObject interactPrompt;

        private bool playerNearby;

        void Start()
        {
            interactPrompt?.SetActive(false);
        }

        void Update()
        {
            if (!playerNearby) return;
            if (guessUI.IsOpen) return;

            if (FindFirstObjectByType<PlayerController>().frameInput.Interact)
            {
                guessUI.Open(
                    GameManager.Instance.GetAllSuspectNames(),
                    GameManager.Instance.GetAllWeaponNames(),
                    GameManager.Instance.GetAllRoomNames()
                );
            }
        }

        void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
                playerNearby = true;
                interactPrompt?.SetActive(true);
            }
        }

        void OnTriggerExit2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
                playerNearby = false;
                interactPrompt?.SetActive(false);
            }
        }
    }
}
