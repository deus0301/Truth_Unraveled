using UnityEngine;
using TMPro;
using Truth.Events;
using Truth.Game;

namespace Truth.UI
{
    public class FeedbackUI : MonoBehaviour
    {
        [SerializeField] GameObject panel;
        [SerializeField] TextMeshProUGUI killerText;
        [SerializeField] TextMeshProUGUI weaponText;
        [SerializeField] TextMeshProUGUI roomText;

        void Awake()
        {
            Debug.Log("FeedbackUI Awake");

            panel.SetActive(false);

            EventManager.Instance.gameEvents.OnGuessEvaluated += Show;        
        }

        void OnDestroy()
        {
            EventManager.Instance.gameEvents.OnGuessEvaluated -= Show;
        }

        void Show(GuessResult result)
        {
            CancelInvoke(nameof(Close));

            Debug.Log("FeedbackUI Show CALLED");
            panel.SetActive(true);

            Set(killerText, result.killerCorrect, "Killer");
            Set(weaponText, result.weaponCorrect, "Weapon");
            Set(roomText, result.roomCorrect, "Room");

            FindFirstObjectByType<GuessUI>()?.Close();


            if (!result.IsFullyCorrect)
                Invoke(nameof(Close), 3f);
        }

        void Set(TextMeshProUGUI t, bool correct, string label)
        {
            t.text = $"{label}: {(correct ? "Correct" : "Wrong")}";
            t.color = correct ? Color.green : Color.red;
        }

        public void Close()
        {
            panel.SetActive(false);
        }
    }
}