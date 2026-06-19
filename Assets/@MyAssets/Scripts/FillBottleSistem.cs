using System.Collections;
using System.Collections.Generic;
using FMODUnity;
using UnityEngine;
using UnityEngine.UI;

public class FillBottleSistem : MonoBehaviour
{
    [SerializeField] public Slider fillSlider;
    [SerializeField] float currentWater;
    [SerializeField] float maxWater = 5f;

    [SerializeField] Image fillImageColor;

    private bool isFull = false;
    public bool correctDrink;

    [SerializeField] private EventReference correctEvent;

    // Start is called before the first frame update
    void Start()
    {
        currentWater = 0;
        fillSlider.maxValue = maxWater;
        fillSlider.value = 0;
        correctDrink = false;
    }

    // Update is called once per frame
    void Update()
    {
        
    }


    private void OnParticleCollision(GameObject other)
    {
        //Debug.Log("He chocado con algo llamado: " + other.name + " que tiene el Tag: " + other.tag);

        if (isFull) return; // Si ya está lleno, no procesamos más

        if (other.CompareTag("Water") || other.CompareTag("Wine") || other.CompareTag("Cola"))
        {
            // Aumentamos el líquido (puedes usar un valor menor a 1 si se llena muy rápido)
            currentWater += 0.1f;
            fillSlider.value = currentWater;

            if(other.CompareTag("Wine"))
            {
                fillImageColor.color = Color.yellow;
            }
            else if(other.CompareTag("Water"))
            {
                fillImageColor.color = Color.blue;
            }
            else
            {
                fillImageColor.color = Color.red;
            }

            if (currentWater >= maxWater)
            {
                RuntimeManager.PlayOneShot(correctEvent, transform.position);

                currentWater = maxWater;
                isFull = true;

                // Determinamos si es la bebida correcta
                correctDrink = other.CompareTag("Wine");

                //Debug.Log("Botella llena. ¿Es correcto?: " + correctDrink);

                // En lugar de desactivar el script, usamos el bool isFull
                // o puedes desactivarlo así: this.enabled = false;
            }
        }
    }
}
