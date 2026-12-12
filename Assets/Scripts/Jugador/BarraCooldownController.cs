using System.Collections;                  // IEnumerator, para la corrutina.
using UnityEngine;                         // Clases básicas de Unity.
using UnityEngine.UI;                      // Image, la imagen de la barra.

public class BarraCooldownController : MonoBehaviour
{
    [SerializeField] private Image relleno;              // La imagen que se llena (tipo Filled).

    private JugadorController jugador;                   // El jugador, para escuchar su aviso.
    private Coroutine llenado;                           // La corrutina en marcha, para poder pararla.

    private void Start()
    {
        jugador = GameObject.FindWithTag("Player").GetComponent<JugadorController>();   // Busca al soldado por tag.
        relleno.fillAmount = 1f;                         // Empieza llena: el ataque está disponible.
        jugador.Ataque2Usado += IniciarCooldown;         // Se apunta al aviso.
    }

    private void OnDestroy()
    {
        if (jugador != null) jugador.Ataque2Usado -= IniciarCooldown;   // Se borra al destruirse la barra.
    }

    private void IniciarCooldown(float duracion)
    {
        if (llenado != null) StopCoroutine(llenado);     // Si había un llenado en marcha, lo corta.
        llenado = StartCoroutine(Llenar(duracion));      // Arranca uno nuevo y guarda la referencia.
    }

    private IEnumerator Llenar(float duracion)
    {
        float transcurrido = 0f;                         // Segundos que han pasado desde el ataque.
        relleno.fillAmount = 0f;                         // La barra se vacía al instante.

        while (transcurrido < duracion)                  // Mientras no haya pasado el cooldown...
        {
            transcurrido += Time.deltaTime;              // Suma lo que duró este frame.
            relleno.fillAmount = transcurrido / duracion;   // Proporción 0..1 (mitad del tiempo = media barra).
            yield return null;                           // Espera al siguiente frame.
        }

        relleno.fillAmount = 1f;                         // Asegura que termina exactamente llena.
        llenado = null;                                  // Ya no hay corrutina en marcha.
    }
}