using UnityEngine;

public class BillboardElement : MonoBehaviour
{
    // Update is called once per frame
    void Update()
    {
        transform.rotation = Camera.main.transform.rotation * Quaternion.Euler(0,180,0);
    }
}
