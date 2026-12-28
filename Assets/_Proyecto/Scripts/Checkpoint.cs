using UnityEngine;

// CHECKPOINT: cuando el jugador lo atraviesa, pasa a ser su nuevo punto de reaparición.
// Va en un objeto con un collider marcado como Is Trigger.
public class Checkpoint : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        // Solo nos interesa el jugador: si no tiene el script Jugador, no hacemos nada.
        Jugador jugador = other.GetComponent<Jugador>();
        if (jugador != null)
        {
            jugador.SetCheckpoint(transform.position);
        }
    }
}