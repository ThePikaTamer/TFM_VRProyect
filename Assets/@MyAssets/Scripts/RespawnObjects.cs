using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;


[RequireComponent(typeof(XRGrabInteractable), typeof(Rigidbody))]
public class RespawnObjects : MonoBehaviour
{
    //REcordatorio: comprobar para la posición de bolsa y la final

    [Header("Configuración de respawn")]
    //public Transform referencePoint;
    public float respawnTime = 7f;
    public float distanceThreshold = 0.5f;

    XRGrabInteractable grabInteractable;
    Rigidbody rb;

    bool isGrabbed = false;
    float timer = 0f;

    Vector3 respawnPosition;
    Quaternion respawnRotation;


    void Awake()
    {
        grabInteractable = GetComponent<XRGrabInteractable>();
        rb = GetComponent<Rigidbody>();

        grabInteractable.selectEntered.AddListener(OnGrab);
        grabInteractable.selectExited.AddListener(OnRelease);
    }

    IEnumerator Start()
    {
        // Esperar un pequeño tiempo para asegurarnos de que la fuerza ya se aplicó
        yield return new WaitForSeconds(0.2f);

        // Esperar a que el objeto esté prácticamente en reposo
        yield return new WaitUntil(() => rb.velocity.magnitude < 0.05f);

        SaveRespawnPoint();
    }

    void OnDestroy()
    {
        // Para evitar fugas al cambiar de escena
        grabInteractable.selectEntered.RemoveListener(OnGrab);
        grabInteractable.selectExited.RemoveListener(OnRelease);
    }

    void OnGrab(SelectEnterEventArgs args)
    {
        isGrabbed = true;
        timer = 0f;
    }

    void OnRelease(SelectExitEventArgs args)
    {
        isGrabbed = false;

        //SaveRespawnPoint();
    }

    void Update()
    {
        // Si no está agarrado Y está más lejos de lo permitido
        if (!isGrabbed && Vector3.Distance(transform.position, respawnPosition) > distanceThreshold)
        {
            timer += Time.deltaTime;
            if (timer >= respawnTime)
                Respawn();
        }
        else
        {
            timer = 0f;
        }
    }

    void SaveRespawnPoint()
    {
        respawnPosition = transform.position;
        respawnRotation = transform.rotation;
    }

    void Respawn()
    {
        // Detenemos toda física
        rb.velocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        // Teletransportamos a la posición y rotación original
        transform.SetPositionAndRotation(respawnPosition, respawnRotation);

        // Reiniciamos el timer
        timer = 0f;
    }
}
