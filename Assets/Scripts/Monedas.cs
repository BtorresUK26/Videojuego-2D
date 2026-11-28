
using UnityEngine;

public class Moneda : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            SistemaMonedas sistema = FindObjectOfType<SistemaMonedas>();

            if (sistema != null)
            {
                sistema.SumarMoneda();
                Destroy(gameObject);
            }
        }
    }
}
