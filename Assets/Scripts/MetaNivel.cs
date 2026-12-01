
using UnityEngine;
using UnityEngine.SceneManagement;

public class MetaNivel : MonoBehaviour
{
    [Header("Victoria")]
    public GameObject mensajeVictoria;
    public GameObject botonSiguienteNivel;
    public GameObject pantallaFinal;

    [Header("Sonido de victoria")]
    public AudioClip sonidoVictoria;
    public float volumenVictoria = 1f;

    public string siguienteNivel = "Nivel2";
    public bool esUltimoNivel = false;

    private bool nivelTerminado = false;

    void Start()
    {
        if (mensajeVictoria != null)
            mensajeVictoria.SetActive(false);

        if (botonSiguienteNivel != null)
            botonSiguienteNivel.SetActive(false);

        if (pantallaFinal != null)
            pantallaFinal.SetActive(false);
    }

    void OnTriggerEnter2D(Collider2D otro)
    {
        if (nivelTerminado)
            return;

        if (otro.transform.root.CompareTag("Player"))
        {
            nivelTerminado = true;

            // Reproducir sonido de victoria
            if (sonidoVictoria != null)
            {
                AudioSource.PlayClipAtPoint(
                    sonidoVictoria,
                    transform.position,
                    volumenVictoria
                );
            }

            // Detener al jugador
            Rigidbody2D rb = otro.GetComponentInParent<Rigidbody2D>();

            if (rb != null)
            {
                rb.velocity = Vector2.zero;
                rb.simulated = false;
            }

            if (esUltimoNivel)
            {
                if (pantallaFinal != null)
                    pantallaFinal.SetActive(true);
            }
            else
            {
                if (mensajeVictoria != null)
                    mensajeVictoria.SetActive(true);

                if (botonSiguienteNivel != null)
                    botonSiguienteNivel.SetActive(true);
            }
        }
    }

    public void CargarSiguienteNivel()
    {
        SceneManager.LoadScene(siguienteNivel);
    }

    public void CargarMenuPrincipal()
    {
        SceneManager.LoadScene("MenuPrincipal");
    }
}
