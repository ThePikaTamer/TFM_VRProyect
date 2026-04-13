using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.XR.Interaction.Toolkit;

public class AkerNavMeshMovement : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private float followSpeed = 10f; // Suavizado del movimiento
    [SerializeField] private bool lockYAxis = true;   // Interruptor para bloquear el eje Y

    private IXRSelectInteractor activeInteractor;
    private Transform hornBeingHeld;
    private Vector3 offset;
    private float initialYPosition; // Para guardar la altura inicial del suelo

    void Start()
    {
        // Guardamos la altura inicial del personaje al empezar el juego
        initialYPosition = transform.position.y;
    }

    public void OnHornGrabbed(SelectEnterEventArgs args)
    {
        activeInteractor = args.interactorObject;
        hornBeingHeld = args.interactableObject.transform;

        // El offset ahora lo calculamos ignorando la Y si queremos que sea estricto
        offset = transform.position - hornBeingHeld.position;
    }

    public void OnHornReleased(SelectExitEventArgs args)
    {
        activeInteractor = null;
        hornBeingHeld = null;
    }

    void Update()
    {
        if (activeInteractor != null && hornBeingHeld != null)
        {
            MoveCharacter();
        }
    }

    private void MoveCharacter()
    {
        // 1. Calculamos la posición deseada basada en la mano y el offset
        Vector3 targetPosition = activeInteractor.transform.position + offset;

        // 2. Si la restricción está activa, forzamos la Y a la altura inicial
        if (lockYAxis)
        {
            targetPosition.y = initialYPosition;
        }

        // 3. Aplicamos el movimiento suave
        transform.position = Vector3.Lerp(transform.position, targetPosition, Time.deltaTime * followSpeed);
    }
}
