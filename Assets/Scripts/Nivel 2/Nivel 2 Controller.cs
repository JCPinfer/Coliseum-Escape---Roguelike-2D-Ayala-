using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Nivel2Controller : MonoBehaviour
{
    [Header("Elementos del Mapa")]
    [SerializeField] GameObject puerta1;
    [SerializeField] GameObject puerta2;
    [SerializeField] GameObject puertaBoss;
    [SerializeField] GameObject llave1;
    [SerializeField] GameObject llave2;
    [SerializeField] GameObject llaveBoss;
    
    [Header("PuertasSFX")]
    [SerializeField] AudioClip clipPuertaAbierta;
    [SerializeField] AudioSource sourcePuertaAbierta;

    [Header("Jefe")]
    [SerializeField] GameObject jefe;
    [SerializeField] GameObject triggerJefe;
    
    [SerializeField] AudioClip clipMusicaJefe;
    [SerializeField] AudioSource sourceMusicaJefe;

    void Start()
    {
        jefe.SetActive(false);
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

        if (llaveBoss.activeSelf && PlayerTocaObjeto(llaveBoss) )
        {
            llaveBoss.SetActive(false);
            sourcePuertaAbierta.PlayOneShot(clipPuertaAbierta);
            puertaBoss.SetActive(false);
        }

        if (triggerJefe.activeSelf && PlayerTocaObjeto(triggerJefe))
        {
            triggerJefe.SetActive(false);
            
            sourceMusicaJefe.Stop();
            sourceMusicaJefe.PlayOneShot(clipMusicaJefe);
            jefe.SetActive(true);
            puertaBoss.SetActive(true);
        }

    }

    bool PlayerTocaObjeto(GameObject obj)
    {
        Collider2D col = Physics2D.OverlapCircle(obj.transform.position, 0.5f);
        return col != null && col.CompareTag("Player");
    }
}
