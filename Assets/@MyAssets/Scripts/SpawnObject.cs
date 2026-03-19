using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnObject : MonoBehaviour
{
    public GameObject objectToSpawn;
    public GameObject objectToThrow;

    bool isInFire;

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
        if(other.tag== "throwable")
        {
            objectToSpawn.SetActive(true);
            objectToThrow.SetActive(false);
        }
    }
}
