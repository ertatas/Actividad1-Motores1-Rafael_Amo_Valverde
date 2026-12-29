using UnityEngine;

// PARPADEODANO: cuando este personaje pierde vida, su dibujo se tiñe de rojo un momento.
// Va en la raíz, junto a Life. Sirve igual para el jugador que para los enemigos.
// No es una animación: solo cambiamos un color del material por código.
[RequireComponent(typeof(Life))]   // obliga a tener Life en el mismo objeto
public class ParpadeoDano : MonoBehaviour
{
    [SerializeField] private SpriteRenderer spriteRenderer;    // el hijo con el dibujo
    [SerializeField] private Color flashColor = Color.red;     // color del golpe
    [SerializeField] private float flashDuration = 0.15f;      // segundos que dura el rojo

    private Life life;            // la vida de este personaje
    private Material material;    // el material de SU dibujo (una copia solo para él)
    private float flashTimer;     // segundos de rojo que quedan (0 = color normal)

    private void Awake()
    {
        life = GetComponent<Life>();

        // .material (no .sharedMaterial) le da a este personaje su propia copia del material.
        // Así, al ponerlo rojo, solo se pone rojo él y no todos los que usan M_SpriteIluminado.
        material = spriteRenderer.material;
    }

    private void OnEnable()
    {
        // Me apunto al evento de Life que avisa de cada cambio de vida.
        // Es un UnityEvent: con AddListener, no con +=.
        life.onLifeChanged.AddListener(OnLifeChanged);
    }

    private void OnDisable()
    {
        life.onLifeChanged.RemoveListener(OnLifeChanged);

        // Si muere en pleno rojo, que al reaparecer no siga rojo.
        flashTimer = 0f;
        material.SetColor("_Tint", Color.white);
    }

    // Life me envía tres números: vida de antes, vida de ahora y vida total.
    private void OnLifeChanged(float oldLife, float newLife, float maxLife)
    {
        // Solo si ha BAJADO (al reaparecer, Restart() también avisa, pero sube).
        if (newLife < oldLife)
        {
            flashTimer = flashDuration;
        }
    }

    // NUEVO. Para el evento On Life Depleted de los enemigos (en lugar de SetActive false):
    // primero se pone rojo y, cuando acaba el rojo, desaparece.
    // public = para que aparezca en la lista de funciones del evento en el Inspector.
    public void DieAfterFlash()
    {
        flashTimer = flashDuration;

        // Mientras se pone rojo ya está muerto: apago sus colliders para que
        // ni te haga daño ni frene más balas durante ese momento.
        foreach (Collider ownCollider in GetComponents<Collider>())
        {
            ownCollider.enabled = false;
        }

        // Invoke(nombre, segundos) = llama a esa función dentro de X segundos.
        Invoke(nameof(Deactivate), flashDuration);
    }

    // NUEVO. La llama el Invoke de arriba cuando acaba el rojo.
    private void Deactivate()
    {
        gameObject.SetActive(false);
    }

    private void Update()
    {
        if (flashTimer > 0f)
        {
            flashTimer -= Time.deltaTime;                 // descuento el tiempo de este frame
            material.SetColor("_Tint", flashColor);       // SetColor("nombre", color) cambia esa propiedad
        }
        else
        {
            material.SetColor("_Tint", Color.white);      // blanco = el dibujo con sus colores de siempre
        }
    }
}