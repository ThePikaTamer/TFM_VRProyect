using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.InputSystem; // Necesario para leer los botones

public class SpawnComidaBolsa : MonoBehaviour
{
    [Header("Configuración del Spawner")]
    [SerializeField] private GameObject objetoAPrevisualizar;
    [SerializeField] private XRInteractionManager interactionManager;

    [Header("Input de los mandos (Gatillo)")]
    // Aquí arrastrarás las acciones de "Select" o "Activate" de tus mandos izquierdo y derecho
    [SerializeField] private InputActionReference gatilloIzquierdo;
    [SerializeField] private InputActionReference gatilloDerecho;

    private List<GameObject> listaObjetoComida = new List<GameObject>();

    // Guardamos qué mano está dentro de la bolsa en ese momento
    private XRDirectInteractor interactorDentro = null;


    private bool bolsaEstaAgarrada = false;

    // Crea estos dos métodos públicos
    public void SetBolsaAgarrada(bool estado)
    {
        bolsaEstaAgarrada = estado;
        // Opcional: Si quieres que la mano que sale de la bolsa se limpie al soltarla
        if (!estado) interactorDentro = null;
    }

    private void OnEnable()
    {
        // Nos suscribimos a la acción de pulsar el gatillo
        if (gatilloIzquierdo != null) gatilloIzquierdo.action.performed += IntentarSpawn;
        if (gatilloDerecho != null) gatilloDerecho.action.performed += IntentarSpawn;
    }

    private void OnDisable()
    {
        // Nos desuscribimos para evitar errores cuando se destruya el objeto
        if (gatilloIzquierdo != null) gatilloIzquierdo.action.performed -= IntentarSpawn;
        if (gatilloDerecho != null) gatilloDerecho.action.performed -= IntentarSpawn;
    }

    private void OnTriggerEnter(Collider other)
    {
        XRDirectInteractor interactor = other.GetComponent<XRDirectInteractor>();

        // Si es una mano y no tiene nada agarrado, la registramos como "dentro de la bolsa"
        if (interactor != null && !interactor.hasSelection)
        {
            interactorDentro = interactor;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        XRDirectInteractor interactor = other.GetComponent<XRDirectInteractor>();

        // Si la mano que estaba dentro sale, la quitamos
        if (interactor != null && interactorDentro == interactor)
        {
            interactorDentro = null;
        }
    }

    // Se llama automáticamente cuando pulsas cualquiera de los gatillos
    private void IntentarSpawn(InputAction.CallbackContext context)
    {
        // Solo spawneamos si la bolsa está agarrada por UNA mano 
        // Y hay OTRA mano dentro de la bolsa
        if (bolsaEstaAgarrada && interactorDentro != null && !interactorDentro.hasSelection)
        {
            SpawnAndAttach(interactorDentro);
        }
    }

    private void SpawnAndAttach(XRDirectInteractor interactor)
    {
        // 1. Instanciar el objeto
        GameObject nuevoObjeto = Instantiate(objetoAPrevisualizar, interactor.transform.position, interactor.transform.rotation);

        // 2. Obtener el componente grabable
        IXRSelectInteractable interactable = nuevoObjeto.GetComponent<IXRSelectInteractable>();

        if (interactable != null)
        {
            // 3. Forzar a la mano a agarrarlo
            interactionManager.SelectEnter((IXRSelectInteractor)interactor, interactable);
        }

        // 4. Lógica de limpieza de tu lista
        listaObjetoComida.Add(nuevoObjeto);
        if (listaObjetoComida.Count > 10)
        {
            Destroy(listaObjetoComida[0].gameObject);
            listaObjetoComida.RemoveAt(0);
        }
    }
}