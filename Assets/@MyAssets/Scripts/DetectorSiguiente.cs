using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DetectorSiguiente : MonoBehaviour
{
    public ProgressionManager progression;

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
        if(other.tag=="Player")
        {
            progression.estadoActual = 2;

            this.gameObject.SetActive(false);
        }
    }
}
