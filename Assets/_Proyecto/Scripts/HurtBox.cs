using System.Collections.Generic;   // NUEVO: aquí vive List (una lista que crece y encoge)
using UnityEngine;
using UnityEngine.Events;

// HURTBOX: se pone en lo que RECIBE daño (el jugador, una caja, un enemigo).
public class HurtBox : MonoBehaviour
{
    // Lista de cosas que pasarán cuando nos golpeen.
    // Se rellena desde el Inspector.
    public UnityEvent onHit;

    // NUEVO. true = sigue recibiendo golpes MIENTRAS toque algo que hace daño (para el jugador:
    // si un zombi se le pega, le sigue quitando vida; la invulnerabilidad de Life marca el ritmo).
    // false = solo recibe el golpe al entrar en contacto (los enemigos: cada bala, un golpe).
    [SerializeField] private bool hitWhileTouching = false;

    // NUEVO. Los colliders con HitBox que estoy tocando ahora mismo.
    // List<Collider> = una lista de Colliders. new List<Collider>() = empieza vacía.
    private List<Collider> touching = new List<Collider>();

    // Unity la llama sola cuando chocamos con algo sólido.
    private void OnCollisionEnter(Collision collision)
    {
        CheckHit(collision.collider);
    }

    // Unity la llama sola cuando algo atraviesa un collider con Is Trigger.
    private void OnTriggerEnter(Collider otherCollider)
    {
        CheckHit(otherCollider);

        // NUEVO. Si hace daño, lo apunto en la lista de "lo que estoy tocando".
        if (hitWhileTouching && otherCollider.GetComponent<HitBox>() != null && !touching.Contains(otherCollider))
        {
            touching.Add(otherCollider);
        }
    }

    // NUEVO. Unity la llama cuando algo deja de tocarnos: lo borro de la lista.
    private void OnTriggerExit(Collider otherCollider)
    {
        touching.Remove(otherCollider);
    }

    // NUEVO. En cada frame, vuelvo a recibir el golpe de todo lo que siga tocando.
    // (Life ignora los golpes mientras dura la invulnerabilidad: en la práctica, uno por segundo.)
    private void Update()
    {
        if (!hitWhileTouching)
        {
            return;
        }

        // Recorro la lista de atrás hacia delante porque puedo borrar elementos por el camino.
        // touching.Count = cuántos hay; touching[i] = el que está en la posición i.
        for (int i = touching.Count - 1; i >= 0; i--)
        {
            Collider other = touching[i];

            // Si ya no existe (bola destruida), está apagado (zombi muerto) o su collider
            // está desactivado (zombi poniéndose rojo al morir), ya no me hace daño.
            // (Unity no avisa con OnTriggerExit en esos casos: por eso lo compruebo yo.)
            if (other == null || !other.enabled || !other.gameObject.activeInHierarchy)
            {
                touching.RemoveAt(i);
                continue;   // continue = salta al siguiente de la lista
            }

            CheckHit(other);
        }
    }

    // NUEVO. Al desactivarme (el jugador muere), olvido lo que tocaba.
    private void OnDisable()
    {
        touching.Clear();
    }

    // Las de arriba acaban aquí, para no escribir lo mismo varias veces.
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