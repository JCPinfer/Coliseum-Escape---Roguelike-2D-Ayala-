using System;
using System.Collections;
using UnityEngine;

public class SensorJugador : MonoBehaviour
{
    [Header("Detección")]
    [SerializeField] private float distanciaDeteccion = 10f;    // Aquí lo ve.
    [SerializeField] private float distanciaPerdida = 13f;      // Aquí lo pierde.

    [Header("Ataque")]
    [SerializeField] private float distanciaAtaque = 1f;
    [SerializeField] private float distanciaSalirAtaque = 1.3f;

    [Header("Rendimiento")]
    [SerializeField] private float intervalo = 0.1f;


    public event Action JugadorDetectado;
    public event Action JugadorPerdido;
    public event Action JugadorATiro;
    public event Action JugadorFueraDeTiro;

    //desde fuera se pueden leer (get), pero solo se cambian aquí (private set).
    public Transform Jugador { get; private set; }
    public bool Detectado { get; private set; }
    public bool ATiro { get; private set; }

    private Coroutine vigilancia; // para poder pararla.
    private VidaController vidaJugador;     // Para saber si el jugador sigue vivo.

    private void OnEnable()
    {
        vigilancia = StartCoroutine(Vigilar());
    }

    private void OnDisable()
    {
        if (vigilancia != null) StopCoroutine(vigilancia); 
        Detectado = false;                                 
        ATiro = false;                                     
    }

    private IEnumerator Vigilar()
    {
        WaitForSeconds pausa = new WaitForSeconds(intervalo);

        while (true)               
        {
            yield return pausa;    

            if (Jugador == null)   // Si aún no tenemos jugador, lo buscamos por su etiqueta.
            {
                GameObject objeto = GameObject.FindWithTag("Player");
                if (objeto != null)
                {
                    Jugador = objeto.transform;                  // Guardamos dónde está.
                    vidaJugador = objeto.GetComponent<VidaController>();   // Y su componente de vida.
                }
            }

            Comprobar();           // Miramos distancias y avisamos si algo cambió.
        }
    }

    private void Comprobar()
    {
        // Sin jugador, la distancia es "infinita".
        float distancia = float.PositiveInfinity;

        // Solo si tenemos jugador y no está muerto...
        if (Jugador != null && (vidaJugador == null || !vidaJugador.EstaMuerto))
        {
            // ...cambiamos el valor por la distancia real entre el enemigo y él.
            distancia = Vector2.Distance(transform.position, Jugador.position);
        }

        // condición ? A : B  ->  si ya lo veía uso el límite de salida; si no, el de entrada.
        bool detectadoAhora = distancia <= (Detectado ? distanciaPerdida : distanciaDeteccion);
        bool aTiroAhora = distancia <= (ATiro ? distanciaSalirAtaque : distanciaAtaque);

        if (detectadoAhora && !Detectado)    // Antes no lo veía y ahora sí.
        {
            Detectado = true;
            JugadorDetectado?.Invoke();      // ?. = solo avisa si hay alguien apuntado.
        }

        if (aTiroAhora != ATiro)            
        {
            ATiro = aTiroAhora;
            if (ATiro) JugadorATiro?.Invoke();
            else JugadorFueraDeTiro?.Invoke();
        }

        if (!detectadoAhora && Detectado)    // Antes lo veía y ahora no.
        {
            Detectado = false;
            JugadorPerdido?.Invoke();
        }
    }

    // Dibuja los círculos en la vista Scene al seleccionar el enemigo.
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, distanciaDeteccion);
        Gizmos.color = Color.gray;
        Gizmos.DrawWireSphere(transform.position, distanciaPerdida);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, distanciaAtaque);
    }
}
