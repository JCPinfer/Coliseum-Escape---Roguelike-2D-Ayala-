using UnityEngine;

public class PocionController : MonoBehaviour
{
    [Header("Curación")]
    [SerializeField] private int cantidadCura = 25;
    [SerializeField] private float radioDeteccion = 0.5f;
    [SerializeField] private AudioClip sonidoCura;
    [SerializeField, Range(0f, 1f)] private float volumenCura = 0.5f;

    void FixedUpdate()
    {
        VidaController vidaJugador = BuscarJugador();
        if (vidaJugador == null) return;

        if (!vidaJugador.Curar(cantidadCura)) return;    // Vida llena: la poción se queda en el mapa.
        
        if (sonidoCura != null)
            AudioSource.PlayClipAtPoint(sonidoCura, Camera.main.transform.position, volumenCura);
        
        gameObject.SetActive(false); // Despawn completo, igual que las llaves.
    }

    // Devuelve el VidaController del jugador si lo está tocando; si no, null.
    private VidaController BuscarJugador()
    {
        Collider2D[] cols = Physics2D.OverlapCircleAll(transform.position, radioDeteccion);

        foreach (Collider2D col in cols)
        {
            if (!col.CompareTag("Player")) continue;      // Solo el jugador, ningún enemigo.

            VidaController vida = col.GetComponentInParent<VidaController>();
            if (vida != null && !vida.EstaMuerto) return vida;
        }
        return null;
    }
}