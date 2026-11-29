using System;
using UnityEngine;

[RequireComponent (typeof(Rigidbody))]
public class PlayerDash : MonoBehaviour
{
    [SerializeField] private float dashDistance = 8f;

    // when calculate the dash speed, we need to devided by dashDuration. Min 0.01 prevent by deviding 0.
    [SerializeField, Min(0.01f)] private float dashDuration = 0.2f;
    [SerializeField] private float dashCooldown = 3f;

    private Rigidbody _rb;
    private Vector3 _dashDirection;
    private float _elapsedTime;
    private float _nextDashTime;
    private bool _originalUseGravity;

    public bool CanDash => Time.time >= _nextDashTime;
    public bool IsDashFinished => _elapsedTime >= dashDuration;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody>();
    }

    // call when entering dashState
    public void StartDash(Vector3 direction)
    {
        _dashDirection = direction.normalized;
        _elapsedTime = 0;
        _originalUseGravity = _rb.useGravity;
        _rb.useGravity = false;
        _rb.linearVelocity = Vector3.zero;
    }

    // call during FixedTick()
    public void UpdateDash()
    {
        //Debug.Log($"Dash Direction: {_dashDirection}, Elapsed: {_elapsedTime}, Velocity: {_rb.linearVelocity}");
        float speed = dashDistance / dashDuration;
        _rb.linearVelocity = _dashDirection * speed;
        _elapsedTime += Time.fixedDeltaTime;
    }

    // called when leaving dash state
    public void EndDash()
    {
        _rb.useGravity = _originalUseGravity;
        _rb.linearVelocity = new Vector3(0, 0, 0);
        _nextDashTime = Time.time + dashCooldown;
    }
}
