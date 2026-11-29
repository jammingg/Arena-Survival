using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private EnemySpawnerData _data;
    [SerializeField] private Transform _target;
    [SerializeField] private GameManager _gameManager;
    private float _offsetX;
    private float _offsetZ;

    private void Start()
    {
        _offsetX = Random.Range(0f, 1000f);
        _offsetZ = Random.Range(0f, 1000f);

        GenerateEnemies();
    }

    private void GenerateEnemies()
    {
        int randomEnemyCount = Random.Range(_data.MinEnemyCount, _data.MaxEnemyCount + 1);
        int radius = Mathf.FloorToInt(_data.SpawnRadius);
        List<Vector3> candidates = new List<Vector3>();

        // find valid positions in the map, using Perlin Noise
        for (int x = -radius; x <= radius; x++)
        {
            for (int z = -radius; z < radius; z++)
            {
                // out of circular arena boundary
                if (x * x + z * z > radius * radius) continue;

                // Perlin Noise, use to filter
                float noise = CalculateNoise(x, z);
                if (noise < _data.NoiseThreshold) continue;

                // mark the valid posistion
                Vector3 candidate = transform.position + new Vector3(x, 0, z);
                if (!TryGetSpawnPosition(candidate, out Vector3 position)) continue;
                candidates.Add(position);
            }
        }

        // randomly select position from the valid position and spawn a enemy
        for (int i =0; i< randomEnemyCount; i++)
        {
            if( candidates.Count == 0)
            {
                Debug.LogWarning("Not enough valid spawn positions.");
                break;
            }

            int index = Random.Range(0, candidates.Count);
            Vector3 position = candidates[index];

            EnemyData enemyType = _data.EnemyTypes[Random.Range(0, _data.EnemyTypes.Length)];
            SpawnEnemy(enemyType, position);

            // remove the index to avoid more than one enemy spawn at the same spot
            candidates.RemoveAt(index);
        }

        _gameManager.OnGenerationCompleted();
    }

    private void SpawnEnemy(EnemyData enemyType, Vector3 position)
    {
        GameObject enemy = Instantiate(enemyType.EnemyPrefab, position, Quaternion.identity);

        EnemyController controller = enemy.GetComponent<EnemyController>();

        controller.Initialize(enemyType, _target);
        _gameManager.RegisterEnemy(controller);
    }

    private float CalculateNoise(int x, int z)
    {
        float sampleX = (x + _offsetX) * _data.NoiseScale;
        float sampleZ = (z + _offsetZ) * _data.NoiseScale;

        float noise = Mathf.PerlinNoise(sampleX, sampleZ);


        return noise;
    }

    private bool TryGetSpawnPosition(Vector3 candidate, out Vector3 position)
    {
        position = Vector3.zero;

        if (!NavMesh.SamplePosition(candidate, out NavMeshHit hit, 0.5f, NavMesh.AllAreas))
        {
            return false;
        }

        if (Vector3.Distance(hit.position, _target.position) < _data.MinDistanceFromPlayer)
        {
            return false;
        }

        position = hit.position;
        return true;
    }
}
