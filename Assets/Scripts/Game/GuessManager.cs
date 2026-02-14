using UnityEngine;
using Truth.Events;

namespace Truth.Game
{
    public struct GuessResult
    {
        public bool killerCorrect;
        public bool weaponCorrect;
        public bool roomCorrect;

        public bool IsFullyCorrect =>
            killerCorrect && weaponCorrect && roomCorrect;
    }

    public class GuessManager : MonoBehaviour
    {
        void OnEnable()
        {
            EventManager.Instance.gameEvents.OnGuessSubmitted += OnGuessSubmitted;
        }

        void OnDisable()
        {
            EventManager.Instance.gameEvents.OnGuessSubmitted -= OnGuessSubmitted;
        }

        private void OnGuessSubmitted(Guess guess)
        {
            Debug.Log("GUESS SUBMITTED:");
            Debug.Log("Killer: " + guess.suspectId);
            Debug.Log("Weapon: " + guess.weaponId);
            Debug.Log("Room: " + guess.roomId);

            // TEMP: validation comes next
            ValidateGuess(guess);
        }

        private void ValidateGuess(Guess guess)
        {

            var truth = GameManager.Instance.theTruth;

            GuessResult result = new GuessResult
            {
                killerCorrect = guess.suspectId == truth.killer.suspectName,
                weaponCorrect = guess.weaponId == truth.murderWeapon.name,
                roomCorrect   = guess.roomId   == truth.murderRoom.RoomId
            };
            Debug.Log("Correct Answer: " + truth.killer.suspectName + ", " + truth.murderWeapon.name + ", " + truth.murderRoom.RoomId);
            EventManager.Instance.gameEvents.GuessEvaluated(result);

        }

    }
}
