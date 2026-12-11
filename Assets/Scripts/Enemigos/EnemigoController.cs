using System.Collections;
using UnityEngine;

public class EnemigoController : MonoBehaviour
{
    private enum Estado 
    { 
        Patrulla, 
        Perseguir, 
        Ataque,
        Herido
    }

    [Header("Movimiento")]
    [SerializeField] private float velocidadPatrulla = 1.5f;
    [SerializeField] private float velocidadPersecucion = 3f;
    [SerializeField] private float radioPatrulla = 3f;        // Zona de paseo.
    [SerializeField] private float esperaEnPunto = 1.5f;      // Descanso entre paseos.
    [SerializeField] private float tiempoMaximoPaseo = 4f;  

    [Header("Ataque")]
    [SerializeField] private int danio = 10; 
    [SerializeField] private float tiempoEntreAtaques = 1.2f;
    [SerializeField] private float duracionAtaque = 0.6f;
    [SerializeField] private float duracionHerido = 0.4f;
    [SerializeField] private float tiempoDestruir = 1.5f;     // Tiempo para ver la muerte.

    private Rigidbody2D rb;
    private Animator animator;
    private SpriteRenderer spriteRenderer;
    private Collider2D cuerpo;
    private Vector2 offsetOriginal;
    private SensorJugador sensor;

    private VidaController vida;
    private GolpeController golpe;

    private Vector2 puntoInicial;       
    private float siguienteAtaque;      
    private Coroutine rutinaActual;
    private bool ocupado;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        sensor = GetComponent<SensorJugador>();
        vida = GetComponent<VidaController>();
        golpe = GetComponent<GolpeController>();
        cuerpo = GetComponent<Collider2D>();
        puntoInicial = transform.position;
        offsetOriginal = cuerpo.offset;
    }

    private void OnEnable()
    {
        sensor.JugadorDetectado += AlCambiarSensor;
        sensor.JugadorPerdido += AlCambiarSensor;
        sensor.JugadorATiro += AlCambiarSensor;
        sensor.JugadorFueraDeTiro += AlCambiarSensor;
        vida.Danado += AlRecibirDanio;
        vida.Muerto += AlMorir;

        DecidirSegunSensor();
    }

    private void OnDisable()
    {
        sensor.JugadorDetectado -= AlCambiarSensor;
        sensor.JugadorPerdido -= AlCambiarSensor;
        sensor.JugadorATiro -= AlCambiarSensor;
        sensor.JugadorFueraDeTiro -= AlCambiarSensor;
        vida.Danado -= AlRecibirDanio;
        vida.Muerto -= AlMorir;

        PararRutina();
        Parar(); 
    }

    private void AlCambiarSensor()
    {
        if (!ocupado) DecidirSegunSensor(); 
    }

    private void DecidirSegunSensor()         // Elige estado según lo que ve el sensor.
    {
        if (sensor.ATiro) CambiarEstado(Estado.Ataque);
        else if (sensor.Detectado) CambiarEstado(Estado.Perseguir);
        else CambiarEstado(Estado.Patrulla);
    }

    private void CambiarEstado(Estado nuevoEstado)
    {
        PararRutina();                      
        Parar();
        ocupado = nuevoEstado == Estado.Herido; // Solo Herido empieza ocupado.

        switch (nuevoEstado)                  // Arranca la rutina que toca.
        {
            case Estado.Patrulla:
                rutinaActual = StartCoroutine(Patrullar());
                break;
            case Estado.Perseguir:
                rutinaActual = StartCoroutine(Perseguir());
                break;
            case Estado.Ataque:
                rutinaActual = StartCoroutine(Atacar());
                break;
            case Estado.Herido:
                rutinaActual = StartCoroutine(Aturdido());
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
                ocupado = true;                                     
                animator.SetTrigger("ataque");                      // Lanza la animación.
                yield return new WaitForSeconds(duracionAtaque);    // Espera a que termine.
                ocupado = false;

                if (!sensor.ATiro)            // Si el jugador se fue mientras tanto...
                {
                    DecidirSegunSensor();     // ...cambia de estado ahora.
                    yield break;              // Y esta corrutina termina.
                }
            }

            yield return null;                // Siguiente fotograma.
        }
    }

    public void EventoGolpe()
    {
        if (!enabled) return;                 // Si está muerto o desactivado, no pega.
        golpe.AplicarDanio(danio);
    }

    private void AlRecibirDanio()
    {
        animator.ResetTrigger("ataque");      // Borra un ataque pendiente.
        animator.SetTrigger("hurt");          // Animación de dolor.
        CambiarEstado(Estado.Herido);
    }

    private IEnumerator Aturdido()
    {
        yield return new WaitForSeconds(duracionHerido); // Aguanta el golpe.
        DecidirSegunSensor();                            // Vuelve a decidir.
    }

    private void AlMorir()
    {
        enabled = false;                      
        sensor.enabled = false;       

        // Apaga todos sus colliders para que no reciba más golpes.
        foreach (Collider2D col in GetComponentsInChildren<Collider2D>()) col.enabled = false;

        rb.simulated = false;                 
        animator.ResetTrigger("ataque");
        animator.ResetTrigger("hurt");
        animator.SetTrigger("death");        
        Destroy(gameObject, tiempoDestruir);  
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
    if (x > 0.01f) Orientar(false);          // Mira a la derecha.
    else if (x < -0.01f) Orientar(true);     // Mira a la izquierda.
}

    private void Orientar(bool izquierda)
{
    spriteRenderer.flipX = izquierda;        // Voltea el dibujo.

    Vector2 offset = offsetOriginal;         // Copia del desplazamiento original.
    if (izquierda) offset.x = -offset.x;     // Si mira a la izquierda, se invierte en X.
    cuerpo.offset = offset;                  // Aplica el desplazamiento al collider.
}
}
