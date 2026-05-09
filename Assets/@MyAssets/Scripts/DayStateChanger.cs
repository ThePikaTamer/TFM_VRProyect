using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DayStateChanger : MonoBehaviour
{
    //Mundos
    [SerializeField] GameObject dayWorld;
    [SerializeField] GameObject nightWorld;
    //pueden no usarse
    [SerializeField] GameObject dayCharas;
    [SerializeField] GameObject nightCharas;
    
    //
    [SerializeField] GameObject lightSlider; //UI
    [SerializeField] GameObject player;

    [Header("Configuración de Iluminación")]
    [SerializeField] Light luzEntorno;
    [SerializeField] Material skyboxDia;
    [SerializeField] Material skyboxNoche;

    // Colores definidos (puedes ajustarlos desde el inspector también)
    private Color colorDia = new Color32(255, 244, 214, 255);
    private Color colorNoche = new Color32(103, 115, 162, 255);

    public bool isNight = false;
    //bool isChangingWorld = false;

    //[SerializeField] GameObject palanca;

    //public AudioSource audioManager;
    //[SerializeField] AudioClip switchWorldClip;

    // Start is called before the first frame update
    void Start()
    {
        //isNight = false;
        //audioManager = GameObject.FindGameObjectWithTag("SoundM").GetComponent<AudioSource>();
        ActualizarMundo();
    }


    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("DayZone") && isNight)
        {
            isNight = false;
            ActualizarMundo();
        }

        if (other.CompareTag("NightZone") && !isNight)
        {
            isNight = true;
            ActualizarMundo();
        }
    }

    /*void CambiarEstado(bool nightState)
    {
        if (isChangingWorld) return;

        isChangingWorld = true;

        isNight = nightState;
        ActualizarMundo();

        isChangingWorld = false;
    }
    */
    /*IEnumerator CambiarMundo()
    {
        isChangingWorld = true;

        // Cambiar animación de la palanca
        //palancaAnimator.SetBool("ActivarPalanca", !isNight);

        // Esperar a que empiece la animación
        yield return null;

        // Obtener duración de la animación actual
        //AnimatorStateInfo animState = palancaAnimator.GetCurrentAnimatorStateInfo(0);
        //float animationDuration = animState.length;

        //yield return new WaitForSeconds(animationDuration);

        // Actualizamos el mundo
        isNight = !isNight;
        ActualizarMundo();

        isChangingWorld = false;
    }*/

    public void ActualizarMundo()
    {
        // Mundos
        nightWorld.SetActive(isNight);
        dayWorld.SetActive(!isNight);

        // 2. Cambiar color de la luz
        if (luzEntorno != null)
        {
            luzEntorno.color = isNight ? colorNoche : colorDia;
        }

        // 3. Cambiar el Skybox
        if (isNight && skyboxNoche != null)
        {
            RenderSettings.skybox = skyboxNoche;
        }
        else if (!isNight && skyboxDia != null)
        {
            RenderSettings.skybox = skyboxDia;
        }

        // 4. Forzar a Unity a actualizar la iluminación ambiental (opcional pero recomendado)
        DynamicGI.UpdateEnvironment();
    }
}
