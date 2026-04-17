using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LamiaStaticEfect : MonoBehaviour
{
    [Header("Referencias")]
    public Transform jugador;
    public MeshRenderer planoEstatica; // El Quad pegado a la cámara
    public MeshRenderer planoOscurecimiento; // Otro Quad negro con transparencia

    [Header("Distancias")]
    public float radioAdvertencia = 10f; // Empieza la estática
    public float radioPeligro = 4f;      // Empieza a oscurecerse
    public float radioMuerte = 1.5f;     // Te echa al lobby
    
    [Header("Teletransporte")]
    public Transform puntoDeInicio;

    void Start()
    {
        // Forzamos que empiecen totalmente invisibles
        ActualizarOpacidad(planoEstatica, 0f);
        ActualizarOpacidad(planoOscurecimiento, 0f);
    }

    void Update()
    {
        float distancia = Vector3.Distance(jugador.position, transform.position);

        // 1. Lógica de Estática
        float intensidadEstatica = 1.0f - Mathf.Clamp01((distancia - radioPeligro) / (radioAdvertencia - radioPeligro));
        ActualizarOpacidad(planoEstatica, intensidadEstatica * 0.4f);
        // Mover la textura para que "vibre"
        planoEstatica.material.mainTextureOffset = new Vector2(Random.value, Random.value);

        // 2. Lógica de Oscurecimiento (Fade to Black)
        if (distancia < radioPeligro)
        {
            float intensidadOscuro = 1.0f - Mathf.Clamp01((distancia - radioMuerte) / (radioPeligro - radioMuerte));
            ActualizarOpacidad(planoOscurecimiento, intensidadOscuro);
        }
        else
        {
            ActualizarOpacidad(planoOscurecimiento, 0);
        }

        // 3. Condición de derrota
        if (distancia <= radioMuerte)
        {
            //SceneManager.LoadScene("TestScene");
            TeletransportarAlInicio();
        }
    }

    void ActualizarOpacidad(MeshRenderer renderer, float alpha)
    {
        // Usamos "_Color" explícitamente para evitar errores de compatibilidad
        if (renderer.material.HasProperty("_Color"))
        {
            Color c = renderer.material.GetColor("_Color");
            c.a = alpha;
            renderer.material.SetColor("_Color", c);
        }
    }

    void TeletransportarAlInicio()
    {
        // Movemos el objeto padre del jugador (el XR Origin o VR Rig)
        // Usamos la posición y rotación del punto de inicio que definas
        jugador.position = puntoDeInicio.position;
        jugador.rotation = puntoDeInicio.rotation;

        // Opcional: Si usas CharacterController en tu VR Rig, a veces hay que desactivarlo un milisegundo
        // antes de moverlo para que no anule el movimiento:
        // var controller = jugador.GetComponent<CharacterController>();
        // if(controller) controller.enabled = false;
        // jugador.position = puntoDeInicio.position;
        // if(controller) controller.enabled = true;

        // Limpiamos los efectos visuales al instante para que no parpadeen al aparecer en el inicio
        ActualizarOpacidad(planoEstatica, 0f);
        ActualizarOpacidad(planoOscurecimiento, 0f);
    }
}
