using UnityEngine;

public class EnemigoController : MonoBehaviour
{
    private enum Estado 
    { 
        Patrulla, 
        Perseguir, 
        Ataque 
    }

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

    private Vector2 puntoInicial;       
    private float siguienteAtaque;      
    private Coroutine rutinaActual;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        sensor = GetComponent<SensorJugador>();
        puntoInicial = transform.position;
    }

    private void OnEnable()
    {
        sensor.JugadorDetectado += AlDetectar;
        sensor.JugadorPerdido += AlPerder;
        sensor.JugadorATiro += AlEstarATiro;
        sensor.JugadorFueraDeTiro += AlSalirDeTiro;

        if (sensor.ATiro) CambiarEstado(Estado.Ataque);
        else if (sensor.Detectado) CambiarEstado(Estado.Perseguir);
        else CambiarEstado(Estado.Patrulla);
    }

    private void OnDisable()
    {
        sensor.JugadorDetectado -= AlDetectar;
        sensor.JugadorPerdido -= AlPerder;
        sensor.JugadorATiro -= AlEstarATiro;
        sensor.JugadorFueraDeTiro -= AlSalirDeTiro;

        PararRutina();   
        Parar(); 
    }

    // Se ejecuta cuando el sensor avisa de que ha visto al jugador.
    private void AlDetectar()
    {                                         
        CambiarEstado(Estado.Perseguir);      // Va a por él.
    }                                         

    // Se ejecuta cuando el jugador se aleja demasiado.
    private void AlPerder()
    {
        CambiarEstado(Estado.Patrulla);       // Vuelve a pasear.
    }

    // Se ejecuta cuando el jugador está lo bastante cerca para pegarle.
    private void AlEstarATiro()
    {
        CambiarEstado(Estado.Ataque);         // Empieza a atacar.
    }

    // Se ejecuta cuando el jugador sale del alcance del golpe.
    private void AlSalirDeTiro()
    {
        CambiarEstado(Estado.Perseguir);      // Lo persigue otra vez.
    }

    private void CambiarEstado(Estado nuevoEstado)
    {
        PararRutina();
        Parar();

        switch (nuevoEstado)
        {
            case Estado.Patrulla:
                rutinaActual = StartCoroutine(Patrullar());
                break;                                       // Sale del switch.
            case Estado.Perseguir:
                rutinaActual = StartCoroutine(Perseguir());
                break;
            case Estado.Ataque:
                rutinaActual = StartCoroutine(Atacar());
                break;
        }
    }

    private void PararRutina()
    {
        if (rutinaActual != null) StopCoroutine(rutinaActual); // Detiene solo esa corrutina.
        rutinaActual = null;
    }

    private IEnumerator Patrullar()
    {
        while (true)
        {
            // Punto al azar dentro de un círculo alrededor del origen.
            Vector2 destino = puntoInicial + Random.insideUnitCircle * radioPatrulla;
            float limite = Time.time + tiempoMaximoPaseo;

            // Camina hasta llegar o hasta que se acabe el tiempo.
            while (Vector2.Distance(rb.position, destino) > 0.1f && Time.time < limite)
            {
                Mover(destino - rb.position, velocidadPatrulla);
                yield return new WaitForFixedUpdate();  
            }

            Parar();
            yield return new WaitForSeconds(esperaEnPunto);
        }
    }

    private IEnumerator Perseguir()
    {
        while (sensor.Jugador != null)   // Comprobamos que el jugador siga existiendo.
        {
            Mover((Vector2)sensor.Jugador.position - rb.position, velocidadPersecucion);
            yield return new WaitForFixedUpdate();
        }
        Parar();
    }

    private IEnumerator Atacar()
    {
        while (sensor.Jugador != null)
        {
            MirarHacia(sensor.Jugador.position.x - rb.position.x);

            if (Time.time >= siguienteAtaque)
            {
                siguienteAtaque = Time.time + tiempoEntreAtaques;
                animator.SetTrigger("ataque");  
            }

            yield return null;                   
        }
    }

    private void Mover(Vector2 direccion, float velocidad)
    {
        Vector2 unidad = direccion.normalized;   
        rb.linearVelocity = unidad * velocidad;  
        MirarHacia(unidad.x);
        animator.SetFloat("andar", 1f);         
    }

    private void Parar()
    {
        rb.linearVelocity = Vector2.zero;        
        animator.SetFloat("andar", 0f);     
    }

    private void MirarHacia(float x)
    {
        if (x > 0.01f) spriteRenderer.flipX = false;
        else if (x < -0.01f) spriteRenderer.flipX = true;
    }
}
