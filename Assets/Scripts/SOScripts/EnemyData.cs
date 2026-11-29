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

    [SerializeField] private EnemyType enemyType = EnemyType.BasicEnemy;
    [SerializeField, Min(1f)] private float maxHealth = 100f;
    [SerializeField, Min(0f)] private float moveSpeed = 3f;
    [SerializeField, Min(0f)] private float attackDamage = 10f;
    [SerializeField, Min(0f)] private float attackRange = 1.5f;
    [SerializeField, Min(0.1f)] private float attackCooldown = 2f;
    [SerializeField, Min(0f)] private float detectionRange = 15f;
    [SerializeField] private GameObject enemyPrefab;

    public EnemyType EnemyName => enemyType;
    public float MaxHealth => maxHealth;
    public float MoveSpeed => moveSpeed;
    public float AttackDamage => attackDamage;
    public float AttackRange => attackRange;
    public float AttackCooldown => attackCooldown;
    public float DetectionRange => detectionRange;
    public GameObject EnemyPrefab => enemyPrefab;
}
