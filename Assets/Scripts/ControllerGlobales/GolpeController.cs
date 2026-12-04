using System.Collections.Generic;
using UnityEngine;

public class GolpeController : MonoBehaviour
{

    [SerializeField] private LayerMask objetivos;                          
    [SerializeField] private Vector2 desplazamiento = new Vector2(0.4f, 0f); 
    [SerializeField] private float radio = 0.8f;  // Tamaño del golpe.

    // Listas que reutilizamos para no crear una nueva en cada golpe.
    private readonly List<Collider2D> resultados = new List<Collider2D>();
    private readonly HashSet<VidaController> golpeados = new HashSet<VidaController>();

    public void AplicarDanio(int danio)
    {
        ContactFilter2D filtro = new ContactFilter2D(); // Reglas de la búsqueda.
        filtro.SetLayerMask(objetivos);                 // Solo estas capas.
        filtro.useTriggers = true;                      // Incluye colliders con Is Trigger.

        // Rellena "resultados" y devuelve cuántos ha encontrado.
        int cantidad = Physics2D.OverlapCircle(CentroGolpe(), radio, filtro, resultados);

        golpeados.Clear();                              // Olvidamos el golpe anterior.

        for (int i = 0; i < cantidad; i++)              // Recorremos lo encontrado.
        {
            // Busca Vida en ese objeto o en sus padres.
            VidaController vida = resultados[i].GetComponentInParent<VidaController>();

            // Add devuelve false si ya estaba: así dos colliders no cuentan como dos golpes.
            if (vida != null && golpeados.Add(vida)) vida.RecibirDanio(danio);
        }
    }

    private Vector2 CentroGolpe()
    {
        Vector2 offset = desplazamiento;                             // Copia del desplazamiento.
        if (GetComponent<SpriteRenderer>().flipX) offset.x = -offset.x; // Si mira a la izquierda, se invierte.
        return (Vector2)transform.position + offset;                 // Posición final en el mundo.
    }

    private void OnDrawGizmosSelected()        // Dibujo de ayuda en la vista Scene.
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(CentroGolpe(), radio);
    }

}