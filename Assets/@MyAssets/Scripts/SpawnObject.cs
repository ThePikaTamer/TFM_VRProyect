using System.Collections;
using System.Collections.Generic;
using FMODUnity;
using Unity.VisualScripting;
using UnityEngine;

public class SpawnObject : MonoBehaviour
{
    public GameObject objectToSpawn; //tiene que ser un prefab
    public GameObject fireZiripot;

    public Transform spawnPoint;

    //[Header("Configuración de Lanzamiento")]
    public float throwForce = 10f;   // Fuerza del lanzamiento
    public float upwardModifier = 2f; // Fuerza extra hacia arriba para hacer parábola

    private bool isActivated = false; // Para evitar que se active varias veces antes de destruirse

    //sonido
    [SerializeField] private EventReference correctEvent;

    private void OnTriggerEnter(Collider other)
    {
        if(other.tag== "throwable" && !isActivated)
        {
            isActivated = true;
            Destroy(other.gameObject);

            StartCoroutine(activarSistemaCR());
        }
    }


    IEnumerator activarSistemaCR()
    {
        yield return new WaitForSeconds(1f);

        //objectToSpawn.SetActive(true);
        //objectToThrow.SetActive(false);

        GameObject newObject=Instantiate(objectToSpawn, spawnPoint.position, spawnPoint.rotation);

        // 2. Obtenemos su Rigidbody para aplicarle física
        Rigidbody rb = newObject.GetComponent<Rigidbody>();

        if (rb != null)
        {
            // Calculamos la dirección (hacia adelante del spawnPoint + un poco hacia arriba)
            Vector3 forceDirection = (spawnPoint.forward * throwForce) + (Vector3.up * upwardModifier);

            // Aplicamos la fuerza de tipo Impulso (ideal para lanzamientos instantáneos)
            rb.AddForce(forceDirection, ForceMode.Impulse);
        }

        fireZiripot.SetActive(false);

        RuntimeManager.PlayOneShot(correctEvent, transform.position);

        yield return new WaitForSeconds(1f);

        Destroy(gameObject); //para evitar que se vuelva a activar
    }
}
