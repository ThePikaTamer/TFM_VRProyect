using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class TypewritingEffect : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI textUI;
    [SerializeField] private float timePerChar = 0.05f;

    private Coroutine corrutinaActual;

    // Esta es la función pública que llamarán los otros scripts
    public void EscribirTexto(string nuevoTexto)
    {
        // Si ya había un texto escribiéndose, lo paramos para no superponerlos
        if (corrutinaActual != null)
        {
            StopCoroutine(corrutinaActual);
        }

        corrutinaActual = StartCoroutine(RutinaEscribir(nuevoTexto));
    }

    private IEnumerator RutinaEscribir(string texto)
    {
        textUI.text = texto;
        textUI.maxVisibleCharacters = 0;

        // Vamos revelando los caracteres uno a uno
        for (int i = 0; i <= texto.Length; i++)
        {
            textUI.maxVisibleCharacters = i;
            yield return new WaitForSeconds(timePerChar);
        }
    }
}
