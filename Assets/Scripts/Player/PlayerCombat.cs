using UnityEngine;

public class PlayerCombat : MonoBehaviour
{
    [SerializeField] private Transform _attackOrigin;
    [SerializeField] private float _attackDamage = 100f;
    [SerializeField] private float _attackRange = 50f;
    [SerializeField] private float _attackCooldown = 1f;
    [SerializeField] private LayerMask _hitLayer;
    private float _nextAttackTime;

    // properties
    public bool CanAttack => Time.time >= _nextAttackTime;

    public void Attack()
    {
        //Debug.Log("Attack called");
        if (!CanAttack) return;

        _nextAttackTime = Time.time + _attackCooldown;

        Ray ray = new Ray(_attackOrigin.position, _attackOrigin.forward);
        Debug.DrawRay(ray.origin, ray.direction  * _attackRange, Color.red, 2f);

        if (Physics.Raycast(ray, out RaycastHit hitInfo, _attackRange, _hitLayer, QueryTriggerInteraction.Ignore))
        {
            Debug.Log("Hit: " + hitInfo.collider.name);
            if (hitInfo.collider.TryGetComponent<IDamageable>(out var damageable))
            {
                damageable.TakeDamage(_attackDamage);
            }
        }
        else
        {
            Debug.Log("Raycast missed");
        }
    }

}
