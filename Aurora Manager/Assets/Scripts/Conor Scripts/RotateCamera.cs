using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class RotateCamera : MonoBehaviour
{
    private PlayerInput playerInput;
    private InputAction lookAction;
    [SerializeField]
    private Transform pivot;
    [SerializeField]
    private float CamSpeed = 5f;
    private bool _buttonDown,_right;
    private void Start()
    {
        playerInput = GetComponent<PlayerInput>();
    }

    private void FixedUpdate()
    {
        if(_buttonDown)
        {
            pivot.Rotate(new Vector3(0, (_right ? 1 : -1) *Time.fixedDeltaTime* CamSpeed, 0));
        }
    }

    private void OnMouseDrag()
    {
        lookAction = playerInput.actions["Look"];
        Vector2 lookDelta = lookAction.ReadValue<Vector2>();
        pivot.Rotate(new Vector3(0, -lookDelta.x / 5f, 0));
    }

    public void StartRotate(bool _moveRight)
    {
        _right = _moveRight;
        _buttonDown = true;
    }

    public void EndRotate()
    {
        _buttonDown = false;
    }
}
