using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class FillBottleSistem : MonoBehaviour
{
    [SerializeField] Slider fillSlider;
    [SerializeField] float currentWater;
    [SerializeField] float maxWater;

    public ParticleSystem waterParticles;

    public bool correctDrink;

    // Start is called before the first frame update
    void Start()
    {
        maxWater = 5;
        currentWater = 0;
        correctDrink = false;
    }

    // Update is called once per frame
    void Update()
    {
        
    }


    private void OnParticleCollision(GameObject other)
    {
        if (other.tag == "Water")
        {
            currentWater++;
            fillSlider.value = currentWater;

            if (currentWater >= maxWater)
            {
                currentWater = fillSlider.maxValue;
                this.gameObject.GetComponent<FillBottleSistem>().enabled = false;
                correctDrink = false;
            }
        }

        if (other.tag == "Wine")
        {
            currentWater++;
            fillSlider.value = currentWater;

            if (currentWater >= maxWater)
            {
                currentWater = fillSlider.maxValue;
                this.gameObject.GetComponent<FillBottleSistem>().enabled = false;
                correctDrink=true;
            }
        }
    }
}
