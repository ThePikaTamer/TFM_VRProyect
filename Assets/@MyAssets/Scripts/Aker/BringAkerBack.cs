using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BringAkerBack : MonoBehaviour
{
    [SerializeField] GameObject aker;
    [SerializeField] GameObject rebañoNocheBien;
    [SerializeField] GameObject rebañoNocheMal;
    [SerializeField] Transform posicionAker;
    [SerializeField] GameObject pinturaAker;
    [SerializeField] GameObject pinturaAkerBeltz;

    public ProgressionManager progression;

    void Start()
    {
        posicionAker.position = this.gameObject.transform.position;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Character")) // Es un poco más eficiente que == "Character"
        {
            // Desactivamos el collider para que no se dispare múltiples veces mientras esperamos
            GetComponent<Collider>().enabled = false;
            StartCoroutine(cambiarPorAkerBeltz());
        }
    }

    IEnumerator cambiarPorAkerBeltz()
    {
        AkerNavMeshMovement akerMovement = aker.GetComponent<AkerNavMeshMovement>();

        // 1. Le ordenamos a Aker que vaya a la posición usando NavMesh
        akerMovement.IrAPosicionFinalYRetirarse(posicionAker.position);

        // 2. Esperamos a que el script se desactive (sabemos que IrAPosicionFinalYRetirarse 
        // desactiva el script "AkerNavMeshMovement" cuando llega a su destino).
        while (akerMovement.enabled)
        {
            yield return null; // Espera al siguiente frame
        }

        // 3. Aker ha llegado a su posición final y está en Idle. Hacemos el cambio de progresión.
        progression.estadoActual = 4;

        rebañoNocheBien.SetActive(true);
        rebañoNocheMal.SetActive(false);

        pinturaAker.SetActive(false);
        pinturaAkerBeltz.SetActive(true);

        // 4. Limpieza
        yield return new WaitForSeconds(1f);
        this.enabled = false;
        Destroy(gameObject);
    }
}