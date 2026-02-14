using UnityEngine;
using TMPro;
using UnityEngine.UI;

namespace Truth.UI
{
    public class IntroUI : MonoBehaviour
    {
        [SerializeField] private GameObject panel;
        [SerializeField] private TextMeshProUGUI bodyText;
        [SerializeField] private Button continueButton;

        private int index = 0;
        public static bool HasSeenIntro = false;


        private readonly string[] pages =
        {
            "A murder has occurred inside a shifting mansion.\nNothing stays where it should.",
            "Someone here is the killer.\nOne weapon was used.\nOne room holds the truth.",
            "Evidence moves.\nRooms lie.\nOnly deduction survives.",
            "Observe carefully.\nCross-reference clues.\nMake your guess."
        };

        void Awake()
        {
            if(HasSeenIntro)
            {
                panel.SetActive(false);
                return;
            }

            panel.SetActive(true);
            bodyText.text = pages[0];
            continueButton.onClick.AddListener(Next);
            LockPlayer();
            HasSeenIntro = true;
        }

        void Next()
        {
            index++;

            if (index >= pages.Length)
            {
                Close();
                return;
            }

            bodyText.text = pages[index];
        }

        void Close()
        {
            panel.SetActive(false);
            UnlockPlayer();
        }

        void LockPlayer()
        {
            FindFirstObjectByType<Control.PlayerController>()?.LockControl();
        }

        void UnlockPlayer()
        {
            FindFirstObjectByType<Control.PlayerController>()?.UnlockControl();
        }
    }
}
