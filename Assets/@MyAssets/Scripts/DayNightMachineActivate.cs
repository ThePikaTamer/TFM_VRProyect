using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class DayNightMachineActivate : MonoBehaviour
{
    [SerializeField] int numItemsPlaced = 0;
    public GameObject planca;
    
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
            planca.SetActive(true);
            this.enabled = false;
        }
    }

    public void AddAnoterItem()
    {
        numItemsPlaced++;
    }
}
