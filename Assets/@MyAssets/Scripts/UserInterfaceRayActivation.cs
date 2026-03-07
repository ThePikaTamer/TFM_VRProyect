using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class UserInterfaceRayActivation : MonoBehaviour
{
    [SerializeField] private Transform linkedHandPosition;
    [SerializeField] private LayerMask layerToHit;
    [SerializeField] private float maxDistanceFromCanvas;

    [Header("UI Hover Events")]
    public UnityEvent onUIHoverStart;
    public UnityEvent onUIHoverEnd;

    enum CurrentInteractorState
    {
        DefaultMode,
        UIMode
    }
    private CurrentInteractorState currentInteractorState;

    private void Awake() => currentInteractorState = CurrentInteractorState.DefaultMode;

    private void FixedUpdate()
    {
        RaycastHit hit;

        if (Physics.Raycast(linkedHandPosition.position, linkedHandPosition.forward, out hit, maxDistanceFromCanvas, layerToHit))
        {
            if (currentInteractorState != CurrentInteractorState.UIMode)
            {
                onUIHoverStart.Invoke();
                currentInteractorState= CurrentInteractorState.UIMode;
            }
        }
        else
        {
            if (currentInteractorState == CurrentInteractorState.UIMode)
            {
                onUIHoverEnd.Invoke();
                currentInteractorState = CurrentInteractorState.DefaultMode;
            }
        }
    }
}
