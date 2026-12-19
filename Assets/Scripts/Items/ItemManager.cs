using TMPro;
using UnityEngine;

// Guarda quantas moedas o jogador pegou e mostra na tela
public class ItemManager : MonoBehaviour
{
    public static ItemManager Instance;

    public int coins;
    public TextMeshProUGUI uiTextCoins;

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
        coins = 0;
        UpdateUI();
    }

    public void AddCoins(int amount = 1)
    {
        coins += amount;
        UpdateUI();
    }

    private void UpdateUI()
    {
        uiTextCoins.text = "x " + coins;
    }
}
