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

    [Header("Dibujo")]
    [SerializeField] private Transform visuals;            // NUEVO: arrastrar aquí el hijo Visuals

    [Header("Muerte")]
    [SerializeField] private float rebirthDelay = 5f;      // segundos hasta reaparecer

    [Header("Input Actions")]
    [SerializeField] private InputActionReference move;    // arrastrar aquí Player/Move
    [SerializeField] private InputActionReference jump;    // arrastrar aquí Player/Jump

    private CharacterController controller;  // el componente que mueve la cápsula
    private Life life;                       // el script de vida de este mismo objeto
    private Vector3 startPosition;           // dónde empezó (para reaparecer ahí)
    private Vector2 rawMovement;             // lo que se pulsa: x = -1 (A), 0 (nada), 1 (D)
    private float verticalSpeed;             // velocidad de subida (+) o de bajada (-)
    private bool mustJump;                   // true = se ha pulsado saltar y está pendiente

    // AWAKE: una sola vez, al nacer el objeto. Se usa para coger los componentes.
    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        life = GetComponent<Life>();
        startPosition = transform.position;        // apunto la posición inicial
    }

    // ONENABLE: al activarse. Encendemos las acciones y nos apuntamos a sus avisos.
    private void OnEnable()
    {
        move.action.Enable();                // sin esto, la acción no lee nada
        jump.action.Enable();

        move.action.started += OnMove;       // se empieza a pulsar
        move.action.performed += OnMove;     // cambia el valor
        move.action.canceled += OnMove;      // se suelta: el valor vuelve a 0

        jump.action.started += OnJump;       // solo interesa el momento de pulsar

        // Me apunto al aviso "se acabó la vida". Con UnityEvent se usa AddListener, no +=.
        life.onLifeDepleted.AddListener(OnPlayerDeath);
    }

    // ONDISABLE: el espejo de OnEnable. Todo lo que se suma allí, se resta aquí.
    private void OnDisable()
    {
        move.action.started -= OnMove;
        move.action.performed -= OnMove;
        move.action.canceled -= OnMove;

        jump.action.started -= OnJump;

        move.action.Disable();
        jump.action.Disable();

        life.onLifeDepleted.RemoveListener(OnPlayerDeath);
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

    // La llama Life cuando la vida llega a 0.
    private void OnPlayerDeath()
    {
        gameObject.SetActive(false);                    // desaparece
        Invoke(nameof(PlayerRebirth), rebirthDelay);    // y vuelve dentro de X segundos
    }

    // Vuelve a la vida en el punto de salida.
    private void PlayerRebirth()
    {
        // Como el objeto está apagado, el CharacterController no estorba: puedo moverlo directamente.
        transform.position = startPosition;
        verticalSpeed = 0f;            // que no reaparezca cayendo a toda velocidad
        rawMovement = Vector2.zero;    // que no reaparezca andando solo
        mustJump = false;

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

        // 4. NUEVO. Mirar hacia donde camina: damos la vuelta a Visuals con la escala.
        //    Escala X = -1 es un espejo: el dibujo y el farol pasan al otro lado.
        //    (No lo giramos 180°: el dibujo quedaría de espaldas a la cámara y la luz no le daría de frente.)
        if (rawMovement.x > 0f)
        {
            visuals.localScale = new Vector3(1f, 1f, 1f);    // mira a la derecha
        }
        else if (rawMovement.x < 0f)
        {
            visuals.localScale = new Vector3(-1f, 1f, 1f);   // mira a la izquierda
        }
        // Si no se pulsa nada (0), no tocamos nada: se queda mirando donde estaba.

        // 5. Juntamos las dos velocidades: la horizontal (A y D) y la vertical.
        Vector3 velocidad = Vector3.right * (rawMovement.x * horizontalSpeed)
                          + Vector3.up * verticalSpeed;

        // 6. Move() pide una DISTANCIA: distancia = velocidad * tiempo del frame.
        controller.Move(velocidad * Time.deltaTime);
    }
}