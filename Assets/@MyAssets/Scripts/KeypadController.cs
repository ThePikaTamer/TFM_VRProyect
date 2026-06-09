using System;
using System.Collections;
using System.Collections.Generic;
using FMODUnity;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

public class KeypadController : MonoBehaviour
{
    public List<int> correctPassword = new List<int>();
    public List<int> inputPasswordList = new List<int>();
    [SerializeField] private TMP_InputField codeDisplay;
    [SerializeField] private float resetTime = 2f;
    [SerializeField] private string successText;
    [Space(5f)]
    [Header("Keypad Entry Events")]
    public UnityEvent onCorrectPAssword;
    public UnityEvent onIncorrectPAssword;

    public bool allowMultipleActivations = false;
    private bool hasUsedCorrectCode = false;
    public bool HasUsedCorrectCode { get { return hasUsedCorrectCode; } }

    //codigo del eguzkilore
    [SerializeField] private LeafRandomizer redNumber;
    [SerializeField] private LeafRandomizer greenNumber;
    [SerializeField] private LeafRandomizer whiteNumber;

    //Sonidos
    [SerializeField] private EventReference correctEvent;
    [SerializeField] private EventReference errorEvent;
    [SerializeField] private EventReference keyPressEvent;

    void Start()
    {
        correctPassword.Clear();

        correctPassword.Add(redNumber.numeroHojas);
        correctPassword.Add(greenNumber.numeroHojas);
        correctPassword.Add(whiteNumber.numeroHojas);
    }


    public void UserNumberEntry(int selectedNum)
    {
        if (inputPasswordList.Count >= 3) //cambiar a 3 dígitos luego
            return;

        inputPasswordList.Add(selectedNum);
        //sonido tecla
        RuntimeManager.PlayOneShot(keyPressEvent, transform.position);

        UpdateDisplay();

        if (inputPasswordList.Count >= correctPassword.Count)
            CheckPassword();
    }

    private void CheckPassword()
    {
        for (int i = 0; i < correctPassword.Count; i++)
        {
            if(inputPasswordList[i] != correctPassword[i])
            {
                IncorrectPassword();
                return;
            }
        }

        correctPasswordGiven();
    }

    private void correctPasswordGiven()
    {
        if(allowMultipleActivations)
        {
            onCorrectPAssword.Invoke();
            StartCoroutine(ResetKeycode());
        }
        else if(!allowMultipleActivations && !hasUsedCorrectCode)
        {
            //sonido correcto
            RuntimeManager.PlayOneShot(correctEvent, transform.position);
            onCorrectPAssword.Invoke();
            hasUsedCorrectCode = true;
            codeDisplay.text = successText;
            StartCoroutine(removeKeyPad());
        }
    }

    private void IncorrectPassword()
    {
        //sonido incorrecto
        RuntimeManager.PlayOneShot(errorEvent, transform.position);
        onIncorrectPAssword.Invoke();
        StartCoroutine(ResetKeycode());
    }

    private void UpdateDisplay()
    {
        codeDisplay.text = null;
        for(int i = 0; i < inputPasswordList.Count; i++)
        {
            codeDisplay.text += inputPasswordList[i];
        }
    }

    public void DeleteEntry()
    {
        if (inputPasswordList.Count <= 0)
            return;

        var listPosition=inputPasswordList.Count-1;
        inputPasswordList.RemoveAt(listPosition);

        UpdateDisplay();
    }

    IEnumerator ResetKeycode()
    {
        yield return new WaitForSeconds(resetTime);

        inputPasswordList.Clear();
        codeDisplay.text = "Enter code...";
    }

    IEnumerator removeKeyPad()
    {
        yield return new WaitForSeconds(resetTime);
        
        this.gameObject.SetActive(false);//quitar la interfaz de la pantalla para que no moleste
    }
}
