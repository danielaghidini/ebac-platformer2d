using UnityEngine;

// Base de qualquer item coletavel
public class ItemCollectableBase : MonoBehaviour
{
    public string compareTag = "Player";
    public ParticleSystem coinVFX;

    private void Awake()
    {
        // Tira o efeito de dentro da moeda, para ele nao sumir junto com ela
        if (coinVFX != null)
            coinVFX.transform.SetParent(null);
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
    }
}
