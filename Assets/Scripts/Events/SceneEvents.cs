using UnityEngine;
using System;

namespace Truth.Events
{
    public class SceneEvents
    {
        public event Action OnStairsDown;
        public event Action OnStairsUp;

        public void GoneDown()
        {
            OnStairsDown?.Invoke();
        }

        public void GoneUp()
        {
            OnStairsUp?.Invoke();
        }

        public event Action OnSave;
        public event Action OnLoad;

        public void Save()
        {
            OnSave?.Invoke();
        }

        public void Load()
        {
            OnLoad?.Invoke();
        }
    }
}