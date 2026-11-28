using UnityEngine;
using UnityEngine.SceneManagement;

public class DetectorPeligro : MonoBehaviour
{
    public GameObject mensajeDerrota;
    private bool perdio = false;

    private void OnTriggerEnter2D(Collider2D otro)
    {
        Debug.Log("Colision detectada con: " + otro.name);

        if (otro.CompareTag("Peligro") && !perdio)
        {
            perdio = true;
            mensajeDerrota.SetActive(true);

            Rigidbody2D rb = GetComponent<Rigidbody2D>();
            if (rb != null)
                rb.velocity = Vector2.zero;

            MovimientoJugador movimiento = GetComponent<MovimientoJugador>();
            if (movimiento != null)
                movimiento.enabled = false;
        }
    }

    private void Update()
    {
        if (perdio && Input.GetKeyDown(KeyCode.R))
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}