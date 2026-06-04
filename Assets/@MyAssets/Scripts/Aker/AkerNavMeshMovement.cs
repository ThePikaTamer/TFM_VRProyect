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

    //Animaciones
    private Animator animator;
    // Variables para controlar si está en la rutina final
    private bool estaRetirandose = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponentInChildren<Animator>();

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
        // Si ya está en proceso de irse definitivamente, no dejamos que el Update interfiera
        if (estaRetirandose) return;

        ActualizarAnimaciones(); // <--- Controla si camina o está en Idle de forma automática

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

    // Método auxiliar para gestionar las animaciones de movimiento normales
    private void ActualizarAnimaciones()
    {
        if (animator == null) return;

        // Si el agente se está moviendo (su velocidad actual es mayor que un mínimo)
        if (agent.velocity.magnitude > 0.1f && agent.remainingDistance > agent.stoppingDistance)
        {
            // Activamos caminar, desactivamos idle
            animator.SetBool("isWalking", true);
            animator.SetBool("isIdle", false);
        }
        else
        {
            // Activamos idle, desactivamos caminar
            animator.SetBool("isWalking", false);
            animator.SetBool("isIdle", true);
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
        estaRetirandose = true; // Bloquea el Update normal

        // Configuramos el destino
        agent.speed = velocidadRetorno; // O la velocidad que prefieras para este momento
        agent.destination = destino;

        // Forzamos la animación de caminar mientras va al destino final
        if (animator != null)
        {
            animator.SetBool("isWalking", true);
            animator.SetBool("isIdle", false);
        }

        // Iniciamos una rutina para desactivar el movimiento solo cuando llegue
        StartCoroutine(CheckSiHaLlegado());
    }

    private IEnumerator CheckSiHaLlegado()
    {
        yield return new WaitForSeconds(0.1f); // Pequeña espera para que recalcule la ruta

        while (agent.pathPending || agent.remainingDistance > agent.stoppingDistance + 0.1f)
        {
            yield return null;
        }

        agent.isStopped = true;

        // --- AQUÍ CONSEGUIMOS LA POSE POR DEFECTO (Pose T) ---
        if (animator != null)
        {
            animator.enabled = false; // Al apagar el Animator, el modelo vuelve a su pose original sin animaciones
        }

        this.enabled = false; // Desactivamos este script
    }
}
