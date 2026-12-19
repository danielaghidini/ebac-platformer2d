using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public float smoothTime = 0.2f;

    [Header("Limites do cenario")]
    public float minX = -20f;
    public float maxX = 20f;

    private float _velocity;

    private void LateUpdate()
    {
        if (target == null) return;

        Vector3 position = transform.position;
        float targetX = Mathf.Clamp(target.position.x, minX, maxX);
        position.x = Mathf.SmoothDamp(position.x, targetX, ref _velocity, smoothTime);
        transform.position = position;
    }
}
