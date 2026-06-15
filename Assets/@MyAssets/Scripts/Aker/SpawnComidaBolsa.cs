using System.Collections;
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

    //para que aker se mueva
    [SerializeField] private AkerNavMeshMovement scriptMovimientoPersonaje;

    //para mostraar la interfaz
    private bool tutoMostrado = false;
    [SerializeField] private GameObject tutorial;

    // Modifica el método para recibir el interactor que interactúa con la bolsa
    public void SetBolsaAgarrada(SelectEnterEventArgs args)
    {
        // Comprobamos si el interactor es una "mano" (Direct Interactor)
        // Si es un Socket, esto será null y 'bolsaEstaAgarrada' seguirá siendo false
        if (args.interactorObject is XRDirectInteractor)
        {
            if(tutoMostrado==false)
            {
                StartCoroutine(primeraVezTuto());
            }

            bolsaEstaAgarrada = true;
        }
    }

    IEnumerator primeraVezTuto()
    {
        tutorial.SetActive(true);
        tutoMostrado=true;

        yield return new WaitForSeconds(5f);
        tutorial.SetActive(false);
    }

    public void SetBolsaSoltada(SelectExitEventArgs args)
    {
        // Al soltarlo, sea lo que sea, desactivamos el estado
        bolsaEstaAgarrada = false;
        interactorDentro = null;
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
        // Solo spawneamos si la bolsa está en una MANO y la mano que quiere sacar comida NO es la misma que sostiene la bolsa
        if (bolsaEstaAgarrada && interactorDentro != null && !interactorDentro.hasSelection)
        {
            // Obtenemos quién sostiene la bolsa actualmente
            var grabInteractable = GetComponentInParent<XRGrabInteractable>();
            if (grabInteractable.interactorsSelecting[0] != (IXRSelectInteractor)interactorDentro)
            {
                SpawnAndAttach(interactorDentro);
            }
        }
    }

    private void SpawnAndAttach(XRDirectInteractor interactor)
    {
        // 1. Instanciar el objeto
        GameObject nuevoObjeto = Instantiate(objetoAPrevisualizar, interactor.transform.position, interactor.transform.rotation);
        
        // Avisamos al personaje del nuevo objetivo
        if (scriptMovimientoPersonaje != null)
        {
            scriptMovimientoPersonaje.EstablecerObjetivo(nuevoObjeto);
        }
        
        // 2. Obtener el componente grabable
        IXRSelectInteractable interactable = nuevoObjeto.GetComponent<IXRSelectInteractable>();

        if (interactable != null)
        {
            // 3. Forzar a la mano a agarrarlo
            interactionManager.SelectEnter((IXRSelectInteractor)interactor, interactable);
        }

        // 4. Lógica de limpieza de tu lista
        listaObjetoComida.RemoveAll(item => item == null);
        listaObjetoComida.Add(nuevoObjeto);
        if (listaObjetoComida.Count > 10)
        {
            Destroy(listaObjetoComida[0].gameObject);
            listaObjetoComida.RemoveAt(0);
        }

    }
}