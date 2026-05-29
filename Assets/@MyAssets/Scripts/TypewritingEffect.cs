using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class TypewritingEffect : MonoBehaviour
{
    [SerializeField] private string textToShow; //cambiar a que coja lo del json? o lo del otro script
    [SerializeField] private TextMeshProUGUI textUI;
    [SerializeField] private float time;

    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine(nameof(ShowTextAddingChar));
    }

    IEnumerator showText()
    {
        textUI.text=textToShow;
        textUI.maxVisibleCharacters=0;

        foreach(char c in textToShow)
        {
            textUI.maxVisibleCharacters++;
            yield return new WaitForSeconds(time);
        }
    }


    IEnumerator ShowTextAddingChar()
    {
        textUI.text = "";

        foreach(char c in textToShow)
        {
            textUI.text += c;
            yield return new WaitForSeconds(time);
        }
    }
}
