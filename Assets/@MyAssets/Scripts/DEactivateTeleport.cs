using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DEactivateTeleport : MonoBehaviour
{
    [SerializeField] TeleportToggle teleportToggle;
    [SerializeField] GameObject UIRay;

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
            UIRay.SetActive(false);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.tag == "HandTeleport")
        {
            teleportToggle.enabled = true;
        }
    }
}
