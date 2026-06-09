using System.Collections;
using System.Collections.Generic;
using FMODUnity;
using UnityEngine;
using UnityEngine.AI;

public class AkerNavMeshMovement : MonoBehaviour
{
    private NavMeshAgent agent;
    private Animator animator;

    // Posiciones
    public Transform originalPos;
    public GameObject comidaActual;

    // Velocidades
    [SerializeField] private float velocidadHaciaComida = 5f;
    [SerializeField] private float velocidadRetorno = 2f;

    // Detección
    [SerializeField] private float radioDeteccion = 7f;
    [SerializeField] private float distanciaParaComer = 1.2f;

    // Control de estado
    private bool seEstaRetirando = false; // <-- Esto evitará que el Update interfiera

    //sonido
    [SerializeField] private EventReference comerEvent;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponentInChildren<Animator>();

        if (originalPos == null)
        {
            GameObject objeto = new GameObject("Aker_Home_Pos");
            objeto.transform.position = transform.position;
            originalPos = objeto.transform;
        }
    }

    void Update()
    {
        // === 1. LÓGICA DE MOVIMIENTO ===
        // Solo decidimos adónde ir si NO se está retirando al final
        if (!seEstaRetirando)
        {
            if (comidaActual != null)
            {
                float distanciaAComida = Vector3.Distance(transform.position, comidaActual.transform.position);

                if (distanciaAComida <= radioDeteccion)
                {
                    PerseguirComida(distanciaAComida);
                }
                else
                {
                    VolverACasa();
                }
            }
            else
            {
                VolverACasa();
            }
        }

        // === 2. LÓGICA DE ANIMACIONES ===
        // Comprobamos si el NavMeshAgent realmente se está moviendo
        if (agent.velocity.sqrMagnitude > 0.1f)
        {
            animator.SetBool("IsWalking", true);
            animator.SetBool("IsEating", false);
        }
        else
        {
            animator.SetBool("IsWalking", false);

            // Si está quieto y ha llegado a su destino...
            if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance)
            {
                // Si está en su rutina normal, se pone a comer. 
                // Si se está retirando, queremos que se quede en Idle (IsEating = false)
                if (!seEstaRetirando)
                {
                    animator.SetBool("IsEating", true);
                }
                else
                {
                    animator.SetBool("IsEating", false);
                }
            }
        }
    }

    private void PerseguirComida(float distancia)
    {
        agent.speed = velocidadHaciaComida;
        agent.destination = comidaActual.transform.position;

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
        Destroy(comidaActual);
        //sonido comer
        RuntimeManager.PlayOneShot(comerEvent, transform.position);
        comidaActual = null;
    }

    public void EstablecerObjetivo(GameObject nuevaComida)
    {
        if (!seEstaRetirando)
        {
            comidaActual = nuevaComida;
        }
    }

    public void IrAPosicionFinalYRetirarse(Vector3 destino)
    {
        seEstaRetirando = true; // Bloqueamos el Update normal
        comidaActual = null;

        agent.speed = velocidadRetorno;
        agent.destination = destino;

        StartCoroutine(CheckSiHaLlegado());
    }

    private IEnumerator CheckSiHaLlegado()
    {
        // Esperamos a que llegue al centro
        while (agent.pathPending || agent.remainingDistance > 0.5f)
        {
            yield return null;
        }

        agent.isStopped = true;

        // Forzamos Idle
        animator.SetBool("IsWalking", false);
        animator.SetBool("IsEating", false);

        this.enabled = false;
    }
}