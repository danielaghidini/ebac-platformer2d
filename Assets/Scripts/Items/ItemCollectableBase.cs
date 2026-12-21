using UnityEngine;

// Base de qualquer item coletavel
public class ItemCollectableBase : MonoBehaviour
{
    public string compareTag = "Player";
    public ParticleSystem coinVFX;

    [Header("Sounds")]
    public AudioSource audioSource;

    private void Awake()
    {
        // Tira o efeito e o som de dentro da moeda, para nao sumirem junto com ela
        if (coinVFX != null)
            coinVFX.transform.SetParent(null);

        if (audioSource != null)
            audioSource.transform.SetParent(null);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.transform.CompareTag(compareTag))
        {
            Collect();
        }
    }

    protected virtual void Collect()
    {
        gameObject.SetActive(false);
        OnCollect();
    }

    protected virtual void OnCollect()
    {
        if (coinVFX != null)
            coinVFX.Play();

        if (audioSource != null)
            audioSource.Play();
    }
}