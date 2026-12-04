using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class RotateCamera : MonoBehaviour
{
    private PlayerInput playerInput;
    private InputAction lookAction;
    [SerializeField]
    private Transform pivot;
    private void Start()
    {
        playerInput = GetComponent<PlayerInput>();
    }

    private void FixedUpdate()
    {
        
    }

    private void OnMouseDrag()
    {
        lookAction = playerInput.actions["Look"];
        Vector2 lookDelta = lookAction.ReadValue<Vector2>();
        Debug.Log(lookDelta);
        pivot.Rotate(new Vector3(lookDelta.y, lookDelta.x, 0));
    }
}
