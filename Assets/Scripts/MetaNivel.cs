
using UnityEngine;
using UnityEngine.SceneManagement;

public class MetaNivel : MonoBehaviour
{
    public GameObject mensajeVictoria;
    public GameObject botonSiguienteNivel;

    public string siguienteNivel = "Nivel2";

    private bool nivelTerminado = false;

    void Start()
    {
        mensajeVictoria.SetActive(false);
        botonSiguienteNivel.SetActive(false);
    }

    void OnTriggerEnter2D(Collider2D otro)
    {
        Debug.Log("¡Algo tocó la meta!: " + otro.name);

        if (nivelTerminado)
            return;

        if (otro.transform.root.CompareTag("Player"))
        {
            nivelTerminado = true;

            Debug.Log("¡Nivel terminado!");

            mensajeVictoria.SetActive(true);
            botonSiguienteNivel.SetActive(true);

            Rigidbody2D rb = otro.GetComponentInParent<Rigidbody2D>();

            if (rb != null)
            {
                rb.velocity = Vector2.zero;
                rb.simulated = false;
            }
        }
    }

    public void CargarSiguienteNivel()
    {
        SceneManager.LoadScene(siguienteNivel);
    }
}
