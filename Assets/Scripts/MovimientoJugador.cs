

using UnityEngine;

public class MovimientoJugador : MonoBehaviour
{
    [Header("Movimiento")]
    public float velocidad = 5f;
    public float fuerzaSalto = 10f;

    [Header("Deteccion del suelo")]
    public Transform detectorSuelo;
    public float radioDeteccion = 0.2f;
    public LayerMask capaSuelo;

    private Rigidbody2D rb;
    private float movimiento;
    private bool estaEnSuelo;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        movimiento = Input.GetAxisRaw("Horizontal");

        estaEnSuelo = Physics2D.OverlapCircle(
            detectorSuelo.position,
            radioDeteccion,
            capaSuelo
        );

        if (Input.GetKeyDown(KeyCode.Space) && estaEnSuelo)
        {
            rb.velocity = new Vector2(
                rb.velocity.x,
                fuerzaSalto
            );
        }
    }

    void FixedUpdate()
    {
        rb.velocity = new Vector2(
            movimiento * velocidad,
            rb.velocity.y
        );
    }

    void OnDrawGizmosSelected()
    {
        if (detectorSuelo != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(
                detectorSuelo.position,
                radioDeteccion
            );
        }
    }
}

