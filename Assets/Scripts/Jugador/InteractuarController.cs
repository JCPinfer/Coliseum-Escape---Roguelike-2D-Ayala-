using System.Collections.Generic;
using UnityEngine;

public class InteractuarController : MonoBehaviour
{
    [SerializeField] private LayerMask interactuables;
    [SerializeField] private Vector2 desplazamiento = new Vector2(0.4f, 0f);
    [SerializeField] private float radio = 0.6f;

    private readonly List<Collider2D> resultados = new List<Collider2D>();
    private SpriteRenderer spriteRenderer;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    public void Interactuar()
    {
        ContactFilter2D filtro = new ContactFilter2D();
        filtro.SetLayerMask(interactuables);
        filtro.useTriggers = true;

        int cantidad = Physics2D.OverlapCircle(CentroInteraccion(), radio, filtro, resultados);

        // Interactuamos solo con el más cercano, para no abrir varios cofres de golpe.
        CofreController masCercano = null;
        float mejorDistancia = float.MaxValue;

        for (int i = 0; i < cantidad; i++)
        {
            CofreController cofre = resultados[i].GetComponentInParent<CofreController>();
            if (cofre == null) continue;

            float distancia = Vector2.Distance(transform.position, cofre.transform.position);
            if (distancia < mejorDistancia)
            {
                mejorDistancia = distancia;
                masCercano = cofre;
            }
        }

        if (masCercano != null) masCercano.Abrir();
    }

    private Vector2 CentroInteraccion()
    {
        Vector2 offset = desplazamiento;
        if (spriteRenderer.flipX) offset.x = -offset.x;
        return (Vector2)transform.position + offset;
    }

    private void OnDrawGizmosSelected()
    {
        if (spriteRenderer == null) spriteRenderer = GetComponent<SpriteRenderer>();
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(CentroInteraccion(), radio);
    }
}