
using UnityEngine;


public class RotateCamera : MonoBehaviour
{
    [SerializeField]
    private Transform pivot;
    [SerializeField]
    private float CamSpeed = 5f;
    private bool _buttonDown,_right;
    private void Start()
    {
        
    }

    private void FixedUpdate()
    {
        if(_buttonDown)
        {
            pivot.Rotate(new Vector3((_right ? 1 : -1) * Time.fixedDeltaTime * CamSpeed, 0, 0));
        }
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
