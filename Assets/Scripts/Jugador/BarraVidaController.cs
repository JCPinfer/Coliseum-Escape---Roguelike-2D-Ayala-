using TMPro;                             
using UnityEngine;                      
using UnityEngine.UI;                     // Image, la imagen de la barra.

public class BarraVidaController : MonoBehaviour
{
    [SerializeField] private Image relleno;      // La imagen que se vacía.
    [SerializeField] private TMP_Text texto;     

    private VidaController vida;                 // La vida del soldado.

    private void Start()
    {
        GameObject jugador = GameObject.FindWithTag("Player");   // Busca al soldado.
        if (jugador == null) return;                             // Sin soldado, nada que hacer.

        vida = jugador.GetComponent<VidaController>();           // Coge su vida.
        if (vida == null) return;

        vida.VidaCambiada += Actualizar;                         // Se apunta al aviso.
        Actualizar(vida.VidaActual, vida.VidaMaxima);            // Pinta el valor inicial.
    }

    private void OnDestroy()
    {
        if (vida != null) vida.VidaCambiada -= Actualizar;       // Se borra al destruirse.
    }

    private void Actualizar(int actual, int maxima)
    {
        relleno.fillAmount = (float)actual / maxima;             // (float) para que no divida enteros.
        if (texto != null) texto.text = $"{actual}/{maxima}";    // Texto, si lo has puesto.
    }
}