using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class JugadorController : MonoBehaviour
{
    #region Variables Serializadas
    [SerializeField] private InputActionProperty moveAction;
    [SerializeField] private InputActionProperty ataqueBasico1;
    [SerializeField] private InputActionProperty ataqueBasico2;
    [SerializeField] private InputActionProperty interactuarAction;
    [SerializeField] private float velocidad = 5f;
    [SerializeField] private int danioAtaque1 = 10;
    [SerializeField] private int danioAtaque2 = 20;
    [SerializeField] private float duracionAtaque1 = 0.5f;   // Igual que el clip Attack01.
    [SerializeField] private float duracionAtaque2 = 0.7f;   // Igual que el clip Attack02.
    [SerializeField] private float duracionHerido = 0.3f;    // Igual que el clip Hurt.
    [SerializeField] private float velocidadParpadeo = 0.1f;

    [Header("Ataque 2 (golpe al suelo)")]
    [SerializeField] private Vector2 desplazamientoAtaque2 = Vector2.zero;   // Centro del golpe: 0 = encima del soldado.
    [SerializeField] private float radioAtaque2 = 1.6f;                      // Tamaño del golpe.
    [SerializeField] private float cooldownAtaque2 = 3f;                     // Segundos hasta poder repetirlo.

    //Animaciones ataque 2
    [SerializeField] private GameObject efectoAtaque2;   // Prefab con SpriteRenderer + Animator.
    [SerializeField] private float duracionEfectoAtaque2 = 0.7f;   // Igual que el clip del efecto.

    [Header("Sonidos")]
    [SerializeField] private AudioClip sonidoAtaque1;   
    [SerializeField] private AudioClip sonidoAtaque2;
    public event System.Action<float> Ataque2Usado;

    #endregion

    #region Variables
    private Vector2 movimiento;          // Lo que pide el mando o teclado.
    private Rigidbody2D rb;
    private Animator animator;
    private SpriteRenderer spriteRenderer;
    private VidaController vida;
    private GolpeController golpe;
    private Coroutine bloqueo;           // Corrutina que mantiene ocupado al jugador.
    private bool ocupado;                // True mientras ataca o está herido.
    private int danioActual;             // Daño del ataque en curso.

    private InteractuarController interactuar;
    private Coroutine parpadeo; 

    private float siguienteAtaque2;      // Momento en que podrá volver a usarlo.
    private bool ataque2Activo;          // True si el golpe en curso es el 2.
    private AudioSource audioSource;
    #endregion

    private void Awake()                 // Guardamos referencias.
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        vida = GetComponent<VidaController>();
        golpe = GetComponent<GolpeController>();
        audioSource = GetComponent<AudioSource>();
        interactuar = GetComponent<InteractuarController>();
    }

    private void OnEnable()              // Activa controles y se apunta a eventos.
    {
        moveAction.action.Enable();
        ataqueBasico1.action.Enable();
        ataqueBasico2.action.Enable();
        interactuarAction.action.Enable();

        moveAction.action.performed += AlMover;   // La dirección cambia.
        moveAction.action.canceled += AlMover;    // Se sueltan los controles.
        ataqueBasico1.action.performed += AtacarBasico1;
        ataqueBasico2.action.performed += AtacarBasico2;
        vida.Danado += AlRecibirDanio;
        vida.Muerto += AlMorir;
        interactuarAction.action.performed += Interactuar;
    }

    private void OnDisable()             // Lo contrario de OnEnable.
    {
        moveAction.action.performed -= AlMover;
        moveAction.action.canceled -= AlMover;
        ataqueBasico1.action.performed -= AtacarBasico1;
        ataqueBasico2.action.performed -= AtacarBasico2;
        vida.Danado -= AlRecibirDanio;
        vida.Muerto -= AlMorir;
        interactuarAction.action.performed -= Interactuar;

        moveAction.action.Disable();
        ataqueBasico1.action.Disable();
        ataqueBasico2.action.Disable();
        interactuarAction.action.Disable();

        StopAllCoroutines();             // Cancela bloqueos pendientes.
        RestaurarSprite();   
        ocupado = false;
        movimiento = Vector2.zero;
        rb.linearVelocity = Vector2.zero;
    }

    // context trae el valor de la acción. ClampMagnitude limita la longitud a 1 como máximo.
    private void AlMover(InputAction.CallbackContext context)
    {
        movimiento = Vector2.ClampMagnitude(context.ReadValue<Vector2>(), 1f);
    }

    private void FixedUpdate()           // Al ritmo de la física.
    {
        Vector2 actual = ocupado ? Vector2.zero : movimiento;  // Ocupado = no camina.
        rb.linearVelocity = actual * velocidad;
        Andar(actual);
    }

    private void Andar(Vector2 move)     // Sprite y animación de caminar.
    {
        if (move.x > 0.01f) spriteRenderer.flipX = false;
        else if (move.x < -0.01f) spriteRenderer.flipX = true;
        animator.SetFloat("andar", move.magnitude);
    }

    private void AtacarBasico1(InputAction.CallbackContext context)
    {
        Atacar("ataque1", danioAtaque1, duracionAtaque1, false, sonidoAtaque1);     // false = no es el ataque 2.
    }

    private void AtacarBasico2(InputAction.CallbackContext context)
    {
        if (Time.time < siguienteAtaque2) return;                    

        // Atacar devuelve true solo si el ataque ha empezado de verdad.
        if (Atacar("ataque2", danioAtaque2, duracionAtaque2, true, sonidoAtaque2))
            siguienteAtaque2 = Time.time + cooldownAtaque2;        
            Ataque2Usado?.Invoke(cooldownAtaque2);   
    }

    private void Interactuar(InputAction.CallbackContext context)
    {
        Debug.Log("Interactuaste");

        if (ocupado) return;                 // No interactúa mientras ataca o está herido.
        interactuar.Interactuar();
    }

    private bool Atacar(string parametro, int danio, float duracion, bool esAtaque2, AudioClip sonido)
    {
        if (ocupado) return false;             

        danioActual = danio;                   
        ataque2Activo = esAtaque2;              
        animator.SetTrigger(parametro); 
        if (sonido != null) audioSource.PlayOneShot(sonido);          
        bloqueo = StartCoroutine(Bloquear(duracion));
        return true;                            
    }

    // Lo llaman los Animation Events de Attack01 y Attack02.
    public void EventoGolpe()
    {
        if (!enabled) return;

        if (ataque2Activo)
        {
            golpe.AplicarDanio(danioActual, desplazamientoAtaque2, radioAtaque2);
            LanzarEfectoAtaque2();
        }
        else golpe.AplicarDanio(danioActual);
    }
    private void LanzarEfectoAtaque2()
    {
        if (efectoAtaque2 == null) return;

        bool mirandoIzquierda = spriteRenderer.flipX;
        Vector2 desplazamiento = ObtenerDesplazamientoAtaque2();

        Vector3 posicion = transform.position + (Vector3)desplazamiento;
        GameObject efecto = Instantiate(efectoAtaque2, posicion, Quaternion.identity);

        SpriteRenderer efectoSprite = efecto.GetComponent<SpriteRenderer>();
        if (efectoSprite != null) efectoSprite.flipX = mirandoIzquierda;   // Voltea el efecto.

        Destroy(efecto, duracionEfectoAtaque2);
    }

    // Devuelve el desplazamiento del golpe invertido en X si el jugador mira a la izquierda.
    private Vector2 ObtenerDesplazamientoAtaque2()
    {
        Vector2 desplazamiento = desplazamientoAtaque2;
        if (spriteRenderer.flipX) desplazamiento.x = -desplazamiento.x;
        return desplazamiento;
    }

    private IEnumerator Bloquear(float duracion)
    {
        ocupado = true;
        yield return new WaitForSeconds(duracion); // Espera sin congelar el juego.
        ocupado = false;
    }

    private void AlRecibirDanio()
    {
        if (bloqueo != null) StopCoroutine(bloqueo);  // El golpe recibido corta lo anterior.
        animator.ResetTrigger("ataque1");
        animator.ResetTrigger("ataque2");
        animator.SetTrigger("hurt");
        bloqueo = StartCoroutine(Bloquear(duracionHerido));
        if (parpadeo != null) StopCoroutine(parpadeo); 
        parpadeo = StartCoroutine(Parpadear(vida.DuracionInvulnerabilidad));
    }

    private IEnumerator Parpadear(float duracion)
    {
        float fin = Time.time + duracion;                     
        WaitForSeconds pausa = new WaitForSeconds(velocidadParpadeo);  
        bool transparente = false;                              // Empieza visible.

        while (Time.time < fin)                                 
        {
            transparente = !transparente;                       
            Color color = spriteRenderer.color;                
            color.a = transparente ? 0.3f : 1f;                 
            spriteRenderer.color = color;                       
            yield return pausa;                                
        }

        RestaurarSprite();                                      
    }

    private void RestaurarSprite()
    {
        Color color = spriteRenderer.color;
        color.a = 1f;                                           
        spriteRenderer.color = color;
    }

    private void AlMorir()
    {
        enabled = false;                        // Llama a OnDisable: sin controles.
        rb.simulated = false;                   // Fuera de la física.
        animator.ResetTrigger("ataque1");
        animator.ResetTrigger("ataque2");
        animator.ResetTrigger("hurt");
        animator.SetTrigger("death");           // No destruimos al jugador: se queda caído.
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.magenta;                                          
        Gizmos.DrawWireSphere(transform.position + (Vector3)desplazamientoAtaque2, radioAtaque2);
    }
}
