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

    // El golpe normal de siempre
    public void AplicarDanio(int danio)
    {
        AplicarDanio(danio, desplazamiento, radio);      
    }

    public void AplicarDanio(int danio, Vector2 desplazamientoGolpe, float radioGolpe)
    {
        ContactFilter2D filtro = new ContactFilter2D();      // Reglas de la búsqueda.
        filtro.SetLayerMask(objetivos);                      // Solo estas capas.
        filtro.useTriggers = true;                           // Incluye colliders con Is Trigger.

        int cantidad = Physics2D.OverlapCircle(CentroGolpe(desplazamientoGolpe), radioGolpe, filtro, resultados);

        golpeados.Clear();                                   // Olvidamos el golpe anterior.

        for (int i = 0; i < cantidad; i++)
        {
            VidaController vida = resultados[i].GetComponentInParent<VidaController>();
            if (vida != null && golpeados.Add(vida)) vida.RecibirDanio(danio);
        }
    }

    // Ahora recibe el desplazamiento base que debe usar.
    private Vector2 CentroGolpe(Vector2 desplazamientoBase)
    {
        Vector2 offset = desplazamientoBase;                                  
        if (GetComponent<SpriteRenderer>().flipX) offset.x = -offset.x;       // Si mira a la izquierda, se invierte.
        return (Vector2)transform.position + offset;
    }

    private void OnDrawGizmosSelected()        // Dibujo de ayuda en la vista Scene.
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(CentroGolpe(desplazamiento), radio);
    }

}