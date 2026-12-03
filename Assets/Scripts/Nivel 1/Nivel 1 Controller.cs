using System;
using UnityEngine;

public class Nivel1Controller : MonoBehaviour
{
    [Header("Elementos del Mapa")]
    [SerializeField] GameObject puerta1;
    [SerializeField] GameObject puerta2;
    [SerializeField] GameObject llave1;
    [SerializeField] GameObject llave2;

    [Header("Salida")]
    [SerializeField] GameObject salida;

    void FixedUpdate()
    {
        
    }

    private void OlisionTrigger2D(Collision2D collision)
    {
          
    }
}
