using System;
using UnityEngine;

public class VidaController : MonoBehaviour
{
    [SerializeField] private int vidaMaxima = 100;

    public event Action Danado;
    public event Action Muerto;
    public event Action<int, int> VidaCambiada; 

    public int VidaActual { get; private set; }
    public int VidaMaxima => vidaMaxima;
    public bool EstaMuerto => VidaActual <= 0;

    private void Awake()          
    {
        VidaActual = vidaMaxima;
    }

    public void RecibirDanio(int cantidad)
    {
        if (EstaMuerto || cantidad <= 0) return;             

        VidaActual = Mathf.Max(VidaActual - cantidad, 0);    // Resta sin bajar de 0.
        Debug.Log($"{name}: {VidaActual}/{vidaMaxima}", this); // Para verlo en la consola.
        VidaCambiada?.Invoke(VidaActual, vidaMaxima);

        if (EstaMuerto) Muerto?.Invoke();                    // ?. = avisa solo si alguien escucha. El ?. evita errores si nadie está apuntado.
        else Danado?.Invoke();
    }
}
