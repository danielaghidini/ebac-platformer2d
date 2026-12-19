using UnityEngine;

// Serve para qualquer inimigo: da dano, recebe dano e morre
public class EnemyBase : MonoBehaviour
{
    public int damage = 10;
    public HealthBase healthBase;
    public float timeToDestroy = 1f;

    [Header("Animation Setup")]
    public Animator animator;
    public string triggerAttack = "Attack";
    public string triggerDeath = "Death";

    private void Awake()
    {
        // Pede para ser avisado quando a vida acabar
        if (healthBase != null)
            healthBase.OnKill += OnEnemyKill;
    }

    private void OnEnemyKill()
    {
        healthBase.OnKill -= OnEnemyKill;
        PlayDeathAnimation();
        Destroy(gameObject, timeToDestroy);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        var health = collision.gameObject.GetComponent<HealthBase>();

        if (health != null)
        {
            health.Damage(damage);
            PlayAttackAnimation();
        }
    }

    public void Damage(int amount)
    {
        healthBase.Damage(amount);
    }

    private void PlayAttackAnimation()
    {
        animator.SetTrigger(triggerAttack);
    }

    private void PlayDeathAnimation()
    {
        animator.SetTrigger(triggerDeath);
    }
}
