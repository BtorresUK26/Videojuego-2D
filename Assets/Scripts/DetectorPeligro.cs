

using UnityEngine;
using UnityEngine.SceneManagement;

public class DetectorPeligro : MonoBehaviour
{
    [Header("Derrota")]
    public GameObject mensajeDerrota;

    [Header("Sonido de choque")]
    public AudioClip sonidoChoque;
    public float volumenChoque = 1f;

    private bool perdio = false;

    private void OnTriggerEnter2D(Collider2D otro)
    {
        Debug.Log("Colision detectada con: " + otro.name);

        if (otro.CompareTag("Peligro") && !perdio)
        {
            perdio = true;

            // Reproducir sonido sin depender del Audio Source
            if (sonidoChoque != null)
            {
                AudioSource.PlayClipAtPoint(
                    sonidoChoque,
                    transform.position,
                    volumenChoque
                );
            }

            // Mostrar mensaje de derrota
            if (mensajeDerrota != null)
            {
                mensajeDerrota.SetActive(true);
            }

            // Detener al jugador
            Rigidbody2D rb = GetComponent<Rigidbody2D>();

            if (rb != null)
            {
                rb.velocity = Vector2.zero;
                rb.constraints = RigidbodyConstraints2D.FreezeAll;
            }

            // Desactivar movimiento
            MovimientoJugador movimiento =
                GetComponent<MovimientoJugador>();

            if (movimiento != null)
            {
                movimiento.enabled = false;
            }

            Debug.Log("¡Jugador derrotado!");
        }
    }

    private void Update()
    {
        if (perdio && Input.GetKeyDown(KeyCode.R))
        {
            SceneManager.LoadScene(
                SceneManager.GetActiveScene().buildIndex
            );
        }
    }
}
