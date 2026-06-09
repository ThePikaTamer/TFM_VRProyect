using System.Collections;
using System.Collections.Generic;
using FMODUnity;
using UnityEngine;

public class PlaySound : MonoBehaviour
{

    [SerializeField] private EventReference correctEvent;
    [SerializeField] private EventReference doorEvent;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }


    public void socketActive()
    {
        RuntimeManager.PlayOneShot(correctEvent, transform.position);
        RuntimeManager.PlayOneShot(doorEvent, transform.position);
    }

}
