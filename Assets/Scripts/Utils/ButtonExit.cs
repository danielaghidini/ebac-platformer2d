using UnityEngine;

public class ButtonExit : MonoBehaviour
{
    public void Exit()
    {
        Debug.Log("Saindo do jogo");
        Application.Quit();
    }
}