using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LeafRandomizer : MonoBehaviour
{
    [SerializeField] List<GameObject> hojas; // hasta 9 hojas posibles
    public int numeroHojas;

    void Awake()
    {
        GenerarHojas();
    }

    void GenerarHojas()
    {
        // número aleatorio entre 1 y 9
        numeroHojas = Random.Range(1, 10);

        for (int i = 0; i < hojas.Count; i++)
        {
            hojas[i].SetActive(i < numeroHojas);
        }
    }
}
