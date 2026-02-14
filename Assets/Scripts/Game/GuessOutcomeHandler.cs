using UnityEngine;
using Truth.Events;
using Truth.Inventory;
using Truth.UI;

namespace Truth.Game
{
    public class GuessOutcomeHandler : MonoBehaviour
    {
        [SerializeField] private VictoryUI victoryUI;
        void Awake()
        {
            EventManager.Instance.gameEvents.OnGuessEvaluated += HandleGuessResult;
        }

        void OnDestroy()
        {
            if (EventManager.Instance != null)
                EventManager.Instance.gameEvents.OnGuessEvaluated -= HandleGuessResult;
        }

        void HandleGuessResult(GuessResult result)
        {
            if (result.IsFullyCorrect)
            {
                HandleWin();
                return;
            }

            HandlePartialReset(result);
        }

        void HandleWin()
        {
            Debug.Log("PLAYER WON");

            // Freeze gameplay
            Time.timeScale = 0f;

            // Show victory UI (next step)
            victoryUI.Show();
        }

        void HandlePartialReset(GuessResult result)
        {
            var inventory = FindFirstObjectByType<PlayerInventory>();
            var spawner = FindFirstObjectByType<ItemSpawner>();

            if (!result.killerCorrect)
            {
                GameManager.Instance.RegenerateKiller();

                inventory.RemoveAllIdentifiers();
                inventory.ClearDiscoveredTextClues();

                spawner.ResetWorld();
            }

            if (!result.weaponCorrect)
            {
                inventory.RemoveMostWeapons();
                spawner.RespawnWeapons();
            }

            Debug.Log("PARTIAL RESET COMPLETE");
        }
    }
}
