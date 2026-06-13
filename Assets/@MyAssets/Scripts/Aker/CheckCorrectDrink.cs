using System.Collections;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class CheckCorrectDrink : MonoBehaviour
{
    [Header("Referencias")]
    public XRSocketInteractor socket;
    public GameObject successPrefab;
    public GameObject bottlePrefab;
    public Transform bottleSpawnPoint;
    public Transform lauburuSpawnPoint;

    public GameObject aker;
    public ProgressionManager progression;

    [Header("Configuración")]
    public float throwForce = 5f;
    public float upwardModifier = 1.5f;
    public float socketCooldown = 3f; // Tiempo que el socket se apaga

    private bool isProcessing = false;

    private void OnEnable() => socket.selectEntered.AddListener(OnBottlePlaced);
    private void OnDisable() => socket.selectEntered.RemoveListener(OnBottlePlaced);

    private void OnBottlePlaced(SelectEnterEventArgs args)
    {
        if (isProcessing) return;

        FillBottleSistem bottleScript = args.interactableObject.transform.GetComponent<FillBottleSistem>();
        if (bottleScript != null)
        {
            StartCoroutine(EvaluateBottle(bottleScript));
        }
    }

    IEnumerator EvaluateBottle(FillBottleSistem bottle)
    {
        isProcessing = true;
        yield return new WaitForSeconds(2f);

        if (bottle == null) { isProcessing = false; yield break; }

        bool isFull = bottle.fillSlider.value >= bottle.fillSlider.maxValue;

        if (!isFull)
        {
            // CASO 1: Está vacía, la devolvemos lanzándola
            ReturnSameBottle(bottle.gameObject);
        }
        else
        {
            if (bottle.correctDrink)
            {
                // CASO 2: Correcto, damos premio
                GiveReward(bottle.gameObject);
            }
            else
            {
                // CASO 3: Incorrecto, spawneamos una nueva sin lanzar
                ReplaceWithNewBottle(bottle.gameObject);
            }
        }

        // Esperamos el cooldown antes de permitir que el socket acepte otra botella
        yield return new WaitForSeconds(socketCooldown);
        isProcessing = false;
        socket.socketActive = true; // Reactivamos el socket
    }

    void ReturnSameBottle(GameObject bottle)
    {
        Debug.Log("La botella no está llena, te la devuelvo.");
        aker.GetComponent<DialogueNPC>().IniciarDialogoEspecial("incompleto");

        // 1. Desactivar el socket para que no la atrape al soltarla
        socket.socketActive = false;

        // 2. Forzar la salida del objeto
        socket.interactionManager.SelectExit(socket, (IXRSelectInteractable)bottle.GetComponent<XRGrabInteractable>());

        // 3. Aplicar fuerza
        LaunchObject(bottle);
    }

    void ReplaceWithNewBottle(GameObject oldBottle)
    {
        Debug.Log("Esta no es la bebida que necesito, vuelve a intentarlo");
        aker.GetComponent<DialogueNPC>().IniciarDialogoEspecial("incorrecto");

        socket.socketActive = false;
        Destroy(oldBottle);

        // Simplemente aparece en el spawnPoint, la física hará que caiga al suelo suavemente
        // o se quede ahí para que el jugador la coja.
        Instantiate(bottlePrefab, bottleSpawnPoint.position, bottleSpawnPoint.rotation);
    }

    void GiveReward(GameObject bottle)
    {
        Debug.Log("Ederki, auxe bai edari ona da.");
        aker.GetComponent<DialogueNPC>().IniciarDialogoEspecial("correcto");
        progression.estadoActual = 6;

        socket.socketActive = false;
        Destroy(bottle);
        //Instantiate(successPrefab, spawnPoint.position, spawnPoint.rotation); //Se cambiaría esto
    }

    void LaunchObject(GameObject obj)
    {
        Rigidbody rb = obj.GetComponent<Rigidbody>();
        if (rb != null)
        {
            // Limpiamos velocidades previas para que el lanzamiento sea limpio
            rb.velocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;

            Vector3 forceDirection = (bottleSpawnPoint.forward * throwForce) + (Vector3.up * upwardModifier);
            rb.AddForce(forceDirection, ForceMode.Impulse);
        }
    }

    public void SpawnearPremio()
    {
        if (successPrefab != null && lauburuSpawnPoint != null)
        {
            Instantiate(successPrefab, lauburuSpawnPoint.position, lauburuSpawnPoint.rotation);
        }
    }
}