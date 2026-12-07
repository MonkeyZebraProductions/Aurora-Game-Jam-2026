using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private float offsetX = 15.5f;

    private void LateUpdate()
    {
        if (target == null)
            return;

        Vector3 position = transform.position;

        position.x = target.position.x + offsetX;

        transform.position = position;
    }
}