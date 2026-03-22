using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.XR.Interaction.Toolkit;

public class AkerNavMeshMovement : MonoBehaviour
{
    public NavMeshAgent agent;
    public XRGrabInteractable cuernoIzquierdo;
    public XRGrabInteractable cuernoDerecho;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        // Verificamos si alguno de los dos cuernos está siendo agarrado
        if (cuernoIzquierdo.isSelected || cuernoDerecho.isSelected)
        {
            // Determinamos cuál mano tiene el control (o un promedio de ambas)
            Vector3 posicionMano = cuernoIzquierdo.isSelected ?
                cuernoIzquierdo.interactorsSelecting[0].transform.position :
                cuernoDerecho.interactorsSelecting[0].transform.position;

            // Le decimos al NavMesh que se mueva hacia donde está la mano
            agent.SetDestination(posicionMano);
        }
    }
}
