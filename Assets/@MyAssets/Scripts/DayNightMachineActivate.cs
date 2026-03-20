using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class DayNightMachineActivate : MonoBehaviour
{
    [SerializeField] int numItemsPlaced = 0;
    public GameObject planca;

    public Animator machineAnimator;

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
    }


    IEnumerator activarMaquinaCR()
    {
        planca.SetActive(true);
        machineAnimator.SetBool("IsCorrect", true);

        yield return new WaitForSeconds(1f);
        this.enabled = false;
    }
}
