using UnityEngine;                       

public class PocionFlotante : MonoBehaviour
{
    [SerializeField] private float amplitud = 0.1f;  
    [SerializeField] private float velocidad = 2f;    // Cuánto de rápido va y viene.

    private Vector3 posicionInicial;   // Dónde la pusiste en el nivel.
    private float fase;                // Desfase para que cada poción vaya a su aire.

    private void Start()
    {
        posicionInicial = transform.localPosition;       // Guardamos su sitio de origen.
        fase = Random.Range(0f, Mathf.PI * 2f);          // Punto de arranque al azar en la onda.
    }

    private void Update()
    {
        // Seno de (tiempo × velocidad + desfase): da un valor entre -1 y 1.
        float desplazamiento = Mathf.Sin(Time.time * velocidad + fase) * amplitud;

        // Misma posición de origen, pero con la altura movida.
        transform.localPosition = posicionInicial + new Vector3(0f, desplazamiento, 0f);
    }
}