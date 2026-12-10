using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuController : MonoBehaviour
{
    
    [SerializeField] GameObject menuPrincipal;
    [SerializeField] GameObject info1;
    [SerializeField] GameObject info2;

    void Start()
    {
        menuPrincipal.SetActive(true);
        info1.SetActive(false);
        info2.SetActive(false);
    }
    public void Jugar()
    {
        SceneManager.LoadScene("Nivel1");
    }

    public void Volver()
    {
        menuPrincipal.SetActive(true);
        info1.SetActive(false);
        info2.SetActive(false);
    }

    public void Info()
    {
        menuPrincipal.SetActive(false);
        info1.SetActive(true);
    }

    public void Siguiente()
    {
        info1.SetActive(false);
        info2.SetActive(true);

    }

    public void Anterior()
    {
        info1.SetActive(true);
        info2.SetActive(false);

    }

    public void Salir()
    {
        Application.Quit();
    }
}