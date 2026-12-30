using UnityEngine;
using UnityEngine.Events;

// LIFE: lleva la cuenta de la vida.
// NO decide qué pasa al morir: solo avisa. Lo que pase lo eliges en el Inspector.
public class Life : MonoBehaviour
{
    [SerializeField] private float startingLife = 1f;    // vida al empezar
    [SerializeField] private float damagePerHit = 0.3f;  // cuánto quita cada golpe

    // NUEVO. Segundos sin recibir daño después de un golpe (y al reaparecer).
    // 0 = sin invulnerabilidad (los enemigos lo dejan en 0; el jugador, en 1).
    [SerializeField] private float invulnerableTime = 0f;

    // Se dispara cuando la vida llega a 0 o menos.
    public UnityEvent onLifeDepleted;

    // Se dispara en cada cambio de vida y envía 3 números:
    // vida de antes, vida de ahora y vida total. (Servirá para la barra de vida.)
    public UnityEvent<float, float, float> onLifeChanged;

    private HurtBox[] hurtBoxes;   // [] = array: una lista de HurtBox
    private float currentLife;     // vida que queda ahora mismo
    private float invulnerableUntil;   // NUEVO: hasta qué momento (Time.time) no le afectan los golpes

    private void Awake()
    {
        // Busco TODAS las HurtBox de este objeto y de sus hijos.
        // Así un personaje puede tener varias (cabeza, cuerpo...).
        hurtBoxes = GetComponentsInChildren<HurtBox>();
        currentLife = startingLife;
    }

    private void OnEnable()
    {
        // foreach = "para cada HurtBox de la lista, haz esto"
        foreach (HurtBox hurtBox in hurtBoxes)
        {
            // Me apunto a su lista onHit: cuando la golpeen, se llamará a mi OnHit.
            // Es lo mismo que tú hiciste con el ratón, pero por código.
            hurtBox.onHit.AddListener(OnHit);
        }
    }

    private void OnDisable()
    {
        // Lo contrario: me borro de la lista. Siempre en pareja con AddListener.
        foreach (HurtBox hurtBox in hurtBoxes)
        {
            hurtBox.onHit.RemoveListener(OnHit);
        }
    }

    // Se ejecuta cada vez que golpean a cualquiera de mis HurtBox.
    private void OnHit()
    {
        // NUEVO. Si todavía es invulnerable, el golpe no cuenta.
        if (Time.time < invulnerableUntil)
        {
            return;
        }

        float oldLife = currentLife;
        currentLife -= damagePerHit;

        // NUEVO. A partir de ahora, X segundos sin recibir daño.
        invulnerableUntil = Time.time + invulnerableTime;

        onLifeChanged.Invoke(oldLife, currentLife, startingLife);

        if (currentLife <= 0f)
        {
            onLifeDepleted.Invoke();
        }
    }

    // Muerte inmediata (caer al vacío, pinchos mortales...).
    // La invulnerabilidad NO salva de esto: si caes al vacío, mueres igual.
    public void Kill()
    {
        if (currentLife <= 0f)
        {
            return;   // ya estaba muerto: no lo matamos dos veces
        }

        float oldLife = currentLife;
        currentLife = 0f;
        onLifeChanged.Invoke(oldLife, currentLife, startingLife);
        onLifeDepleted.Invoke();
    }

    // Devuelve la vida al máximo. La usa el Jugador al reaparecer.
    public void Restart()
    {
        currentLife = startingLife;

        // NUEVO. Al reaparecer, también un momento invulnerable
        // (por si reaparece al lado de un enemigo).
        invulnerableUntil = Time.time + invulnerableTime;

        onLifeChanged.Invoke(0f, currentLife, startingLife);
    }
}