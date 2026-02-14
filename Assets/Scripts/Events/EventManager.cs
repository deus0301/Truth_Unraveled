using UnityEngine;

namespace Truth.Events
{
    public class EventManager : MonoBehaviour
    {
        public static EventManager Instance {get; private set;}

        public SceneEvents sceneEvents;
        public InventoryEvents inventoryEvents;
        public GameEvents gameEvents;

        void Awake()
        {
            Debug.Log("EventManager Awake " + gameObject.GetInstanceID());

            if(Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }

            sceneEvents ??= new SceneEvents();
            inventoryEvents ??= new InventoryEvents();
            gameEvents ??= new GameEvents();
        }
    }
}
