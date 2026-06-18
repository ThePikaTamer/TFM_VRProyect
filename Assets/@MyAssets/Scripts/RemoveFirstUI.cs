using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RemoveFirstUI : MonoBehaviour
{


    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine(removeTHis());
    }

    // Update is called once per frame
    void Update()
    {

    }

    IEnumerator removeTHis()
    {
        yield return new WaitForSeconds(7);

        Destroy(gameObject);
    }
}
