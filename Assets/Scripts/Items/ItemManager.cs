using UnityEngine;

// Soma as moedas que o jogador pegou e guarda nos Scriptable Objects
public class ItemManager : MonoBehaviour
{
    public static ItemManager Instance;

    public SOInt coins;
    public SOInt redCoins;

    private void Awake()
    {
        // Singleton: garante que so existe um ItemManager
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    private void Start()
    {
        ResetCoins();
    }

    private void ResetCoins()
    {
        coins.value = 0;
        redCoins.value = 0;
    }

    public void AddCoins(int amount = 1)
    {
        coins.value += amount;
    }

    public void AddRedCoins(int amount = 1)
    {
        redCoins.value += amount;
    }
}
