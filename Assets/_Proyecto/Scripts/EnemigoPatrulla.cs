using UnityEngine;

// ENEMIGOPATRULLA: el enemigo va y viene entre su posición inicial y otra,
// y su dibujo mira hacia donde camina (igual que el del jugador).
public class EnemigoPatrulla : MonoBehaviour
{
    // Hasta dónde va, contado desde donde empieza: (-4, 0, 0) = 4 metros a la izquierda.
    [SerializeField] private Vector3 offset = new Vector3(-4f, 0f, 0f);
    [SerializeField] private float speed = 1f;        // metros por segundo (los zombis, despacio)
    [SerializeField] private Transform visuals;       // arrastrar aquí el hijo Visuals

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
        Vector3 target = goingToEnd ? endPosition : startPosition;

        // Hacia dónde va en X: positivo = derecha, negativo = izquierda.
        float direction = target.x - transform.position.x;

        transform.position = Vector3.MoveTowards(transform.position, target, speed * Time.deltaTime);

        if (transform.position == target)
        {
            goingToEnd = !goingToEnd;   // ha llegado: media vuelta
        }

        // Los dibujos de los zombis miran a la derecha: espejo cuando va a la izquierda.
        if (direction > 0f)
        {
            visuals.localScale = new Vector3(1f, 1f, 1f);
        }
        else if (direction < 0f)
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
    }
}