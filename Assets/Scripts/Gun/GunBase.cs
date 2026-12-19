using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

// A arma: enquanto a tecla S estiver apertada, cria tiros
public class GunBase : MonoBehaviour
{
    public ProjectileBase prefabProjectile;
    public Transform positionToShoot;
    public Transform playerSideReference;
    public float timeBetweenShoot = 0.2f;

    private Coroutine _currentCoroutine;

    private void Update()
    {
        if (Keyboard.current == null) return;

        if (Keyboard.current.sKey.wasPressedThisFrame)
        {
            _currentCoroutine = StartCoroutine(StartShoot());
        }
        else if (Keyboard.current.sKey.wasReleasedThisFrame)
        {
            if (_currentCoroutine != null)
                StopCoroutine(_currentCoroutine);
        }
    }

    private IEnumerator StartShoot()
    {
        while (true)
        {
            Shoot();
            yield return new WaitForSeconds(timeBetweenShoot);
        }
    }

    private void Shoot()
    {
        var projectile = Instantiate(prefabProjectile);
        projectile.transform.position = positionToShoot.position;

        // 1 = virado para a direita, -1 = virado para a esquerda
        projectile.side = playerSideReference.localScale.x;
    }
}
