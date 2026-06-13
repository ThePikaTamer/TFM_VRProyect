using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class DEactivateTeleport : MonoBehaviour
{
    [SerializeField] TeleportToggle teleportToggle;
    [SerializeField] GameObject teleport;
    [SerializeField] XRRayInteractor interactor;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.tag== "HandTeleport")
        {
            teleportToggle.enabled = false;
            interactor.enabled = false;
            teleport.SetActive(false);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.tag == "HandTeleport")
        {
            teleportToggle.enabled = true;
            teleport.SetActive(true);
        }
    }
}
