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

    [SerializeField] Light luzEntorno;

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
    }
}
