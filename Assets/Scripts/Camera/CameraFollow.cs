using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;

    [Header("Limites do cenario")]
    public float minX = -20f;
    public float maxX = 20f;

    private void LateUpdate()
    {
        if (target == null) return;

        Vector3 position = transform.position;
        // Copia a posicao do personagem, sem passar dos limites do cenario
        position.x = Mathf.Clamp(target.position.x, minX, maxX);
        transform.position = position;
    }
}
