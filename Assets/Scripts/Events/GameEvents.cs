using Truth.Game;
using System;

namespace Truth.Events
{
    public class GameEvents
    {
        public event Action OnShuffle;
        public event Action<Guess> OnGuessSubmitted;
        public Action<GuessResult> OnGuessEvaluated;

        public void Shuffle()
        {
            OnShuffle?.Invoke();
        }

        public void GuessSubmitted(Guess guess)
        {
            OnGuessSubmitted?.Invoke(guess);
        }

        public void GuessEvaluated(GuessResult result)
        {
            OnGuessEvaluated?.Invoke(result);
        }
    }
}