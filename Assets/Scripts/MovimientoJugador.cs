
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

    [Header("Sonido de salto")]
    public AudioSource audioSalto;
    public AudioClip sonidoSalto;

    [Header("Sonido de choque")]
    public AudioClip sonidoChoque;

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

            if (audioSalto != null && sonidoSalto != null)
            {
                audioSalto.PlayOneShot(sonidoSalto);
            }
        }
    }

    void FixedUpdate()
    {
        rb.velocity = new Vector2(
            movimiento * velocidad,
            rb.velocity.y
        );
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Peligro"))
        {
            if (audioSalto != null && sonidoChoque != null)
            {
                audioSalto.PlayOneShot(sonidoChoque);
            }
        }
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
