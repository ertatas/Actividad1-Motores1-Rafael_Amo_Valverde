using UnityEngine;               // herramientas de Unity
using UnityEngine.InputSystem;   // necesario para leer las Input Actions

// Obliga a que el objeto tenga un CharacterController (si falta, Unity lo añade).
[RequireComponent(typeof(CharacterController))]
public class Jugador : MonoBehaviour
{
    [Header("Movimiento")]
    [SerializeField] private float horizontalSpeed = 3f;   // metros por segundo
    [SerializeField] private float jumpSpeed = 6f;         // velocidad con la que despega
    [SerializeField] private float gravity = -9.8f;        // m/s², negativa = hacia abajo

    // NUEVO. Salto variable: si sueltas el salto mientras sube, la subida se corta.
    // 0.5 = se queda con la mitad de la velocidad de subida que llevaba.
    [SerializeField] private float jumpCutMultiplier = 0.5f;

    [Header("Empujón al recibir daño")]                     // NUEVO
    [SerializeField] private float knockbackSpeed = 5f;    // velocidad hacia atrás
    [SerializeField] private float knockbackUp = 4f;       // velocidad hacia arriba (un saltito)
    [SerializeField] private float knockbackMinTime = 0.1f;     // NUEVO: tiempo mínimo (luego dura hasta tocar suelo)

    [Header("Dibujo")]
    [SerializeField] private Transform visuals;            // arrastrar aquí el hijo Visuals

    [Header("Muerte")]
    [SerializeField] private float rebirthDelay = 5f;      // segundos hasta reaparecer

    [Header("Input Actions")]
    [SerializeField] private InputActionReference move;    // arrastrar aquí Player/Move
    [SerializeField] private InputActionReference jump;    // arrastrar aquí Player/Jump

    private CharacterController controller;  // el componente que mueve la cápsula
    private Life life;                       // el script de vida de este mismo objeto
    private Vector3 respawnPosition;         // dónde reaparece
    private Vector2 rawMovement;             // lo que se pulsa: x = -1 (A), 0 (nada), 1 (D)
    private float verticalSpeed;             // velocidad de subida (+) o de bajada (-)
    private bool mustJump;                   // true = se ha pulsado saltar y está pendiente
    private bool mustCutJump;                // NUEVO: true = se ha soltado saltar y está pendiente
    private bool mustKnockback;              // NUEVO: true = le acaban de golpear y está pendiente
    private bool isKnockedBack;              // NUEVO: true = está saliendo despedido (las teclas no mandan)
    private float knockbackTimer;            // NUEVO: tiempo mínimo de empujón que queda
    private float knockbackDirection;        // NUEVO: +1 = empujado a la derecha, -1 = a la izquierda
    private PlataformaMovil currentPlatform; // la plataforma móvil que pisa (o null)

