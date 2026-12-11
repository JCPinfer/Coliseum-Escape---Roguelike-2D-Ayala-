using System.Collections;
using UnityEngine;

public class CofreController : MonoBehaviour
{
    [SerializeField] private GameObject pocion;               // Prefab de la poción.
    [SerializeField] private float duracionApertura = 0.6f;   // Igual que el clip de abrir.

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
        yield return new WaitForSeconds(duracionApertura);

        Instantiate(pocion, transform.position, Quaternion.identity);
        Destroy(gameObject);
    }
}