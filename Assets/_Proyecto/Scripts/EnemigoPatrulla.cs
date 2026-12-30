using UnityEngine;

// ENEMIGOPATRULLA: el enemigo va y viene entre su posición inicial y otra,
// y su dibujo mira hacia donde camina (igual que el del jugador).
// Si ve al jugador, o si le disparan, se lanza a perseguirle hasta que muera uno de los dos.
// Anda pegado al suelo, así que sube y baja escaleras (escalones pequeños),
// pero no cruza huecos ni sube muros: ahí se para (persiguiendo) o se da la vuelta (patrullando).
public class EnemigoPatrulla : MonoBehaviour
{
    [Header("Patrulla")]
    // Hasta dónde va, contado desde donde empieza: (-4, 0, 0) = 4 metros a la izquierda.
    [SerializeField] private Vector3 offset = new Vector3(-4f, 0f, 0f);
    [SerializeField] private float speed = 1f;        // metros por segundo (los zombis, despacio)
    [SerializeField] private Transform visuals;       // arrastrar aquí el hijo Visuals

    [Header("Persecución")]
    [SerializeField] private float detectionRange = 6f;              // cuántos metros ve (distancia: siempre positiva)
    [SerializeField] private bool seesBehind = true;                 // NUEVO: true = ve hacia los dos lados; false = solo hacia donde mira
    [SerializeField] private float chaseSpeedMultiplier = 1.5f;      // persigue 1.5 veces más rápido que patrulla

    [Header("Suelo")]
    [SerializeField] private LayerMask groundLayers = 1;             // qué cuenta como suelo (1 = capa Default)
    [SerializeField] private float feetDistance = 1f;                // del centro del zombi a sus pies
    [SerializeField] private float maxStepHeight = 0.5f;             // escalón más alto que puede subir o bajar

    private Vector3 startPosition;
    private Vector3 endPosition;
    private bool goingToEnd = true;   // true = va hacia el final; false = vuelve al principio

    private Transform player;   // el jugador
    private Life life;          // la vida de este zombi (para saber si le disparan)
    private bool isChasing;     // true = persiguiendo; false = patrullando

    private void Awake()
    {
        startPosition = transform.position;
        endPosition = startPosition + offset;
        life = GetComponent<Life>();
    }

    private void Start()
    {
        // Igual que en el Escupidor: busco al jugador una vez, al empezar.
        Jugador jugador = FindFirstObjectByType<Jugador>();
        if (jugador != null)
        {
            player = jugador.transform;
        }
    }

    private void OnEnable()
    {
        // Me apunto al aviso de Life: si me quitan vida, voy a por el jugador.
        if (life != null)
        {
            life.onLifeChanged.AddListener(OnLifeChanged);
        }
    }

    private void OnDisable()
    {
        if (life != null)
        {
            life.onLifeChanged.RemoveListener(OnLifeChanged);
        }
    }

    // Life me avisa de cada cambio de vida. Si ha bajado, me han disparado.
    private void OnLifeChanged(float oldLife, float newLife, float maxLife)
    {
        if (newLife < oldLife)
        {
            isChasing = true;
        }
    }

    private void Update()
    {
        // ¿Sigue vivo el jugador? Si ha muerto (está desactivado), dejo de perseguir.
        if (player == null || !player.gameObject.activeInHierarchy)
        {
            isChasing = false;
        }
        else if (!isChasing && CanSeePlayer())
        {
            isChasing = true;   // le he visto: a por él
        }

        if (isChasing)
        {
            Chase();
        }
        else
        {
            Patrol();
        }
    }

    // Patrulla: andar en X hacia el punto de turno, pegado al suelo.
    // No usa MoveTowards en línea recta: si vuelve de perseguir desde otra altura,
    // regresa andando por el suelo (y por las escaleras), no atravesando el escenario.
    private void Patrol()
    {
        float targetX = goingToEnd ? endPosition.x : startPosition.x;
        float distanceX = targetX - transform.position.x;

        // Ha llegado al punto de turno: media vuelta.
        if (Mathf.Abs(distanceX) < 0.05f)
        {
            goingToEnd = !goingToEnd;
            return;
        }

        float side = Mathf.Sign(distanceX);   // +1 = hacia la derecha, -1 = hacia la izquierda
        Face(side);

        // Mathf.Min = el más pequeño de los dos: así no se pasa del punto de turno.
        float step = Mathf.Min(speed * Time.deltaTime, Mathf.Abs(distanceX));

        // Si no puede dar el paso (hueco o muro), se da la vuelta.
        if (!WalkStep(side, step))
        {
            goingToEnd = !goingToEnd;
        }
    }

