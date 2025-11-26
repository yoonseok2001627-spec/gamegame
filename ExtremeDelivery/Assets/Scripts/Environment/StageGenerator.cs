using UnityEngine;
using System.Collections.Generic;

namespace Antigravity.Environment
{
    public class StageGenerator : MonoBehaviour
    {
        [Header("Generation Settings")]
        public int chunkSize = 20;
        public int initialChunks = 3;
        
        [Header("Prefabs")]
        public GameObject groundPrefab; // A simple box sprite
        public GameObject[] obstaclePrefabs; // Bumps, Potholes
        
        private Transform player;
        private float spawnX = 0f;
        private float groundY = -4f;

        void Start()
        {
            player = GameObject.FindGameObjectWithTag("Player").transform;
            
            // Spawn initial ground
            for (int i = 0; i < initialChunks; i++)
            {
                SpawnChunk();
            }
        }

        void Update()
        {
            if (player.position.x > spawnX - (chunkSize * 2))
            {
                SpawnChunk();
            }
        }

        void SpawnChunk()
        {
            // Spawn Ground
            GameObject ground = Instantiate(groundPrefab, new Vector3(spawnX + chunkSize/2f, groundY, 0), Quaternion.identity);
            ground.transform.localScale = new Vector3(chunkSize, 1, 1);
            ground.transform.parent = transform;

            // Spawn Obstacles
            if (Random.value > 0.3f && obstaclePrefabs.Length > 0) // 70% chance of obstacle
            {
                GameObject obs = obstaclePrefabs[Random.Range(0, obstaclePrefabs.Length)];
                float obsX = spawnX + Random.Range(2f, chunkSize - 2f);
                Instantiate(obs, new Vector3(obsX, groundY + 0.5f, 0), Quaternion.identity, transform);
            }

            spawnX += chunkSize;
        }
    }
}
