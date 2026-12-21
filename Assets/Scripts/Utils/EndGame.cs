using UnityEngine;

// Quando o jogador entra no trigger, mostra a tela de fim de jogo
public class EndGame : MonoBehaviour
{
    public string compareTag = "Player";
    public GameObject uiEndGame;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.transform.CompareTag(compareTag))
        {
            CallEndGame();
        }
    }

    private void CallEndGame()
    {
        uiEndGame.SetActive(true);
    }
}