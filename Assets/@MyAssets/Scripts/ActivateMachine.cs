using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ActivateMachine : MonoBehaviour
{
    public GameObject teclado;
    public GameObject machine;

    public Animator machineAnimator;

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
    }
}
