
using UnityEngine;

#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class JugadorController : MonoBehaviour
{
    [SerializeField] private float velocidad = 5f;
    [SerializeField] private float fuerzaSalto = 8f;
    [SerializeField] private LayerMask capaSuelo;

    private Rigidbody2D rb;
    private BoxCollider2D col;
    private SpriteRenderer sprite;
    private Animator animator;

    private float movimiento;
    private bool solicitarSalto;
    private bool enSuelo;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<BoxCollider2D>();
        sprite = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
    }

    private void Update()
    {
        movimiento = 0;

#if ENABLE_INPUT_SYSTEM
        if (Keyboard.current == null) return;

        if (Keyboard.current.aKey.isPressed ||
            Keyboard.current.leftArrowKey.isPressed)
            movimiento -= 1;

        if (Keyboard.current.dKey.isPressed ||
            Keyboard.current.rightArrowKey.isPressed)
            movimiento += 1;

        if (Keyboard.current.spaceKey.wasPressedThisFrame)
            solicitarSalto = true;
#else
        movimiento = Input.GetAxisRaw("Horizontal");

        if (Input.GetKeyDown(KeyCode.Space))
            solicitarSalto = true;
#endif

        // Detectar si el jugador está en el suelo
        enSuelo = col.IsTouchingLayers(capaSuelo)
            && rb.linearVelocity.y <= 0.1f;

        // Cambiar la dirección del personaje
if (movimiento > 0)
    sprite.flipX = true;
else if (movimiento < 0)
    sprite.flipX = false;

        // Actualizar las animaciones
        animator.SetFloat("Velocidad", Mathf.Abs(movimiento));
        animator.SetBool("EnSuelo", enSuelo);
    }

    private void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(
            movimiento * velocidad,
            rb.linearVelocity.y
        );

        if (solicitarSalto && col.IsTouchingLayers(capaSuelo))
        {
            rb.linearVelocity = new Vector2(
                rb.linearVelocity.x,
                fuerzaSalto
            );
        }

        solicitarSalto = false;
    }
}
