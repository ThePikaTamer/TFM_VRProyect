using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class BringAkerBack : MonoBehaviour
{
    [SerializeField] GameObject aker;
    [SerializeField] GameObject rebañoNocheBien;
    [SerializeField] GameObject rebañoNocheMal;
    [SerializeField] Transform posicionAker;
    [SerializeField] GameObject pinturaAker;
    [SerializeField] GameObject pinturaAkerBeltz;

    public ProgressionManager progression;

    // Start is called before the first frame update
    void Start()
    {
        posicionAker.position = this.gameObject.transform.position;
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

        //print(other.name);

        if(other.tag=="Character")
        {
            StartCoroutine(cambiarPorAkerBeltz());
        }
    }


    IEnumerator cambiarPorAkerBeltz()
    {
        aker.GetComponent<AkerNavMeshMovement>().enabled = false;
        aker.GetComponentInChildren<Animator>().enabled = false;
        aker.transform.position = posicionAker.position; //cambiar a que se mueva hacia la dirección
        progression.estadoActual = 4;

        rebañoNocheBien.SetActive(true);
        rebañoNocheMal.SetActive(false);

        pinturaAker.SetActive(false);
        pinturaAkerBeltz.SetActive(true);

        //eliminar script tras completar?
        yield return new WaitForSeconds(1f);
        this.enabled = false;
        Destroy(gameObject);
    }
}
