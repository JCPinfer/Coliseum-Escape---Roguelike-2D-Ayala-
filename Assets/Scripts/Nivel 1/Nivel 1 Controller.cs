using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Nivel1Controller : MonoBehaviour
{
    [Header("Elementos del Mapa")]
    [SerializeField] GameObject puerta1;
    [SerializeField] GameObject puerta2;
    [SerializeField] GameObject llave1;
    [SerializeField] GameObject llave2;
    
    Collider2D colLlave1;
    Collider2D colLlave2;

    [Header("Salida")]
    [SerializeField] GameObject salida;
    [Header("PuertasSFX")]
    [SerializeField] AudioClip clipPuertaAbierta;
    [SerializeField] AudioSource sourcePuertaAbierta;

    void Awake()
    {
        colLlave1 = llave1.GetComponent<Collider2D>();
        colLlave2 = llave2.GetComponent<Collider2D>();
    }

    void FixedUpdate()
    {
        if (llave1.activeSelf && PlayerTocaObjeto(llave1) )
        {
            llave1.SetActive(false);
            sourcePuertaAbierta.PlayOneShot(clipPuertaAbierta);
            puerta1.SetActive(false);
        }

        if (llave2.activeSelf && PlayerTocaObjeto(llave2) )
        {
            llave2.SetActive(false);
            sourcePuertaAbierta.PlayOneShot(clipPuertaAbierta);
            puerta2.SetActive(false);
        }

        if (PlayerTocaObjeto(salida))
        {
            SceneManager.LoadScene("Nivel2");
        }


    }

    bool PlayerTocaObjeto(GameObject obj)
    {
        Collider2D col = Physics2D.OverlapCircle(obj.transform.position, 0.5f);
        return col != null && col.CompareTag("Player");
    }
}
