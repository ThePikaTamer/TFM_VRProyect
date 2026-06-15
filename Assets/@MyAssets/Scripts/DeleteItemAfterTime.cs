using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

[RequireComponent(typeof(XRGrabInteractable), typeof(Rigidbody))]
public class DeleteItemAfterTime : MonoBehaviour
{
    [Header("Configuración de Destrucción")]
    [Tooltip("Tiempo en segundos antes de que el objeto se destruya.")]
    public float destroyTime = 10f;

    XRGrabInteractable grabInteractable;
    float timer = 0f;

    void Awake()
    {
        grabInteractable = GetComponent<XRGrabInteractable>();
    }

    void Update()
    {
        // grabInteractable.isSelected detecta SIEMPRE si el objeto está agarrado por el jugador
        // O si está colocado dentro de un XRSocketInteractor.
        if (!grabInteractable.isSelected)
        {
            timer += Time.deltaTime;

            if (timer >= destroyTime)
            {
                DestroyObject();
            }
        }
        else
        {
            // Si el jugador lo agarra o lo mete en un socket, el temporizador se reinicia
            timer = 0f;
        }
    }

    void DestroyObject()
    {
        // Aquí puedes añadir efectos de partículas o sonido antes de destruir si lo deseas
        Destroy(gameObject);
    }
}
