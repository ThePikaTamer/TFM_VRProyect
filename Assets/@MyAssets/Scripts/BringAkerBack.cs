using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BringAkerBack : MonoBehaviour
{
    [SerializeField] GameObject aker;
    [SerializeField] GameObject akerBeltz;
    [SerializeField] GameObject nightObjects;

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
        //animación para aker moverse al centro.
        //añadir a akerbeltz a los objetos de noche
        //desactivar el script tras X segundos?
    }
}
