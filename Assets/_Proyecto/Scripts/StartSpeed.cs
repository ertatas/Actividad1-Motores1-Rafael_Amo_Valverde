using UnityEngine;

// STARTSPEED: al aparecer, el objeto sale disparado hacia SU frente (su eje Z, la flecha azul).
// Sirve para balas, misiles, proyectiles...
[RequireComponent(typeof(Rigidbody))]   // obliga a tener Rigidbody
public class StartSpeed : MonoBehaviour
{
    // Velocidad en metros por segundo, contada desde el objeto ("local"):
    // (0, 0, 10) = 10 m/s hacia donde mira el objeto.
    [SerializeField] private Vector3 localSpeedToSet = Vector3.forward * 10f;

    private void Start()
    {
        // TransformDirection: convierte "mi frente" en una dirección del mundo.
        // Si el objeto está girado 90°, su frente ya no es el Z del mundo.
        Vector3 worldSpeed = transform.TransformDirection(localSpeedToSet);

        // linearVelocity = velocidad del Rigidbody. Se la ponemos de golpe.
        // La masa NO importa: sale a esa velocidad pese lo que pese.
        GetComponent<Rigidbody>().linearVelocity = worldSpeed;

        // Otra forma que hace lo mismo (la del profesor, línea 9 de su captura):
        // GetComponent<Rigidbody>().AddForce(worldSpeed, ForceMode.VelocityChange);
    }
}