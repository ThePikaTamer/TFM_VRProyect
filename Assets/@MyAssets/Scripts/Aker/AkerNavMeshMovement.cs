using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.XR.Interaction.Toolkit;

public class AkerNavMeshMovement : MonoBehaviour
{
    private NavMeshAgent agent;

    //posiciones
    public Transform originalPos;
    public GameObject comidaActual;

    //velocidades
    [SerializeField] private float velocidadHaciaComida = 5f;
    [SerializeField] private float velocidadRetorno = 2f;

    //Detección
    [SerializeField] private float radioDeteccion = 7f; // Solo ve la comida si está a esta distancia
    [SerializeField] private float distanciaParaComer = 1.2f; // Distancia a la que se considera que se la come

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        if (originalPos == null)
        {
            // Si no asignaste una, crea una posición actual como original
            GameObject objeto = new GameObject("Aker_Home_Pos");
            objeto.transform.position = transform.position;
            originalPos = objeto.transform;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (comidaActual != null)
        {
            float distanciaAComida = Vector3.Distance(transform.position, comidaActual.transform.position);

            // 1. Comprobar si está en el radio de visión
            if (distanciaAComida <= radioDeteccion)
            {
                PerseguirComida(distanciaAComida);
            }
            else
            {
                // Si la comida existe pero está muy lejos, Aker se rinde y vuelve
                VolverACasa();
            }
        }
        else
        {
            // 2. Si no hay comida en el mundo, volver a la posición original
            VolverACasa();
        }
    }
    private void PerseguirComida(float distancia)
    {
        agent.speed = velocidadHaciaComida;
        agent.destination = comidaActual.transform.position;

        // 3. ¿Ha llegado ya a la comida?
        if (distancia <= distanciaParaComer)
        {
            Comer();
        }
    }

    private void VolverACasa()
    {
        agent.speed = velocidadRetorno;
        agent.destination = originalPos.position;
    }

    private void Comer()
    {
        //Debug.Log("Aker se ha comido la comida!");
        Destroy(comidaActual);
        comidaActual = null; // Al ser null, en el siguiente frame el Update irá a VolverACasa

        // Aquí podrías añadir un sonido de masticar o una animación
    }

    // Este método lo sigue llamando tu Bolsa al spawnear
    public void EstablecerObjetivo(GameObject nuevaComida)
    {
        // Solo aceptamos la nueva comida si no estamos persiguiendo una ya
        // o si queremos que siempre priorice la última que aparezca
        comidaActual = nuevaComida;
    }

    // Añade esto a tu primer script
    public void IrAPosicionFinalYRetirarse(Vector3 destino)
    {
        // Limpiamos la comida para que no intente perseguir nada más
        comidaActual = null;

        // Configuramos el destino
        agent.speed = velocidadRetorno; // O la velocidad que prefieras para este momento
        agent.destination = destino;

        // Iniciamos una rutina para desactivar el movimiento solo cuando llegue
        StartCoroutine(CheckSiHaLlegado());
    }

    private IEnumerator CheckSiHaLlegado()
    {
        // Esperamos a que el agente esté cerca del destino final
        while (agent.pathPending || agent.remainingDistance > 0.5f)
        {
            yield return null;
        }

        // Una vez llega, desactivamos el script o el agente
        //Debug.Log("Aker ha llegado a su posición final");
        agent.isStopped = true;
        this.enabled = false;
    }
}
