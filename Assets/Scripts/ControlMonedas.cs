using UnityEngine;
using TMPro;

public class ControlMonedas : MonoBehaviour
{
    [Header("Configuracion")]
    public Collider2D meta;
    public TextMeshProUGUI textoContador;

    private int monedasTotales;
    private int monedasRecolectadas = 0;

    void Awake()
    {
        Moneda[] monedas = FindObjectsOfType<Moneda>();
        monedasTotales = monedas.Length;

        ActualizarTexto();

        if (meta != null)
            meta.enabled = false;

        if (monedasTotales == 0)
            ActivarMeta();
    }

    public void RecogerMoneda()
    {
        monedasRecolectadas++;

        ActualizarTexto();

        if (monedasRecolectadas >= monedasTotales)
            ActivarMeta();
    }

    void ActualizarTexto()
    {
        if (textoContador != null)
        {
            textoContador.text = "Monedas: " +
                monedasRecolectadas + "/" + monedasTotales;
        }
    }

    void ActivarMeta()
    {
        if (meta != null)
            meta.enabled = true;

        Debug.Log("¡Todas las monedas recolectadas!");
    }
}

