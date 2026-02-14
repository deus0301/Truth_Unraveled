using UnityEngine;
using TMPro;
using UnityEngine.UI;
using Truth.Events;
using Truth.Game;
using System.Linq;

namespace Truth.UI
{
    public class GuessUI : MonoBehaviour
    {
        [SerializeField] private GameObject panel;

        [SerializeField] private TMP_Dropdown killerDropdown;
        [SerializeField] private TMP_Dropdown weaponDropdown;
        [SerializeField] private TMP_Dropdown locationDropdown;

        [SerializeField] private Button submitButton;
        [SerializeField] private Button closeButton;

        public bool IsOpen { get; private set; }

        void Awake()
        {
            panel.SetActive(false);
            IsOpen = false;

            submitButton.onClick.RemoveAllListeners();
            submitButton.onClick.AddListener(SubmitGuess);

            closeButton.onClick.RemoveAllListeners();
            closeButton.onClick.AddListener(Close);
        }

        public void Open(string[] suspects, string[] weapons, string[] locations)
        {
            if (IsOpen) return;

            panel.SetActive(true);
            IsOpen = true;

            Populate(killerDropdown, suspects);
            Populate(weaponDropdown, weapons);
            Populate(locationDropdown, locations);

            FindFirstObjectByType<Control.PlayerController>()?.LockControl();
        }

        public void Close()
        {
            Debug.Log("GuessUI CLOSE");

            panel.SetActive(false);
            IsOpen = false;

            FindFirstObjectByType<Control.PlayerController>()?.UnlockControl();
        }



        public void SubmitGuess()
        {
            Debug.Log($"GuessUI SUBMIT on instance {GetInstanceID()}");

            Guess guess = new Guess(
                killerDropdown.options[killerDropdown.value].text,
                weaponDropdown.options[weaponDropdown.value].text,
                locationDropdown.options[locationDropdown.value].text
            );

            EventManager.Instance.gameEvents.GuessSubmitted(guess);
        }

        private void Populate(TMP_Dropdown dropdown, string[] values)
        {
            dropdown.ClearOptions();
            dropdown.AddOptions(values.ToList());
        }
    }
}
