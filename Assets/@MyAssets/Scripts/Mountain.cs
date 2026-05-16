using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Mountain : MonoBehaviour
{
    [SerializeField] GameObject ramp;
    public ProgressionManager progression;

    // Start is called before the first frame update
    void Start()
    {
        ramp.SetActive(true);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player")
        {
            progression.estadoActual = 3;
            ramp.SetActive(false);
        }
    }
}
