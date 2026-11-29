using UnityEngine;

public class EnemyTester : MonoBehaviour
{
    [SerializeField] private EnemyController _enemy;
    [SerializeField] private EnemyData _data;
    [SerializeField] private Transform _target;

    private void Start()
    {
        _enemy.Initialize(_data, _target);

    }
}
