using System.Collections;
using UnityEngine;

public class CofreController : MonoBehaviour
{
    [SerializeField] private GameObject pocion;               // Prefab de la poción.
    [SerializeField] private float duracionApertura = 0.6f;   // Igual que el clip de abrir.
    [SerializeField] private AudioClip sonidoApertura;
    [SerializeField, Range(0f, 1f)] private float volumenApertura = 0.8f;

    private Animator animator;
    private bool abierto;

    private void Awake()
    {
        animator = GetComponent<Animator>();
    }

    public void Abrir()
    {
        if (abierto) return;                  // Evita abrirlo dos veces.
        abierto = true;
        StartCoroutine(SecuenciaApertura());
    }

    private IEnumerator SecuenciaApertura()
    {
        animator.SetTrigger("abrir");
        if (sonidoApertura != null)
            AudioSource.PlayClipAtPoint(sonidoApertura, Camera.main.transform.position, volumenApertura);
        yield return new WaitForSeconds(duracionApertura);

        Instantiate(pocion, transform.position, Quaternion.identity);
        Destroy(gameObject);
    }
}