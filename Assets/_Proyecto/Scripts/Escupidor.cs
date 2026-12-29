using UnityEngine;

// ESCUPIDOR: zombi quieto que, cuando el jugador está a tiro, se gira hacia él
// y le lanza bolas de ácido cada cierto tiempo.
// La curva (parábola) no la calcula este script: la bola sale con StartSpeed
// y la gravedad de su Rigidbody hace el resto.
public class Escupidor : MonoBehaviour
{
    [SerializeField] private GameObject projectilePrefab;  // el prefab BolaAcido
    [SerializeField] private Transform spitPoint;          // la boca (hijo de Visuals, como PuntoDisparo)
    [SerializeField] private Transform visuals;            // arrastrar aquí el hijo Visuals
    [SerializeField] private float range = 9f;             // a cuántos metros en horizontal empieza a escupir
    [SerializeField] private float spitInterval = 2f;      // segundos entre bola y bola

    private Transform player;      // el jugador, para saber dónde está
    private float nextSpitTime;    // a partir de qué momento puede volver a escupir

    private void Start()
    {
        // NUEVO: FindFirstObjectByType<Tipo>() busca en la escena el primer objeto
        // que tenga ese script. Así no hay que arrastrar el jugador a cada escupidor.
        Jugador jugador = FindFirstObjectByType<Jugador>();
        if (jugador != null)
        {
            player = jugador.transform;
        }

        // La primera bola, no nada más empezar: espera un intervalo.
        nextSpitTime = Time.time + spitInterval;
    }

    private void Update()
    {
        // Sin jugador en la escena, o con el jugador muerto (desactivado), no hace nada.
        // NUEVO: activeInHierarchy = "¿está encendido este objeto?"
        if (player == null || !player.gameObject.activeInHierarchy)
        {
            return;
        }

        // Distancia en X: positiva = el jugador está a la derecha; negativa = a la izquierda.
        float distanceX = player.position.x - transform.position.x;

        // NUEVO: Mathf.Abs = el número sin signo (-7 pasa a 7). Si está lejos, no hace nada.
        if (Mathf.Abs(distanceX) > range)
        {
            return;
        }

        // Se gira hacia el jugador. El dibujo mira a la derecha: +1 = derecha, -1 = espejo.
        float side = Mathf.Sign(distanceX);
        visuals.localScale = new Vector3(side, 1f, 1f);

        // ¿Le toca escupir ya? Mismo truco que el fireRate del Disparo.
        if (Time.time < nextSpitTime)
        {
            return;
        }
        nextSpitTime = Time.time + spitInterval;

        // La bola mira hacia el jugador (su frente, el eje Z, apunta a "side")
        // y StartSpeed la lanza hacia delante y hacia arriba.
        Quaternion rotation = Quaternion.LookRotation(new Vector3(side, 0f, 0f));
        Instantiate(projectilePrefab, spitPoint.position, rotation);
    }

    // Dibuja en la vista Scene (solo en el editor) hasta dónde "ve": dos líneas verticales verdes.
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Vector3 left = transform.position + new Vector3(-range, 0f, 0f);
        Vector3 right = transform.position + new Vector3(range, 0f, 0f);
        Gizmos.DrawLine(left + Vector3.down, left + Vector3.up * 3f);
        Gizmos.DrawLine(right + Vector3.down, right + Vector3.up * 3f);
        Gizmos.DrawLine(left, right);
    }
}