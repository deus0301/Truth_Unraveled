using UnityEngine;
using System.Collections;
using Truth.Saving;
using Truth.Control;
using UnityEngine.SceneManagement;
using Truth.Events;

namespace Truth.SceneManagement
{    
    public class Portal : MonoBehaviour
    {
        enum DestinationIdentifier
        {
            A, B, C, D, E
        }

        [SerializeField] int loadIndex = -1;
        [SerializeField] Transform spawnPoint;
        [SerializeField] DestinationIdentifier destination;

        [SerializeField] private float loadTime = 3f;

        private void OnTriggerEnter2D(Collider2D other) 
        {
            if (other.CompareTag("Player") && EventManager.Instance != null)
            {
                if(loadIndex == 0) EventManager.Instance.sceneEvents.GoneDown();
                else EventManager.Instance.sceneEvents.GoneUp();

                StartCoroutine(Transition());
            }
        }

        private IEnumerator Transition()
        {
            DontDestroyOnLoad(gameObject);

            yield return StartCoroutine(Fader.Instance.FadeOut(loadTime/2));

            SavingSystem.Instance.Save(SavingSystem.defaultSaveFile);

            yield return SceneManager.LoadSceneAsync(loadIndex);

            SavingSystem.Instance.Load(SavingSystem.defaultSaveFile);
            
            Portal otherDoor = GetOther();
            UpdatePlayer(otherDoor);

            SavingSystem.Instance.Save(SavingSystem.defaultSaveFile);

            yield return StartCoroutine(Fader.Instance.FadeIn(loadTime/2));
            
            Destroy(gameObject);

        }
        
        Portal GetOther()
        {
            Portal[] doors = FindObjectsByType<Portal>(FindObjectsSortMode.None);
            foreach(Portal door in doors)
            {
                if(door.gameObject == gameObject || door.destination != destination) continue;

                return door;
            }
            return null;
        }

        void UpdatePlayer(Portal door)
        {
            GameObject player = GameObject.FindWithTag("Player");
            
            var controller = player.GetComponent<CharacterController>();
            var playerController = player.GetComponent<PlayerController>();
            
            if (controller != null)
                controller.enabled = false;
            
            if (playerController != null)
                playerController.enabled = false;

            player.transform.position = door.spawnPoint.position;
            player.transform.rotation = door.spawnPoint.rotation;

            if (controller != null)
                controller.enabled = true;
            
            if (playerController != null)
                playerController.enabled = true;
        }
    }
}
