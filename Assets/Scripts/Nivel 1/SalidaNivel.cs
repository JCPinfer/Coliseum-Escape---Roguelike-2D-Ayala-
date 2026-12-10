using UnityEngine;                          
using UnityEngine.InputSystem;              
using UnityEngine.SceneManagement;          

public class SalidaNivel : MonoBehaviour
{
    [SerializeField] private InputActionProperty interactuar;   
    [SerializeField] private string escenaDestino = "Nivel2";   

    private bool jugadorDentro;           

    private void OnEnable()                
    {
        interactuar.action.Enable();                    
        interactuar.action.performed += AlInteractuar;  
    }

    private void OnDisable()               
    {
        interactuar.action.performed -= AlInteractuar;  
        interactuar.action.Disable();                   
    }

    private void OnTriggerEnter2D(Collider2D other)     
    {
        if (other.CompareTag("Player")) jugadorDentro = true;    
    }

    private void OnTriggerExit2D(Collider2D other)      
    {
        if (other.CompareTag("Player")) jugadorDentro = false;
    }

    private void AlInteractuar(InputAction.CallbackContext context)   
    {
        if (!jugadorDentro) return;                     

        SceneManager.LoadScene(escenaDestino);       
    }
}