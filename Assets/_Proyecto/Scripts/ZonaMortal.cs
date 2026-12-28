using UnityEngine;

// ZONAMORTAL: un trigger grande debajo del nivel. Lo que caiga dentro y tenga vida, muere.
// Sirve igual para el jugador que para un enemigo que se caiga.
public class ZonaMortal : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        // ¿Lo que ha entrado tiene el script Life?
        Life life = other.GetComponent<Life>();
        if (life != null)
        {
            life.Kill();   // muerte inmediata, sin ir quitando vida poco a poco
        }
    }
}