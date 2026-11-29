using UnityEngine;

[CreateAssetMenu(fileName = "NewEnemySpawnerData", menuName = "Arena Survival/Enemy Spawner Data")]
public class EnemySpawnerData : ScriptableObject
{
    [SerializeField] private EnemyData[] _enemyTypes;
    [SerializeField, Min(1)] private int _minEnemyCount = 10;
    [SerializeField, Min(1)] private int _maxEnemyCount = 15;
    [SerializeField, Min(0f)] private float _spawnRadius = 30f;
    [SerializeField, Min(0f)] private float _minDistanceFromPlayer = 5f;
    [SerializeField, Min(0.001f)] private float _noiseScale = 0.1f;
    [SerializeField, Range(0f, 1f)] private float _noiseThreshold = 0.6f;

    public EnemyData[] EnemyTypes => _enemyTypes;
    public int MinEnemyCount => _minEnemyCount;
    public int MaxEnemyCount => _maxEnemyCount;
    public float SpawnRadius => _spawnRadius;
    public float MinDistanceFromPlayer => _minDistanceFromPlayer;
    public float NoiseScale => _noiseScale;
    public float NoiseThreshold => _noiseThreshold;
}
