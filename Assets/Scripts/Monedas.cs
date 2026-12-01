using UnityEngine;

public class Moneda : MonoBehaviour
{
    public AudioClip sonidoMoneda;
    public float volumen = 1f;

    private void OnTriggerEnter2D(Collider2D otro)
    {
        if (otro.transform.root.CompareTag("Player"))
        {
            ControlMonedas contador =
                FindObjectOfType<ControlMonedas>();

            if (contador != null)
                contador.RecogerMoneda();

            if (sonidoMoneda != null)
                AudioSource.PlayClipAtPoint(
                    sonidoMoneda,
                    transform.position,
                    volumen
                );

            Destroy(gameObject);
        }
    }
}