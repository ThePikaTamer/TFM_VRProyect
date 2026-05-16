using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ProgressionManager : MonoBehaviour
{
    public static ProgressionManager Instance;
    public int estadoActual = 0; // Cambia esto según avanza el juego

    void Awake() { Instance = this; }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void setEstadoActual(int num)
    {
        estadoActual = num;
    }
}
