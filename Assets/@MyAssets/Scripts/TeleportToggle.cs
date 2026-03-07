using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class TeleportToggle : MonoBehaviour
{
    [Header("Input")]
    [SerializeField] private InputActionReference teleportToggleBtn;

    [Header("Teleport Events")]
    public UnityEvent OnTeleportActivate;
    public UnityEvent OnTeleportCancel;

    #region Input Action Listeners

    private void OnEnable()
    {
        if (teleportToggleBtn != null)
        {
            teleportToggleBtn.action.performed += ActivateTeleport;
            teleportToggleBtn.action.canceled += DeactivateTeleport;
        }
    }

    private void OnDisable()
    {
        if (teleportToggleBtn != null)
        {
            teleportToggleBtn.action.performed -= ActivateTeleport;
            teleportToggleBtn.action.canceled -= DeactivateTeleport;
        }
    }

    #endregion

    private void ActivateTeleport(InputAction.CallbackContext context)
    {
        OnTeleportActivate?.Invoke();
    }

    private void DeactivateTeleport(InputAction.CallbackContext context)
    {
        // pequeño delay opcional para evitar cancelaciones bruscas
        Invoke(nameof(TurnOffTeleport), 0.1f);
    }

    private void TurnOffTeleport()
    {
        OnTeleportCancel?.Invoke();
    }
}