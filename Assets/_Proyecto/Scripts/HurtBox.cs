using UnityEngine;
using UnityEngine.Events;

// HURTBOX: se pone en lo que RECIBE daño (el jugador, una caja, un enemigo).
public class HurtBox : MonoBehaviour
{
    // Lista de cosas que pasarán cuando nos golpeen.
    // Se rellena desde el Inspector.
    public UnityEvent onHit;

    // Unity la llama sola cuando chocamos con algo sólido.
    private void OnCollisionEnter(Collision collision)
    {
        CheckHit(collision.collider);
    }

    // Unity la llama sola cuando algo atraviesa un collider con Is Trigger.
    private void OnTriggerEnter(Collider otherCollider)
    {
        CheckHit(otherCollider);
    }

    // Las dos de arriba acaban aquí, para no escribir lo mismo dos veces.
    private void CheckHit(Collider otherCollider)
    {
        // ¿Lo que me ha tocado tiene el script HitBox?
        // Si no lo tiene, GetComponent devuelve null (nada).
        HitBox hitBox = otherCollider.GetComponent<HitBox>();

        if (hitBox != null)
        {
            hitBox.NotifyHit(this);   // aviso al que me ha golpeado
            onHit.Invoke();           // ejecuto mi propia lista
        }
    }
}