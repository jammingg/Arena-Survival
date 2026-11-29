using UnityEngine;

public class EnemyCombat : MonoBehaviour
{
    private float _attackDamage;
    private float _attackCooldown;
    private float _nextAttackTime;

    public bool CanAttack => Time.time >= _nextAttackTime;

    public void Initialize(EnemyData data)
    {
        _attackCooldown = data.AttackCooldown;
        _attackDamage = data.AttackDamage;
        _nextAttackTime = Time.time;

    }

    public void Attack(IDamageable target)
    {
        if (target == null || !CanAttack) return;

        _nextAttackTime = Time.time + _attackCooldown;
        target.TakeDamage(_attackDamage); 
    }
}
