using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeteccionTraduccion : MonoBehaviour
{
    [SerializeField] private GameObject traduccionBoton;
    [SerializeField] private GameObject traduccion;
    [SerializeField] private GameObject particulas;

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
            traduccionBoton.SetActive(true);
            traduccion.SetActive(false);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.tag == "Player")
        {
            traduccionBoton.SetActive(false);
            traduccion.SetActive(false);
            particulas.SetActive(false);
        }
    }
}
