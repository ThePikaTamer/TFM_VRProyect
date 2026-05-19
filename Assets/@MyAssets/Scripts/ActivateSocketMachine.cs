using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class ActivateSocketMachine : MonoBehaviour
{
    [SerializeField] GameObject redLight;
    [SerializeField] GameObject greenLight;
    [SerializeField] GameObject oldSocket;
    [SerializeField] GameObject correctSocket;
    [SerializeField] DayNightMachineActivate dayNightMachine;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void ActivarSocket(SelectEnterEventArgs args)
    {
        redLight.SetActive(false);
        greenLight.SetActive(true);
        oldSocket.SetActive(false);
        dayNightMachine.AddAnoterItem();


        IXRInteractable objetoInteractuable = args.interactableObject;

        if (objetoInteractuable != null)
        {
            // Desactivamos el Collider para que no se pueda volver a tocar
            Collider objetoCollider = objetoInteractuable.transform.GetComponent<Collider>();
            if (objetoCollider != null)
            {
                objetoCollider.enabled = false;
            }

            // Opcional pero MUY recomendado: Desactivar el componente de agarre 
            // (XRGrabInteractable) para que la mano del jugador no intente interactuar con él.
            if (objetoInteractuable.transform.TryGetComponent<XRGrabInteractable>(out XRGrabInteractable grab))
            {
                grab.enabled = false;
            }
        }
    }
}
