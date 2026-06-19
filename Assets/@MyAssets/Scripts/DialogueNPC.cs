using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

// --- CLASES PARA LEER EL JSON ---
[System.Serializable]
public class DialogoNormal
{
    public int condicion;
    public string[] lineas;
    public string[] audios;
}

[System.Serializable]
public class DialogoEspecial
{
    public string clave;
    public string[] lineas;
    public string[] audios;
}

[System.Serializable]
public class DatosDialogo
{
    public List<DialogoNormal> dialogosNormales;
    public List<DialogoEspecial> dialogosEspeciales;
}
// --------------------------------

public class DialogueNPC : MonoBehaviour
{
    [Header("Configuración de UI")]
    public GameObject canvasDialogo;
    //public TextMeshProUGUI componenteTexto;
    [Header("Efecto de Texto")]
    public TypewritingEffect efectoEscribir;

    [Header("Archivo de Datos")]
    public TextAsset archivoJSON; // Arrastra aquí tu archivo .json

    [Header("Eventos Especiales")]
    public UnityEvent alTerminarPrimerDialogo;
    public UnityEvent alTerminarDialogoCorrecto; //para el "último" diálogo

    private DatosDialogo datos;
    private string[] lineasActuales;
    private string[] audiosActuales;
    private int indiceLinea;
    private bool enConversacion = false;
    private bool esDialogoCorrectoActivo = false; //

    // FMOD: Instancia para controlar la reproducción de la voz actual
    private FMOD.Studio.EventInstance vozInstance; // <-- ¡NUEVO!

    void Start()
    {
        // 1. Leer el JSON y convertirlo a datos que Unity entienda
        if (archivoJSON != null)
        {
            datos = JsonUtility.FromJson<DatosDialogo>(archivoJSON.text);
        }
        else
        {
            Debug.LogError("Falta asignar el archivo JSON de diálogo en " + gameObject.name);
        }

        // Asegurarnos de que el canvas empiece apagado
        canvasDialogo.SetActive(false);
    }

    // --- FUNCIÓN PARA EL DIÁLOGO NORMAL (Llamar cuando el jugador entra al rango) ---
    public void IniciarDialogoNormal()
    {
        if (enConversacion) return; // Evita que se reinicie si ya está hablando

        int progresoActual = ProgressionManager.Instance.estadoActual;

        // Buscar qué diálogo toca según el progreso
        foreach (DialogoNormal dialogo in datos.dialogosNormales)
        {
            if (dialogo.condicion == progresoActual)
            {
                EmpezarConversacion(dialogo.lineas, dialogo.audios);
                return;
            }
        }

        Debug.LogWarning("No se encontró un diálogo para el progreso: " + progresoActual);
    }

    // --- FUNCIÓN PARA EVENTOS ESPECIALES (Llamar desde tu script de entregar objetos) ---
    public void IniciarDialogoEspecial(string claveEvento)
    {
        if (claveEvento == "correcto")
        {
            esDialogoCorrectoActivo = true;
        }

        // Buscar el diálogo que coincida con la clave (incompleto, incorrecto, correcto)
        foreach (DialogoEspecial dialogo in datos.dialogosEspeciales)
        {
            if (dialogo.clave == claveEvento)
            {
                EmpezarConversacion(dialogo.lineas, dialogo.audios);
                return;
            }
        }
        Debug.LogWarning("No se encontró el diálogo especial: " + claveEvento);
    }

    // --- LÓGICA INTERNA DE LA CONVERSACIÓN ---
    private void EmpezarConversacion(string[] lineas, string[] audios)
    {
        lineasActuales = lineas;
        audiosActuales = audios;
        indiceLinea = 0;
        enConversacion = true;
        canvasDialogo.SetActive(true);
        MostrarLineaActual();
    }

    // ESTA FUNCIÓN SE ASIGNA AL BOTÓN DEL CANVAS (On Click)
    public void SiguienteLinea()
    {
        indiceLinea++;

        if (indiceLinea < lineasActuales.Length)
        {
            // Aún hay texto, mostramos el siguiente
            MostrarLineaActual();
        }
        else
        {
            // Se acabaron las líneas, cerramos el diálogo
            if (ProgressionManager.Instance.estadoActual == 4)
                alTerminarPrimerDialogo.Invoke();

            if (esDialogoCorrectoActivo)
            {
                alTerminarDialogoCorrecto.Invoke();
                esDialogoCorrectoActivo = false; // Lo reseteamos para el futuro
            }

            CerrarDialogo();
        }
    }

    private void MostrarLineaActual()
    {
        //componenteTexto.text = lineasActuales[indiceLinea];
        efectoEscribir.EscribirTexto(lineasActuales[indiceLinea]);

        // 2. REPRODUCIR AUDIO DE FMOD
        ReproducirVozFMOD();
    }

    private void ReproducirVozFMOD()
    {
        // Si ya hay una voz sonando, la detenemos inmediatamente para que no se solape
        vozInstance.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
        vozInstance.release();

        // Verificamos que existan audios en este bloque y que el índice sea válido
        if (audiosActuales != null && indiceLinea < audiosActuales.Length)
        {
            string pathEvento = audiosActuales[indiceLinea];

            // Comprobamos que no esté vacío el string en el JSON
            if (!string.IsNullOrEmpty(pathEvento))
            {
                // Creamos la instancia del evento de FMOD
                vozInstance = FMODUnity.RuntimeManager.CreateInstance(pathEvento);

                // ¡CRUCIAL PARA VR!: Sincroniza la posición del audio con la posición 3D de este NPC
                vozInstance.set3DAttributes(FMODUnity.RuntimeUtils.To3DAttributes(gameObject));

                // Arrancamos el audio
                vozInstance.start();
            }
        }
    }

    public void CerrarDialogo()
    {
        enConversacion = false;
        canvasDialogo.SetActive(false);
    }
    private void OnDestroy()
    {
        // Limpieza de memoria obligatoria de FMOD al destruir el objeto
        vozInstance.release();
    }
}
