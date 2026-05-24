using System.Collections.Generic;
using UnityEngine;

namespace ShadowRemnants.World
{
    /// <summary>
    /// Grid-based procedural level generator linking room templates.
    /// </summary>
    public class ProceduralLevelGenerator : MonoBehaviour
    {
        [Header("Room Templates")]
        [SerializeField] private GameObject startRoomPrefab;
        [SerializeField] private GameObject endRoomPrefab;
        [SerializeField] private GameObject[] roomPrefabs;

        [Header("Generation Settings")]
        [SerializeField] private int minRooms = 5;
        [SerializeField] private int maxRooms = 12;
        [SerializeField] private float roomSpacing = 30f;

        private List<GameObject> _spawnedRooms = new List<GameObject>();

        private void Start()
        {
            GenerateLevel();
        }

        private void GenerateLevel()
        {
            // Simple linear procedural generation for demonstration
            int roomCount = Random.Range(minRooms, maxRooms);
            Vector3 currentPos = Vector3.zero;

            // Spawn Start
            _spawnedRooms.Add(Instantiate(startRoomPrefab, currentPos, Quaternion.identity, transform));

            // Spawn Middle Rooms
            for (int i = 0; i < roomCount; i++)
            {
                currentPos += Vector3.forward * roomSpacing;
                GameObject prefab = roomPrefabs[Random.Range(0, roomPrefabs.Length)];
                _spawnedRooms.Add(Instantiate(prefab, currentPos, Quaternion.identity, transform));
            }

            // Spawn End
            currentPos += Vector3.forward * roomSpacing;
            _spawnedRooms.Add(Instantiate(endRoomPrefab, currentPos, Quaternion.identity, transform));

            Debug.Log($"Generated {roomCount + 2} rooms.");
        }
    }
}
