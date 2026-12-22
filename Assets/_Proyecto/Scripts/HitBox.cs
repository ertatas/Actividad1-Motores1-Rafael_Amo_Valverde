using UnityEngine;
using UnityEngine.Events;   // NUEVO para ti: aquí vive UnityEvent

// HITBOX: se pone en lo que HACE daño (una bola, un pincho, un enemigo).
public class HitBox : MonoBehaviour
{
    // Lista de cosas que pasarán cuando esta caja golpee a alguien.
    // Se rellena desde el Inspector. De momento la dejamos vacía.
    public UnityEvent onHurt;

    // La llama la HurtBox cuando la hemos golpeado.
    // Recibe a quién hemos golpeado, por si algún día hace falta saberlo.
    public void NotifyHit(HurtBox hurtBox)
    {
        // Invoke = "ejecuta todo lo que haya en la lista"
        onHurt.Invoke();
    }
}