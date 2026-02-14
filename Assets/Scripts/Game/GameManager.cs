using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;
using Truth.Inventory;
using Truth.Murder;

namespace Truth.Game
{
    public struct Truth
    {
        public SuspectInfo killer;
        public ItemInfo murderWeapon;
        public Room murderRoom;
        // public int murderRoomIndex; // index into sceneRooms
    }

    public struct Guess
    {
        public string suspectId;
        public string weaponId;
        public string roomId;

        public Guess(string suspect, string weapon, string room)
        {
            suspectId = suspect;
            weaponId = weapon;
            roomId = room;
        }
    }

    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance;

        public Truth theTruth;

        [SerializeField] private List<ItemInfo> weapons;
        [SerializeField] private List<SuspectInfo> suspects;
        [SerializeField] private List<Room> rooms;
        private List<Room> sceneRooms = new();

        private bool truthInitialized = false;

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
            sceneRooms = FindObjectsByType<Room>(FindObjectsSortMode.None).ToList();

            if (sceneRooms.Count == 0)
            {
                Debug.LogError("GameManager: No rooms found in scene!");
                return;
            }

            InitializeTruthIfNeeded();
        }

        public void InitializeTruthIfNeeded()
        {
            if (truthInitialized) return;

            if (rooms == null || rooms.Count == 0)
            {
                Debug.LogError("GameManager: Inspector rooms list is empty!");
                return;
            }

            theTruth.murderWeapon = weapons[Random.Range(0, weapons.Count)];
            theTruth.killer = suspects[Random.Range(0, suspects.Count)];
            theTruth.murderRoom = rooms[Random.Range(0, rooms.Count)];

            truthInitialized = true;
        }

        public void GenerateNewTruth()
        {
            if (suspects == null || suspects.Count == 0)
            {
                Debug.LogError("GameManager: No suspects available");
                return;
            }

            if (weapons == null || weapons.Count == 0)
            {
                Debug.LogError("GameManager: No weapons available");
                return;
            }

            if (rooms == null || rooms.Count == 0)
            {
                Debug.LogError("GameManager: No rooms available");
                return;
            }

            theTruth = new Truth
            {
                killer = suspects[Random.Range(0, suspects.Count)],
                murderWeapon = weapons[Random.Range(0, weapons.Count)],
                murderRoom = rooms[Random.Range(0, rooms.Count)]
            };

            Debug.Log(
                $"NEW TRUTH → Killer: {theTruth.killer.name}, " +
                $"Weapon: {theTruth.murderWeapon.name}, " +
                $"Room: {theTruth.murderRoom.RoomId}"
            );
        }


        public Room GetMurderRoom()
        {
            if (sceneRooms == null || sceneRooms.Count == 0)
                return null;

            if(theTruth.murderRoom == null) 
                return null;

            return theTruth.murderRoom;
        }

        public List<Room> GetAllRooms()
        {
            return sceneRooms;
        }

        public List<Room> GetRoomsExcept(Room excludeRoom)
        {
            return sceneRooms.Where(r => r != excludeRoom).ToList();
        }

        public string[] GetAllSuspectNames()
        {
            return suspects.Select(s => s.suspectName).ToArray();
        }

        public string[] GetAllWeaponNames()
        {
            return weapons.Select(w => w.itemName).ToArray();
        }

        public string[] GetAllRoomNames()
        {
            return rooms.Select(r => r.RoomId).ToArray();
        }

        public void RegenerateKiller()
        {
            SuspectInfo newKiller;

            do
            {
                newKiller = suspects[Random.Range(0, suspects.Count)];
            }
            while (
                newKiller == theTruth.killer ||
                newKiller.textClueA == null ||
                newKiller.textClueB == null ||
                newKiller.identifierPrefab == null
            );

            theTruth.killer = newKiller;
        }
    }
}
