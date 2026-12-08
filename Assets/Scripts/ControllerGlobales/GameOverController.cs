using System.Collections;                  
using UnityEngine;                         
using UnityEngine.SceneManagement;    

public class GameOverController : MonoBehaviour
{
    [SerializeField] private GameObject panel;        
    [SerializeField] private float espera = 3f;  

    private VidaController vidaJugador;          

    private void Start()
    {
        panel.SetActive(false);                     

        GameObject jugador = GameObject.FindWithTag("Player"); 
        if (jugador == null) return;                  

        vidaJugador = jugador.GetComponent<VidaController>();   
        if (vidaJugador != null) vidaJugador.Muerto += AlMorirJugador; // Se apunta al aviso.
    }

    private void OnDestroy()                          // Al destruirse (por ejemplo, al recargar).
    {
        if (vidaJugador != null) vidaJugador.Muerto -= AlMorirJugador; // Se borra del aviso.
    }

    private void AlMorirJugador()
    {
        StartCoroutine(Reiniciar());                  // Arranca la cuenta atrás.
    }

    private IEnumerator Reiniciar()
    {
        panel.SetActive(true);                        // Muestra el cartel.
        yield return new WaitForSeconds(espera);      // Espera 3 s sin congelar el juego.

        // Vuelve a cargar la escena en la que estamos, sea Nivel1 o Nivel2.
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}