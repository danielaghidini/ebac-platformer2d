using TMPro;
using UnityEngine;

// Mostra na tela o valor guardado em um SOInt
public class SOUIIntUpdate : MonoBehaviour
{
    public SOInt soInt;
    public TextMeshProUGUI uiTextValue;

    private void Update()
    {
        uiTextValue.text = "x " + soInt.value.ToString();
    }
}
