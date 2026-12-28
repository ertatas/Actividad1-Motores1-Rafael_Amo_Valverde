using UnityEngine;
using UnityEngine.SceneManagement;   // NUEVO para ti: aquí vive SceneManager (cargar escenas)

// META: al llegar el jugador, la partida termina y el nivel vuelve a empezar.
// (En la Actividad 3, con HUD permitido, aquí irá una pantalla de "Has escapado".)
public class Meta : MonoBehaviour
{
    [SerializeField] private float restartDelay = 2f;   // segundos antes de reiniciar

    private bool reached;   // para no reiniciar dos veces si el trigger salta otra vez

    private void OnTriggerEnter(Collider other)
    {
        if (reached)
        {
            return;
        }

        Jugador jugador = other.GetComponent<Jugador>();
        if (jugador != null)
        {
            reached = true;
            jugador.gameObject.SetActive(false);    // el soldado "sale" del nivel
            Invoke(nameof(RestartLevel), restartDelay);
        }
    }

    private void RestartLevel()
    {
        // Vuelve a cargar la escena que está abierta: todo empieza de cero.
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}