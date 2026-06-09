using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using FMODUnity;

public class DayNightMachineActivate : MonoBehaviour
{
    [SerializeField] int numItemsPlaced = 0;
    public GameObject planca;

    public Animator machineAnimator;



    [SerializeField] private EventReference correctEvent;
    [SerializeField] private EventReference machineEvent;

    // Start is called before the first frame update
    void Start()
    {
        numItemsPlaced = 0;
    }

    // Update is called once per frame
    void Update()
    {
        if(numItemsPlaced == 4)
        {
            StartCoroutine(activarMaquinaCR());
        }
    }

    public void AddAnoterItem()
    {
        numItemsPlaced++;
        //sonido correct
        RuntimeManager.PlayOneShot(correctEvent, transform.position);
    }


    IEnumerator activarMaquinaCR()
    {
        planca.SetActive(true);
        machineAnimator.SetBool("IsCorrect", true);
        //RuntimeManager.PlayOneShot(machineEvent, transform.position); //suena bug

        yield return new WaitForSeconds(1f);
        this.enabled = false;
    }
}
