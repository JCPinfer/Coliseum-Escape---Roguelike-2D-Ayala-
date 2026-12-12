using System.Collections;                
using UnityEngine;                         
using UnityEngine.SceneManagement;        

public class VictoriaController : MonoBehaviour
{
    [SerializeField] private GameObject panel;                    
    [SerializeField] private VidaController vidaJefe;             
    [SerializeField] private float retrasoAparicion = 2f;        
    [SerializeField] private float espera = 10f;                  
    [SerializeField] private string escenaDestino = "MenuPrincipal";   

    [SerializeField] private AudioSource musicaPantalla;          // La canción de victoria.
    [SerializeField] private AudioSource[] musicasAParar;         // La música del nivel, para cortarla.

    private void Start()
    {
        panel.SetActive(false);                                   // Empieza oculto.
        if (vidaJefe != null) vidaJefe.Muerto += AlMorirJefe;     // Se apunta al aviso de muerte.
    }

    private void OnDestroy()
    {
        if (vidaJefe != null) vidaJefe.Muerto -= AlMorirJefe;    
    }

    private void AlMorirJefe()
    {
        StartCoroutine(MostrarVictoria());                       
    }

    private IEnumerator MostrarVictoria()
    {
        yield return new WaitForSeconds(retrasoAparicion);        // Deja ver la animación de muerte.

        panel.SetActive(true);                                    // Muestra el cartel.
        foreach (AudioSource fuente in musicasAParar) fuente.Stop();   // Corta la música del nivel.
        if (musicaPantalla != null) musicaPantalla.Play();        // Suena la canción de victoria.

        yield return new WaitForSeconds(espera);                  // Tiempo para disfrutarlo.

        SceneManager.LoadScene(escenaDestino);                    // Vuelve al menú.
    }
}