using UnityEngine;
using TMPro;
using System.Collections.Generic;
using UnityEngine.Events;

// --- CLASES PARA LEER EL JSON ---
[System.Serializable]
public class DatosDialogoGaueko
{
    public List<DialogoNormal> dialogosNormales;
}
// --------------------------------

public class GauekoDialogController : MonoBehaviour
{
    [Header("Paneles del Canvas")]
    public GameObject panelPregunta;  // Arrastra el objeto con los botones Sí/No
    public GameObject panelDialogo;   // Arrastra el objeto con el botón Siguiente

    //[Header("Componentes de Texto")]
    //public TextMeshProUGUI componenteTextoDialogo; // El texto del panel de diálogo
    [Header("Efecto de Texto")]
    public TypewritingEffect efectoEscribir;

    [Header("Archivo JSON")]
    public TextAsset archivoJSON; // Arrastra aquí tu DialogoGaueko.json

    [Header("Eventos Especiales")]
    public UnityEvent alTerminarPresentacion; // <-- ¡NUEVO!

    private DatosDialogoGaueko datos;
    private string[] lineasActuales;
    private string[] audiosActuales;
    private int indiceLinea;
    private bool enConversacion = false;

    // FMOD: Instancia para controlar la reproducción de la voz de Gaueko
    private FMOD.Studio.EventInstance vozInstance;

    void Start()
    {
        // Leer el JSON
        if (archivoJSON != null)
        {
            datos = JsonUtility.FromJson<DatosDialogoGaueko>(archivoJSON.text);
        }
        else
        {
            Debug.LogError("Falta el JSON en " + gameObject.name);
        }

        // Al empezar el juego, nos aseguramos de que TODO esté apagado
        ApagarTodo();
    }

    // ========================================================================
    // 1. EL JUGADOR SE ACERCA (Llamar desde tu script de detección/Trigger)
    // ========================================================================
    public void AlAcercarseJugador()
    {
        if (enConversacion) return; // Si ya está hablando, no hacemos nada

        int progresoActual = ProgressionManager.Instance.estadoActual;

        // CASO ESPECIAL: Si es el Estado 0 (Inicio del juego / Presentación)
        if (progresoActual == 0)
        {
            // No preguntamos si quiere ayuda, le soltamos la presentación directamente
            BotonSiPulsado();
        }
        else
        {
            // Si es cualquier otro estado (1, 2, 3...), mostramos el panel de "¿Necesitas ayuda?"
            panelPregunta.SetActive(true);
            panelDialogo.SetActive(false);
        }
    }

    // ========================================================================
    // 2. ACCIONES DE LOS BOTONES DEL PANEL DE PREGUNTA
    // ========================================================================

    // Asignar al botón "SÍ" en el Inspector
    public void BotonSiPulsado()
    {
        panelPregunta.SetActive(false); // Apagamos la pregunta
        panelDialogo.SetActive(true);   // Encendemos el panel donde va el texto

        IniciarPistaSiguiente();
    }

    // Asignar al botón "NO" en el Inspector
    public void BotonNoPulsado()
    {
        ApagarTodo(); // El jugador no quiere ayuda, cerramos la interfaz
    }

    // ========================================================================
    // 3. LÓGICA DE LAS PISTAS (JSON)
    // ========================================================================
    private void IniciarPistaSiguiente()
    {
        int progresoActual = ProgressionManager.Instance.estadoActual;

        // Buscamos en el JSON las líneas que correspondan al estado actual del ProgressionManager
        foreach (DialogoNormal dialogo in datos.dialogosNormales)
        {
            if (dialogo.condicion == progresoActual)
            {
                lineasActuales = dialogo.lineas;
                audiosActuales = dialogo.audios;
                indiceLinea = 0;
                enConversacion = true;
                MostrarLineaActual();
                return;
            }
        }

        // Si por algún motivo completan un minijuego y sube el progreso a un número que no está en el JSON
        Debug.LogWarning("Gaueko no tiene pistas para el estado: " + progresoActual);
        ApagarTodo();
    }

    // Asignar al botón "SIGUIENTE" del panel de diálogo
    public void BotonSiguientePulsado()
    {
        indiceLinea++;

        if (indiceLinea < lineasActuales.Length)
        {
            MostrarLineaActual(); // Muestra la siguiente frase
        }
        else
        {
            // Se acabaron las frases de esta pista
            ApagarTodo();

            // Opcional: Si acaba de leer la presentación (Estado 0), podrías querer que pase automáticamente al estado 1
            if (ProgressionManager.Instance.estadoActual == 0)
            {
                alTerminarPresentacion.Invoke();
                ProgressionManager.Instance.estadoActual = 1;
            }
        }

    }

    private void MostrarLineaActual()
    {
        //componenteTextoDialogo.text = lineasActuales[indiceLinea];
        efectoEscribir.EscribirTexto(lineasActuales[indiceLinea]);

        ReproducirVozFMOD();
    }
    private void ReproducirVozFMOD()
    {
        // Detener inmediatamente la frase anterior para evitar solapamientos
        vozInstance.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
        vozInstance.release();

        // Validar que tengamos la lista de audios y el índice sea correcto
        if (audiosActuales != null && indiceLinea < audiosActuales.Length)
        {
            string pathEvento = audiosActuales[indiceLinea];

            if (!string.IsNullOrEmpty(pathEvento))
            {
                // Crear la instancia del evento de FMOD
                vozInstance = FMODUnity.RuntimeManager.CreateInstance(pathEvento);

                // VR: Posicionar el audio 3D de forma realista en el espacio del NPC Gaueko
                vozInstance.set3DAttributes(FMODUnity.RuntimeUtils.To3DAttributes(gameObject));

                // Iniciar el audio
                vozInstance.start();
            }
        }
    }

    public void ApagarTodo()
    {
        // ¡NUEVO! Si se cierra el canvas o el jugador se aleja, la voz se apaga suavemente (Fadeout)
        vozInstance.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
        vozInstance.release();

        enConversacion = false;
        panelPregunta.SetActive(false);
        panelDialogo.SetActive(false);
    }

    private void OnDestroy()
    {
        // Limpieza obligatoria de FMOD en memoria
        vozInstance.release();
    }
}