    // AWAKE: una sola vez, al nacer el objeto. Se usa para coger los componentes.
    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        life = GetComponent<Life>();
        respawnPosition = transform.position;      // al principio, reaparece donde empieza
    }

    // ONENABLE: al activarse. Encendemos las acciones y nos apuntamos a sus avisos.
    private void OnEnable()
    {
        move.action.Enable();                // sin esto, la acción no lee nada
        jump.action.Enable();

        move.action.started += OnMove;       // se empieza a pulsar
        move.action.performed += OnMove;     // cambia el valor
        move.action.canceled += OnMove;      // se suelta: el valor vuelve a 0

        jump.action.started += OnJump;            // el momento de pulsar
        jump.action.canceled += OnJumpReleased;   // NUEVO: el momento de soltar

        // Me apunto a los avisos de Life. Con UnityEvent se usa AddListener, no +=.
        life.onLifeDepleted.AddListener(OnPlayerDeath);
        life.onLifeChanged.AddListener(OnLifeChanged);   // NUEVO
    }

    // ONDISABLE: el espejo de OnEnable. Todo lo que se suma allí, se resta aquí.
    private void OnDisable()
    {
        move.action.started -= OnMove;
        move.action.performed -= OnMove;
        move.action.canceled -= OnMove;

        jump.action.started -= OnJump;
        jump.action.canceled -= OnJumpReleased;   // NUEVO

        move.action.Disable();
        jump.action.Disable();

        life.onLifeDepleted.RemoveListener(OnPlayerDeath);
        life.onLifeChanged.RemoveListener(OnLifeChanged);   // NUEVO
    }

    // Unity llama a este método cada vez que cambia la acción. Solo guarda el valor.
    private void OnMove(InputAction.CallbackContext context)
    {
        rawMovement = context.ReadValue<Vector2>();
    }

    // Se ha pulsado el espacio: solo lo apuntamos. El salto lo hace Update.
    private void OnJump(InputAction.CallbackContext context)
    {
        mustJump = true;
    }

    // NUEVO. Se ha soltado el espacio: también solo lo apuntamos.
    private void OnJumpReleased(InputAction.CallbackContext context)
    {
        mustCutJump = true;
    }

    // NUEVO. La llama Life en cada cambio de vida (vida de antes, de ahora y total).
    private void OnLifeChanged(float oldLife, float newLife, float maxLife)
    {
        // Solo si ha bajado y sigue vivo (si ha muerto, ya se encarga OnPlayerDeath).
        if (newLife < oldLife && newLife > 0f)
        {
            // Empujado hacia atrás: al contrario de donde mira.
            // visuals.localScale.x es +1 si mira a la derecha y -1 si mira a la izquierda.
            knockbackDirection = -visuals.localScale.x;
            mustKnockback = true;
        }
    }

    // La llama un Checkpoint al atravesarlo: a partir de ahora reaparece ahí.
    public void SetCheckpoint(Vector3 position)
    {
        respawnPosition = position;
    }

    // La llama Life cuando la vida llega a 0.
    private void OnPlayerDeath()
    {
        gameObject.SetActive(false);                    // desaparece
        Invoke(nameof(PlayerRebirth), rebirthDelay);    // y vuelve dentro de X segundos
    }

    // Vuelve a la vida en el último checkpoint (o donde empezó, si no ha pasado ninguno).
    private void PlayerRebirth()
    {
        // Como el objeto está apagado, el CharacterController no estorba: puedo moverlo directamente.
        transform.position = respawnPosition;     // el último checkpoint (o la salida)
        verticalSpeed = 0f;            // que no reaparezca cayendo a toda velocidad
        rawMovement = Vector2.zero;    // que no reaparezca andando solo
        mustJump = false;
        mustCutJump = false;           // NUEVO
        mustKnockback = false;         // NUEVO: que no reaparezca saliendo despedido
        isKnockedBack = false;         // NUEVO
        knockbackTimer = 0f;           // NUEVO

        gameObject.SetActive(true);    // vuelve (se ejecuta OnEnable otra vez)
        life.Restart();                // vida al máximo
    }

    // UPDATE: en cada frame. Aquí se calcula la velocidad y se mueve el personaje.
    private void Update()
    {
        // 1. Si está en el suelo, la caída no se acumula.
        //    -2 en vez de 0: un empujoncito que lo mantiene pegado al suelo.
        if (controller.isGrounded)
        {
            verticalSpeed = -2f;
        }

        // 2. La gravedad cambia la velocidad un poquito en cada frame (por eso acelera).
        verticalSpeed += gravity * Time.deltaTime;

        // 3. El salto: solo si se ha pulsado Y está tocando el suelo.
        if (mustJump && controller.isGrounded)
        {
            verticalSpeed = jumpSpeed;
        }
        mustJump = false;   // la pulsación se gasta siempre, haya saltado o no

        // 3b. NUEVO. Salto variable: si ha soltado el espacio y todavía sube, corto la subida.
        //     Toque corto = salto bajito; mantener = salto completo.
        if (mustCutJump && verticalSpeed > 0f)
        {
            verticalSpeed *= jumpCutMultiplier;   // *= significa "multiplícalo por"
        }
        mustCutJump = false;

        // 3c. NUEVO. Empujón: un saltito hacia arriba y empieza la cuenta atrás sin control.
        //     Va aquí (y no en OnLifeChanged) para que el paso 1 no lo pise poniendo -2.
        if (mustKnockback)
        {
            verticalSpeed = knockbackUp;
            isKnockedBack = true;
            knockbackTimer = knockbackMinTime;
            mustKnockback = false;
        }

        // 4. Velocidad horizontal: la de las teclas... o la del empujón, si le acaban de golpear.
        float horizontal = rawMovement.x * horizontalSpeed;

        if (isKnockedBack)
        {
            // NUEVO. El empujón se acaba al volver a tocar el suelo, para que caiga en arco.
            // El tiempo mínimo evita que se acabe en el primer instante, cuando aún está en el suelo.
            knockbackTimer -= Time.deltaTime;
            if (knockbackTimer <= 0f && controller.isGrounded)
            {
                isKnockedBack = false;
            }
        }

        if (isKnockedBack)
        {
            horizontal = knockbackDirection * knockbackSpeed;   // NUEVO: mientras dura, las teclas no mandan
        }
        else
        {
            // 5. Mirar hacia donde camina: damos la vuelta a Visuals con la escala.
            //    Escala X = -1 es un espejo: el dibujo y el farol pasan al otro lado.
            //    (Durante el empujón no gira: sale despedido de espaldas, mirando al que le pegó.)
            if (rawMovement.x > 0f)
            {
                visuals.localScale = new Vector3(1f, 1f, 1f);    // mira a la derecha
            }
            else if (rawMovement.x < 0f)
            {
                visuals.localScale = new Vector3(-1f, 1f, 1f);   // mira a la izquierda
            }
            // Si no se pulsa nada (0), no tocamos nada: se queda mirando donde estaba.
        }

        // 6. Juntamos las dos velocidades: la horizontal y la vertical.
        Vector3 velocidad = Vector3.right * horizontal
                          + Vector3.up * verticalSpeed;

        // 7. Si estoy encima de una plataforma móvil, me muevo lo mismo que ella.
        Vector3 platformMove = Vector3.zero;
        if (currentPlatform != null)
        {
            platformMove = currentPlatform.Delta;
        }
        currentPlatform = null;   // la olvido: si sigo encima, Move() me la vuelve a dar

        // 8. Move() pide una DISTANCIA: distancia = velocidad * tiempo del frame (+ lo de la plataforma).
        controller.Move(velocidad * Time.deltaTime + platformMove);
    }

    // Unity la llama DURANTE controller.Move(), por cada cosa con la que choca la cápsula.
    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        // normal.y > 0.5 = lo que he tocado está DEBAJO de mí (lo piso), no es una pared ni un techo.
        if (hit.normal.y > 0.5f)
        {
            // ¿Lo que piso es una plataforma móvil? Si no, GetComponent devuelve null.
            currentPlatform = hit.collider.GetComponent<PlataformaMovil>();
        }
    }
}