using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ActivateMachine : MonoBehaviour
{
    public GameObject teclado;
    public GameObject machine;
    public GameObject fire;

    public Animator machineAnimator;

    public GameObject box;

    private void OnTriggerEnter(Collider other)
    {
        if(other.tag=="Player")
        {
            StartCoroutine(activarMaquinaCR());
        }
    }

    IEnumerator activarMaquinaCR()
    {
        yield return new WaitForSeconds(1f);

        machine.GetComponent<Animator>().enabled = true;

        teclado.SetActive(true);
        fire.SetActive(true);

        box.GetComponent<RespawnObjects>().enabled = true;

        yield return new WaitForSeconds(1f);

        Destroy(gameObject); //para evitar que se vuelva a activar
    }
}