    // Perseguir: andar en X hacia el jugador, pegado al suelo.
    private void Chase()
    {
        float distanceX = player.position.x - transform.position.x;

        Face(distanceX);

        // Ya está encima: no se mueve (si no, temblaría de un lado a otro).
        if (Mathf.Abs(distanceX) < 0.2f)
        {
            return;
        }

        float side = Mathf.Sign(distanceX);   // +1 = el jugador está a la derecha, -1 = a la izquierda

        // Si delante hay un hueco o un muro, WalkStep no le mueve: se queda esperando en el borde.
        WalkStep(side, speed * chaseSpeedMultiplier * Time.deltaTime);
    }

    // ¿Ve al jugador? Si está cerca, a su misma altura y (si seesBehind está desmarcado) delante.
    private bool CanSeePlayer()
    {
        Vector3 toPlayer = player.position - transform.position;

        if (Mathf.Abs(toPlayer.y) > 1.5f)
        {
            return false;   // muy arriba o muy abajo (otro nivel del escenario)
        }

        if (Mathf.Abs(toPlayer.x) > detectionRange)
        {
            return false;   // demasiado lejos
        }

        // NUEVO. Si ve hacia los dos lados, ya está: le ha visto.
        if (seesBehind)
        {
            return true;
        }

        // Si solo ve hacia delante: visuals.localScale.x es +1 si mira a la derecha y -1 si mira
        // a la izquierda. Si el jugador está al otro lado, no le ve: se le puede pillar por la espalda.
        return Mathf.Sign(toPlayer.x) == visuals.localScale.x;
    }

    // Intenta dar un paso en X siguiendo el suelo.
    // Lanza un rayo hacia abajo un poco por delante: si encuentra suelo a una altura parecida
    // a la de sus pies (un escalón pequeño), avanza y se coloca a la altura de ese suelo.
    // Devuelve true si ha podido avanzar y false si no (hueco o escalón demasiado alto).
    private bool WalkStep(float side, float step)
    {
        // Punto de salida: 0.3 m por delante y medio metro por encima del centro
        // (por encima de cualquier escalón que pueda subir).
        Vector3 origin = transform.position + new Vector3(side * 0.3f, 0.5f, 0f);
        float feetY = transform.position.y - feetDistance;

        // Raycast como en el Tema 9: out RaycastHit = "dime dónde ha chocado".
        // QueryTriggerInteraction.Ignore = que no cuenten los triggers (checkpoints, zona mortal...).
        if (!Physics.Raycast(origin, Vector3.down, out RaycastHit hit, 3f, groundLayers, QueryTriggerInteraction.Ignore))
        {
            return false;   // el rayo no ha chocado con nada: hay un hueco
        }

        // ¿El suelo de delante está demasiado alto (muro) o demasiado bajo (caída)?
        if (Mathf.Abs(hit.point.y - feetY) > maxStepHeight)
        {
            return false;
        }

        // Avanza en X y pone los pies a la altura del suelo que ha encontrado.
        transform.position = new Vector3(transform.position.x + side * step,
                                         hit.point.y + feetDistance,
                                         transform.position.z);
        return true;
    }

    // Los dibujos de los zombis miran a la derecha: espejo cuando va a la izquierda.
    private void Face(float direction)
    {
        if (direction > 0.01f)
        {
            visuals.localScale = new Vector3(1f, 1f, 1f);
        }
        else if (direction < -0.01f)
        {
            visuals.localScale = new Vector3(-1f, 1f, 1f);
        }
    }

    // Dibuja el recorrido en la vista Scene (solo en el editor).
    private void OnDrawGizmosSelected()
    {
        Vector3 from = Application.isPlaying ? startPosition : transform.position;
        Gizmos.color = Color.red;
        Gizmos.DrawLine(from, from + offset);
        Gizmos.DrawWireSphere(from + offset, 0.3f);

        // En amarillo, hasta dónde ve: hacia los dos lados o solo hacia donde mira.
        if (visuals != null)
        {
            Gizmos.color = Color.yellow;
            Vector3 eye = transform.position + Vector3.up * 0.5f;
            Gizmos.DrawLine(eye, eye + new Vector3(visuals.localScale.x * detectionRange, 0f, 0f));
            if (seesBehind)
            {
                Gizmos.DrawLine(eye, eye - new Vector3(visuals.localScale.x * detectionRange, 0f, 0f));
            }
        }
    }
}