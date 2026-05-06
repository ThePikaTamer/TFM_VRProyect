using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChangeDrawingFountain : MonoBehaviour
{
    [SerializeField] GameObject defaultDrawing;
    [SerializeField] GameObject correctDrawing;

    // Start is called before the first frame update
    void Start()
    {
        defaultDrawing.SetActive(true);
        correctDrawing.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.tag=="Correct")
        {
            defaultDrawing.SetActive(false);
            correctDrawing.SetActive(true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.tag=="Correct")
        {
            defaultDrawing.SetActive(true);
            correctDrawing.SetActive(false);
        }
    }
}
