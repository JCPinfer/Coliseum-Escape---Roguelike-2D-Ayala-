using UnityEngine;

public class EnemigoController : MonoBehaviour
{
    [Header("Movimiento")]
    [SerializeField] private float velocidadPatrulla = 1.5f;
    [SerializeField] private float velocidadPersecucion = 3f;
    [SerializeField] private float radioPatrulla = 3f;        // Zona de paseo.
    [SerializeField] private float esperaEnPunto = 1.5f;      // Descanso entre paseos.
    [SerializeField] private float tiempoMaximoPaseo = 4f;  

    [Header("Ataque")]
    [SerializeField] private float tiempoEntreAtaques = 1.2f;

    private Rigidbody2D rb;
    private Animator animator;
    private SpriteRenderer spriteRenderer;
    private SensorJugador sensor;

    void Start()
    {
        
    }

    void Update()
    {
        
    }
}
