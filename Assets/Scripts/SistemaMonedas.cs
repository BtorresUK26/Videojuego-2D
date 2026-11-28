
using UnityEngine;
using TMPro;

public class SistemaMonedas : MonoBehaviour
{
    public int monedas = 0;
    public TMP_Text textoMonedas;

    void Start()
    {
        ActualizarTexto();
    }

    public void SumarMoneda()
    {
        monedas++;
        ActualizarTexto();
    }

    void ActualizarTexto()
    {
        textoMonedas.text = "Monedas: " + monedas;
    }
}
