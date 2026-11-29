using UnityEngine;


// camera control
// require to have rigidbody
[RequireComponent(typeof(Rigidbody))]
public class PlayerCamera : MonoBehaviour
{
    [SerializeField] private float mouseSensitivity = 0.1f;
    [SerializeField] private float maxLookAngle = 80f;
    [SerializeField] private Transform cameraPivot;
    private float _verticalRotation = 0f;
    private float _horizontalRotation = 0f;
    private Rigidbody _rb;

    public Vector3 Forward => cameraPivot.forward;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody>();
        _horizontalRotation = _rb.rotation.eulerAngles.y;
    }

    public void Look(Vector2 input)
    {
        input = input * mouseSensitivity;

        _horizontalRotation += input.x;
        _verticalRotation -= input.y;

        _verticalRotation = Mathf.Clamp(_verticalRotation, -maxLookAngle, maxLookAngle);
        cameraPivot.localRotation = Quaternion.Euler(_verticalRotation, 0, 0);
    }

    public void ApplyRotation()
    {
        
        _rb.MoveRotation(Quaternion.Euler(0, _horizontalRotation, 0));
    }

    public void LockCursor()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void UnlockCursor()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

}
