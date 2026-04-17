using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EfectoStaticProximidad : MonoBehaviour
{
    public Transform jugador;
    public Transform objetoMaldito; //cambia a lamia
    public float distanciaActivacion = 5f;
    private MeshRenderer meshRenderer;

    void Start()
    {
        meshRenderer = GetComponent<MeshRenderer>();
    }

    void Update()
    {
        float distancia = Vector3.Distance(jugador.position, objetoMaldito.position);

        // Calculamos la opacidad (0 a 1) basándonos en la cercanía
        float intensidad = 1.0f - Mathf.Clamp01(distancia / distanciaActivacion);

        // Aplicamos la opacidad al color del material
        Color c = meshRenderer.material.color;
        c.a = intensidad * 0.3f; // 0.3f para que no llegue a ser opaco del todo
        meshRenderer.material.color = c;

        // Efecto de parpadeo/movimiento de la estática
        meshRenderer.material.mainTextureOffset = new Vector2(Random.value, Random.value);
    }
}
