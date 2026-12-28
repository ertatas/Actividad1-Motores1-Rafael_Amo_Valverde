using UnityEngine;

// PLATAFORMAMOVIL: va y vuelve entre su posición inicial y otra, sin parar.
// DefaultExecutionOrder(-10): Unity ejecuta su Update ANTES que el del jugador,
// así el jugador sabe cuánto se ha movido la plataforma en este mismo frame.
[DefaultExecutionOrder(-10)]
public class PlataformaMovil : MonoBehaviour
{
    // Hasta dónde va, contado desde donde empieza: (3, 0, 0) = 3 metros a la derecha.
    [SerializeField] private Vector3 offset = new Vector3(3f, 0f, 0f);
    [SerializeField] private float speed = 1.5f;   // metros por segundo

    // Cuánto se ha movido en este frame. El jugador lo lee para moverse con ella.
    // { get; private set; } = cualquiera puede leerlo, pero solo esta clase lo cambia.
    public Vector3 Delta { get; private set; }

    private Vector3 startPosition;
    private Vector3 endPosition;
    private bool goingToEnd = true;   // true = va hacia el final; false = vuelve al principio

    private void Awake()
    {
        startPosition = transform.position;
        endPosition = startPosition + offset;
    }

    private void Update()
    {
        Vector3 before = transform.position;
        Vector3 target = goingToEnd ? endPosition : startPosition;   // ?: = si... entonces... si no...

        // MoveTowards: avanza hacia el destino como mucho "speed * tiempo" metros, sin pasarse.
        transform.position = Vector3.MoveTowards(transform.position, target, speed * Time.deltaTime);

        // ¿Ha llegado? Pues media vuelta.
        if (transform.position == target)
        {
            goingToEnd = !goingToEnd;
        }

        Delta = transform.position - before;
    }

    // Dibuja en la vista Scene el recorrido (solo en el editor): una línea hasta el destino.
    private void OnDrawGizmosSelected()
    {
        Vector3 from = Application.isPlaying ? startPosition : transform.position;
        Gizmos.color = Color.cyan;
        Gizmos.DrawLine(from, from + offset);
        Gizmos.DrawWireCube(from + offset, transform.lossyScale);
    }
}