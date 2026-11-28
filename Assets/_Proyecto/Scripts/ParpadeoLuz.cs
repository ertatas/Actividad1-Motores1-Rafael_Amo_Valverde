// Luz que parpadea como el fuego: su intensidad cambia sola en cada frame.
using UnityEngine;

[RequireComponent(typeof(Light))]
public class ParpadeoLuz : MonoBehaviour
{
    [Header("Intensidad")]
    [SerializeField] private float intensidadMinima = 2f;   // la luz nunca baja de aquí
    [SerializeField] private float intensidadMaxima = 3.5f; // ni sube de aquí

    [Header("Ritmo")]
    [SerializeField] private float velocidad = 3f;          // más alto = parpadea más rápido

    private Light luz;      // el componente Light de este mismo objeto
    private float semilla;  // número al azar para que cada hoguera parpadee distinta

    private void Awake()
    {
        luz = GetComponent<Light>();
        semilla = Random.Range(0f, 100f);
    }

    private void Update()
    {
        // PerlinNoise da un valor suave entre 0 y 1 que va cambiando con el tiempo
        float ruido = Mathf.PerlinNoise(semilla, Time.time * velocidad);
        luz.intensity = Mathf.Lerp(intensidadMinima, intensidadMaxima, ruido);
    }
}