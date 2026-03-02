using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DayStateChanger : MonoBehaviour
{
    [SerializeField] GameObject dayWorld;
    [SerializeField] GameObject nightWorld;
    //pueden no usarse
    [SerializeField] GameObject dayCharas;
    [SerializeField] GameObject nightCharas;
    //
    [SerializeField] GameObject lightSlider; //UI
    [SerializeField] GameObject player;

    public bool isNight = false;
    public bool canAct = true;

    //public AudioSource audioManager;
    //[SerializeField] AudioClip switchWorldClip;

    // Start is called before the first frame update
    void Start()
    {
        isNight = false;
        //ActualizarMundo();
        //audioManager = GameObject.FindGameObjectWithTag("SoundM").GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        // Pulsar E para cambiar de estado
        if (Input.GetKeyDown(KeyCode.E) && canAct)
        {
            StartCoroutine(CambiarMundo());
        }
    }

    IEnumerator CambiarMundo()
    {
        canAct = false; // bloqueamos acciones mientras dura el "cambio"

        //audioManager.PlayOneShot(switchWorldClip);

        /*if (!isNight)
            player.GetComponent<PlayerController>().GetAnimator().CrossFade("PutOnMask", 1.0f);
        else
            player.GetComponent<PlayerController>().GetAnimator().CrossFade("PutOffMask", 1.0f);*/

        yield return new WaitForSeconds(1f); // espera X segundos durante la animacion
        //la animación serán unos efectos y sonido

        // Actualizamos el mundo
        isNight = !isNight;
        ActualizarMundo();

        canAct = true; // desbloqueamos acciones
    }

    public void ActualizarMundo()
    {
        // Mundos
        nightWorld.SetActive(!isNight);
        dayWorld.SetActive(isNight);
    }
}
