using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using Truth.Game;
using Truth.Saving;
using Truth.Inventory;
namespace Truth.UI
{
    public class VictoryUI : MonoBehaviour
    {
        [SerializeField] private GameObject panel;
        [SerializeField] private TextMeshProUGUI summaryText;

        void Awake()
        {
            panel.SetActive(false);
        }

        public void Show()
        {
            var truth = GameManager.Instance.theTruth;

            summaryText.text =
                $"Killer: {truth.killer.name}\n" +
                $"Weapon: {truth.murderWeapon.name}\n" +
                $"Room: {truth.murderRoom.RoomId}";

            panel.SetActive(true);
            Time.timeScale = 0f;
        }

        // 🔁 RESTART GAME
        public void RestartGame()
        {
            Time.timeScale = 1f;

            // Clear save if you use one
            SavingSystem.Instance.DeleteSave(SavingSystem.defaultSaveFile);

            ItemSpawner.Instance.ResetWorld();
            GameManager.Instance.GenerateNewTruth();
            SceneManager.LoadScene(0); // main/start scene build index
        }

        // ❌ QUIT GAME
        public void QuitGame()
        {
            Debug.Log("Quitting Game");

    #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
    #else
            Application.Quit();
    #endif
        }
    }
}
