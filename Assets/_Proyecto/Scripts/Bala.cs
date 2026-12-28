using UnityEngine;

// BALA: vuela (eso lo hace StartSpeed) y desaparece al chocar o pasado un tiempo.
// El daño no lo hace este script: lo hace su HitBox al tocar una HurtBox.
public class Bala : MonoBehaviour
{
    [SerializeField] private float lifeTime = 2f;   // segundos antes de borrarse si no choca

    private void Start()
    {
        // Destroy(objeto, segundos): lo borra dentro de X segundos.
        // Así las balas que se pierden por el aire no se acumulan para siempre.
        Destroy(gameObject, lifeTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        // Los triggers que no son enemigos (checkpoints, zona mortal...) no paran la bala.
        if (other.isTrigger && other.GetComponent<HurtBox>() == null)
        {
            return;
        }

        // Ha chocado con el suelo, una pared o un enemigo: se borra.
        // (Destroy espera al final del frame: la HurtBox del enemigo ya habrá recibido el golpe.)
        Destroy(gameObject);
    }
}