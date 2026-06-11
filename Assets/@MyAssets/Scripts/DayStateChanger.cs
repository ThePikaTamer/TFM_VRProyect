using System.Collections;
using System.Collections.Generic;
using FMODUnity;
using UnityEngine;
using UnityEngine.UI;

public class DayStateChanger : MonoBehaviour
{
    //Mundos
    [SerializeField] GameObject dayWorld;
    [SerializeField] GameObject nightWorld;
    //PArtículas
    [SerializeField] GameObject dayParticles;
    [SerializeField] GameObject nightParticles;
    
    //
    [SerializeField] GameObject lightSlider; //UI
    [SerializeField] GameObject player;

    [Header("Configuración de Iluminación")]
    [SerializeField] Light luzEntorno;
    [SerializeField] Light luzEntornoRefuerzo;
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

    //Para las luces baked
    public Texture2D[] darkLightmapDir, darkLightmapColor;
    public Texture2D[] brightLightmapDir, brightLightmapColor;

    private LightmapData[] darkLightmap, brightLightmap;

    //sonido
    [SerializeField] private EventReference palancaEvent;

    // Start is called before the first frame update
    void Start()
    {
        //isNight = false;
        //audioManager = GameObject.FindGameObjectWithTag("SoundM").GetComponent<AudioSource>();
        ActualizarMundo();

        List<LightmapData> dlightmap=new List<LightmapData>();

        for (int i = 0; i <darkLightmapDir.Length; i++)
        {
            LightmapData lmdata=new LightmapData();

            lmdata.lightmapDir= darkLightmapDir[i];
            lmdata.lightmapColor = darkLightmapColor[i];

            dlightmap.Add(lmdata);
        }

        darkLightmap=dlightmap.ToArray();


        List<LightmapData> blightmap = new List<LightmapData>();

        for (int i = 0; i < brightLightmapDir.Length; i++)
        {
            LightmapData lmdata = new LightmapData();

            lmdata.lightmapDir = brightLightmapDir[i];
            lmdata.lightmapColor = brightLightmapColor[i];

            blightmap.Add(lmdata);
        }

        brightLightmap = blightmap.ToArray();

    }


    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("DayZone") && isNight)
        {
            dayParticles.SetActive(true);
            dayParticles.GetComponent<ParticleSystem>().Play();
            isNight = false;
            ActualizarMundo();
        }

        if (other.CompareTag("NightZone") && !isNight)
        {
            nightParticles.SetActive(true);
            nightParticles.GetComponent<ParticleSystem>().Play();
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
        if (luzEntorno != null && luzEntornoRefuerzo!=null)
        {
            luzEntorno.color = isNight ? colorNoche : colorDia;
            luzEntornoRefuerzo.color = isNight ? colorNoche : colorDia;
        }

        // 3. Cambiar el Skybox
        if (isNight && skyboxNoche != null)
        {
            RenderSettings.skybox = skyboxNoche;
            LightmapSettings.lightmaps=darkLightmap;
        }
        else if (!isNight && skyboxDia != null)
        {
            RenderSettings.skybox = skyboxDia;
            LightmapSettings.lightmaps = brightLightmap;
        }

        RuntimeManager.PlayOneShot(palancaEvent, transform.position);

        // 4. Forzar a Unity a actualizar la iluminación ambiental (opcional pero recomendado)
        DynamicGI.UpdateEnvironment();
    }
}
