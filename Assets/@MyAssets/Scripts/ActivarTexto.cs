using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ActivarTexto : MonoBehaviour
{
    [SerializeField] GameObject CanvasDialogo;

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
            CanvasDialogo.SetActive(true);
            
            if(this.GetComponent<DialogueNPC>()!=null)
                GetComponent<DialogueNPC>().IniciarDialogoNormal();

            else if(this.GetComponent<GauekoDialogController>() != null)
                GetComponent<GauekoDialogController>().AlAcercarseJugador();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.tag == "Player")
        {
            CanvasDialogo.SetActive(false);
        }
    }
}
