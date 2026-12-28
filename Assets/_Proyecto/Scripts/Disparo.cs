using UnityEngine;
using UnityEngine.InputSystem;

// DISPARO: al pulsar la acción Attack, crea una bala en la punta del arma.
// Va en el Jugador, junto a su script Jugador (cada script, una tarea).
public class Disparo : MonoBehaviour
{
    [SerializeField] private InputActionReference attack;   // arrastrar aquí Player/Attack
    [SerializeField] private GameObject bulletPrefab;       // el prefab de la bala
    [SerializeField] private Transform firePoint;           // punto en la punta del arma (hijo de Visuals)
    [SerializeField] private float fireRate = 0.3f;         // segundos mínimos entre disparo y disparo

    private float nextShotTime;   // a partir de qué momento se puede volver a disparar

    private void OnEnable()
    {
        attack.action.Enable();
        attack.action.started += OnAttack;
    }

    private void OnDisable()
    {
        attack.action.started -= OnAttack;
        attack.action.Disable();
    }

    private void OnAttack(InputAction.CallbackContext context)
    {
        // Time.time = segundos desde que empezó el juego. Si aún no toca, no dispara.
        if (Time.time < nextShotTime)
        {
            return;
        }
        nextShotTime = Time.time + fireRate;

        // ¿Hacia dónde mira el soldado? El punto de disparo está delante de él:
        // si está a su derecha, mira a la derecha (+1); si está a su izquierda, a la izquierda (-1).
        float side = Mathf.Sign(firePoint.position.x - transform.position.x);

        // Quaternion.LookRotation(dirección) = un giro cuyo "frente" (eje Z) apunta hacia esa dirección.
        // StartSpeed lanza la bala hacia su frente, así que saldrá hacia donde mira el soldado.
        Quaternion rotation = Quaternion.LookRotation(new Vector3(side, 0f, 0f));

        // Instantiate = crear una copia del prefab en esa posición y con ese giro.
        Instantiate(bulletPrefab, firePoint.position, rotation);
    }
}