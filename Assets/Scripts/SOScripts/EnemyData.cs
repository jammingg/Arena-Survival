using UnityEngine;


[CreateAssetMenu(fileName = "NewEnemyData", menuName = "Arena Survival/Enemy Data")]
public class EnemyData : ScriptableObject
{
    public enum EnemyType
    {
        BasicEnemy,
        FastEnemy,
        TankEnemy,
        RangeEnemy
    }

    [SerializeField] private Material _enemyMaterial;
    [SerializeField] private EnemyType _enemyType = EnemyType.BasicEnemy;
    [SerializeField, Min(1f)] private float _maxHealth = 100f;
    [SerializeField, Min(0f)] private float _moveSpeed = 3f;
    [SerializeField, Min(0f)] private float _attackDamage = 10f;
    [SerializeField, Min(0f)] private float _attackRange = 1.5f;
    [SerializeField, Min(0.1f)] private float _attackCooldown = 2f;
    [SerializeField, Min(0f)] private float _detectionRange = 15f;
    [SerializeField] private GameObject _enemyPrefab;

    public EnemyType EnemyName => _enemyType;
    public float MaxHealth => _maxHealth;
    public float MoveSpeed => _moveSpeed;
    public float AttackDamage => _attackDamage;
    public float AttackRange => _attackRange;
    public float AttackCooldown => _attackCooldown;
    public float DetectionRange => _detectionRange;
    public GameObject EnemyPrefab => _enemyPrefab;
    public Material EnemyMaterial => _enemyMaterial;
}
