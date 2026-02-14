using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;
using Truth.Events;
using Truth.Game;
using Truth.Murder;

namespace Truth.Inventory
{
    public class ItemSpawner : MonoBehaviour
    {
        public static ItemSpawner Instance;

        [SerializeField] private float spawnInterval = 5f;

        private List<GameObject> activeTextClues = new();
        private List<GameObject> activeIdentifiers = new();
        private List<GameObject> activeWeapons = new();

        private bool worldInitialized = false;
        private Coroutine shuffleRoutine;


        void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
                return;
            }
        }

        void OnEnable()
        {
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        void OnDisable()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            if (shuffleRoutine != null)
                StopCoroutine(shuffleRoutine);

            StartCoroutine(DeferredSpawn());
        }

        private IEnumerator DeferredSpawn()
        {
            Debug.Log("[ItemSpawner] DeferredSpawn START");
            yield return null; // wait ONE frame
            Debug.Log($"[ItemSpawner] worldInitialized = {worldInitialized}");


            if(!worldInitialized || SceneManager.GetActiveScene().name.Equals("MainLevel"))
            {
                SpawnInitialItems();
                worldInitialized = true;
            }

            if(shuffleRoutine == null)
                shuffleRoutine = StartCoroutine(SpawnItemsRoutine());
        }

        private IEnumerator SpawnItemsRoutine()
        {
            while (true)
            {
                yield return new WaitForSeconds(spawnInterval);
                ShuffleItems();
            }
        }

        private void ShuffleItems()
        {
            if(GameManager.Instance == null)
                return;
            foreach (GameObject obj in activeTextClues.Concat(activeWeapons))
            {
                if (obj != null)
                    obj.transform.position = GetRandomSpawnPoint();
            }

            EventManager.Instance.gameEvents.Shuffle();
        }

        public void SpawnInitialItems()
        {
            Debug.Log("[ItemSpawner] SpawnInitialItems CALLED");

            Room murderRoom = GameManager.Instance.GetMurderRoom();
            Debug.Log($"[ItemSpawner] MurderRoom = {(murderRoom == null ? "NULL" : murderRoom.name)}");
            Debug.Log($"[ItemSpawner] Rooms count = {GameManager.Instance.GetAllRooms().Count}");
            if (murderRoom == null)
            {
                Debug.LogError("ItemSpawner: Murder room unresolved!");
                return;
            }

            SuspectInfo killer = GameManager.Instance.theTruth.killer;

            // Identifier
            GameObject identifier = Instantiate(
                killer.identifierPrefab,
                murderRoom.GetRandomSpawnPoint(),
                Quaternion.identity
            );
            activeIdentifiers.Add(identifier);

            // Text Clue A
            SpawnTextClue(killer.textClueA, murderRoom);

            // Text Clue B
            SpawnTextClue(killer.textClueB, murderRoom);

            SpawnAllWeapons();
        }

        private void SpawnTextClue(ItemInfo clue, Room murderRoom)
        {
            var inventory = FindFirstObjectByType<PlayerInventory>();
            
            if (clue == null || clue.prefab == null) return;
            if (inventory != null && inventory.HasCollectedTextClue(clue.itemId)) return;

            Vector3 pos = GetRandomSpawnPointExcept(murderRoom);
            GameObject obj = Instantiate(clue.prefab, pos, Quaternion.identity);
            activeTextClues.Add(obj);
        }

        private void SpawnAllWeapons()
        {
            ItemInfo murderWeapon = GameManager.Instance.theTruth.murderWeapon;
            ItemInfo[] allWeapons = Resources.LoadAll<ItemInfo>("Items/Weapons");

            var inventory = FindFirstObjectByType<PlayerInventory>();

            foreach (ItemInfo weapon in allWeapons)
            {
                if (weapon == murderWeapon) continue;
                if (inventory != null && inventory.HasCollected(weapon.itemId)) continue;

                Vector3 pos = GetRandomSpawnPoint();
                GameObject obj = Instantiate(weapon.prefab, pos, Quaternion.identity);
                activeWeapons.Add(obj);
            }
        }


        private void ClearAllItems()
        {
            foreach (GameObject obj in activeIdentifiers
                     .Concat(activeTextClues)
                     .Concat(activeWeapons))
            {
                if (obj != null) Destroy(obj);
            }

            activeIdentifiers.Clear();
            activeTextClues.Clear();
            activeWeapons.Clear();
        }

        private Vector3 GetRandomSpawnPoint()
        {
            List<Room> rooms = GameManager.Instance.GetAllRooms();
            Room room = rooms[Random.Range(0, rooms.Count)];
            return room.GetRandomSpawnPoint();
        }

        private Vector3 GetRandomSpawnPointExcept(Room exclude)
        {
            List<Room> rooms = GameManager.Instance.GetRoomsExcept(exclude);
            Room room = rooms[Random.Range(0, rooms.Count)];
            return room.GetRandomSpawnPoint();
        }

        public void ResetWorld()
        {
            ClearAllItems();
            worldInitialized = false;
        }


        public void RespawnCluesForNewKiller()
        {
            ClearTextClues();
            ClearIdentifiers();

            var gm = GameManager.Instance;
            if (gm == null)
            {
                Debug.LogError("ItemSpawner: GameManager is null");
                return;
            }

            var truth = gm.theTruth;
            if (truth.killer == null)
            {
                Debug.LogError("ItemSpawner: Killer is null");
                return;
            }

            Room murderRoom = gm.GetMurderRoom();
            if (murderRoom == null)
            {
                Debug.LogError("ItemSpawner: Murder room is null");
                return;
            }

            SuspectInfo killer = truth.killer;

            if (killer.identifierPrefab == null)
            {
                Debug.LogError($"ItemSpawner: Identifier prefab missing for {killer.name}");
                return;
            }

            // Spawn identifier
            GameObject identifier = Instantiate(
                killer.identifierPrefab,
                murderRoom.GetRandomSpawnPoint(),
                Quaternion.identity
            );
            activeIdentifiers.Add(identifier);

            // Spawn clues safely
            SpawnTextClueSafe(killer.textClueA, murderRoom);
            SpawnTextClueSafe(killer.textClueB, murderRoom);
        }

        private void SpawnTextClueSafe(ItemInfo clue, Room murderRoom)
        {
            if (clue == null)
            {
                Debug.LogError("ItemSpawner: Text clue is null");
                return;
            }

            if (clue.prefab == null)
            {
                Debug.LogError($"ItemSpawner: Prefab missing for clue {clue.itemName}");
                return;
            }

            Vector3 pos = GetRandomSpawnPointExcept(murderRoom);
            GameObject obj = Instantiate(clue.prefab, pos, Quaternion.identity);
            activeTextClues.Add(obj);
        }


        private void ClearTextClues()
        {
            foreach (var obj in activeTextClues)
                if (obj != null) Destroy(obj);
            activeTextClues.Clear();
        }

        private void ClearIdentifiers()
        {
            foreach (var obj in activeIdentifiers)
                if (obj != null) Destroy(obj);
            activeIdentifiers.Clear();
        }
        
        public void RespawnWeapons()
        {

            ClearWeapons();
            SpawnAllWeapons();
        }

        private void ClearWeapons()
        {
            foreach (var obj in activeWeapons)
                if (obj != null) Destroy(obj);
            activeWeapons.Clear();
        }

        public void MoveIdentifierToMurderRoom()
        {
            Room murderRoom = GameManager.Instance.GetMurderRoom();
            if (murderRoom == null) return;

            SpawnIdentifier(murderRoom);
        }

        private void SpawnIdentifier(Room murderRoom)
        {
            foreach (GameObject obj in activeIdentifiers)
            {
                if (obj != null)
                    obj.transform.position = murderRoom.GetRandomSpawnPoint();
            }
        }
    }
}
