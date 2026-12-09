using System.Collections;               
using TMPro;                            
using UnityEngine;                    

public class EfectoMaquinaEscribir : MonoBehaviour
{
    [SerializeField] private float retraso = 0f;             
    [SerializeField] private float segundosPorLetra = 0.06f;  // Pausa entre letra y letra.

    private TMP_Text texto;             // El componente de texto.

    private void Awake()
    {
        texto = GetComponent<TMP_Text>();   // Lo guardamos una vez.
    }

    // OnEnable: se llama cada vez que el objeto se activa (cuando sale el panel).
    private void OnEnable()
    {
        StartCoroutine(Escribir());
    }

    private IEnumerator Escribir()
    {
        texto.ForceMeshUpdate();                   
        int total = texto.textInfo.characterCount;  // Cuántas letras tiene.
        texto.maxVisibleCharacters = 0;             // Empieza sin mostrar ninguna.

        yield return new WaitForSeconds(retraso);   

        WaitForSeconds pausa = new WaitForSeconds(segundosPorLetra); // Se crea una vez y se reutiliza.

        for (int i = 1; i <= total; i++)            // Va letra a letra.
        {
            texto.maxVisibleCharacters = i;         // Muestra las primeras i letras.
            yield return pausa;                     // Espera un poquito.
        }
    }
}