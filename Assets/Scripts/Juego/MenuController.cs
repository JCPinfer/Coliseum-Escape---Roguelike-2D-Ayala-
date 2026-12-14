using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems; 

public class MenuController : MonoBehaviour
{
    
    [SerializeField] GameObject menuPrincipal;
    [SerializeField] GameObject info1;
    [SerializeField] GameObject info2;

    [Header("Botón que se selecciona al abrir cada panel (para el mando)")]
    [SerializeField] GameObject botonInicialMenu;
    [SerializeField] GameObject botonInicialInfo1;
     [SerializeField] GameObject botonInicialInfo2;

    void Start()
    {
        menuPrincipal.SetActive(true);
        info1.SetActive(false);
        info2.SetActive(false);
        Seleccionar(botonInicialMenu);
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
        Seleccionar(botonInicialMenu);
    }

    public void Info()
    {
        menuPrincipal.SetActive(false);
        info1.SetActive(true);
        Seleccionar(botonInicialInfo1);
    }

    public void Siguiente()
    {
        info1.SetActive(false);
        info2.SetActive(true);
        Seleccionar(botonInicialInfo2);
    }

    public void Anterior()
    {
        info1.SetActive(true);
        info2.SetActive(false);
        Seleccionar(botonInicialInfo1);
    }

    public void Salir()
    {
        Application.Quit();
    }

    private void Seleccionar(GameObject boton)
    {
        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(boton);
    }
}