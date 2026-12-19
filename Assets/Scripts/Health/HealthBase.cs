using System;
using UnityEngine;

// Serve para qualquer objeto que precise ter vida
public class HealthBase : MonoBehaviour
{
    public int startLife = 10;
    public bool destroyOnKill = false;
    public float delayToKill = 0f;

    public event Action OnKill;

    private int _currentLife;
    private bool _isDead;

    private void Awake()
    {
        Init();
    }

    private void Init()
    {
        _isDead = false;
        _currentLife = startLife;
    }

    public void Damage(int damage)
    {
        if (_isDead) return;

        _currentLife -= damage;

        if (_currentLife <= 0)
            Kill();
    }

    private void Kill()
    {
        _isDead = true;
        OnKill?.Invoke();

        if (destroyOnKill)
            Destroy(gameObject, delayToKill);
    }
}
