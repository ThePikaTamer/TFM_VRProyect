using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShuffleFountain : MonoBehaviour
{
    // Arrastra aquí tus 3 objetos desde la jerarquía
    public List<Transform> objetos;

    void Awake()
    {
        CambiarPosiciones();
    }

    void CambiarPosiciones()
    {
        // 1. Guardamos las posiciones actuales en una lista
        List<Vector3> posicionesOriginales = new List<Vector3>();
        foreach (Transform t in objetos)
        {
            posicionesOriginales.Add(t.position);
        }

        // 2. Barajamos la lista de posiciones (Algoritmo Fisher-Yates)
        for (int i = 0; i < posicionesOriginales.Count; i++)
        {
            Vector3 temp = posicionesOriginales[i];
            int randomIndex = Random.Range(i, posicionesOriginales.Count);
            posicionesOriginales[i] = posicionesOriginales[randomIndex];
            posicionesOriginales[randomIndex] = temp;
        }

        // 3. Asignamos las nuevas posiciones barajadas a los objetos
        for (int i = 0; i < objetos.Count; i++)
        {
            objetos[i].position = posicionesOriginales[i];
        }
    }
}
