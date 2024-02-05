using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.XR.Interaction.Toolkit;
using System.Collections.Generic;

public class PinpadInteraction : XRSimpleInteractable
{
    public GameObject pinInputCanvas;
    public TMP_InputField pinInputField;
    public DoorOpening doorController;

    public AudioClip errorSound;

    public List<int> inputPasswordList = new List<int>();

    private string correctPin = "231465"; 

    private void Start()
    {
        pinInputCanvas.SetActive(false);
        pinInputField.onValueChanged.AddListener(OnPinValueChanged);
    }
    /*
    private void OnMouseDown()
    {
        pinInputPanel.SetActive(true);
        pinInputField.ActivateInputField();
    }*/

    public void PlayerNumberEntry(int number)
    {
        if(inputPasswordList.Count >= 6) 
        {
            return;
        }

        inputPasswordList.Add(number);

        UpdateDisplay();
    }

    private void UpdateDisplay()
    {
        pinInputField.text = null;

        for(int i = 0; i < inputPasswordList.Count; i++)
        {
            pinInputField.text += inputPasswordList[i];
        }
    }

    public void DeleteEntry()
    {
        if (inputPasswordList.Count <= 0)
        {
            return;
        }

        inputPasswordList.RemoveAt(inputPasswordList.Count - 1);

        UpdateDisplay();
    }

    protected override void OnSelectEntered(SelectEnterEventArgs args)
    {
        base.OnSelectEntered(args);

        pinInputCanvas.SetActive(true);
        pinInputField.ActivateInputField();
    }

    private void OnPinValueChanged(string newValue)
    {
        if (newValue.Length == 6)
        {
            CheckEnteredPin(newValue);
        }
    }

    private void CheckEnteredPin(string enteredPin)
    {
        if (enteredPin == correctPin)
        {
            Debug.Log("Correct PIN! Door opens or other actions...");
            doorController.OpenDoor();
            // GPT saying “That one was easy, but now you need to look for the info!”

        }
        else
        {
            Debug.Log("Incorrect PIN! Display a message or take other actions...");
            AudioSource.PlayClipAtPoint(errorSound, transform.position);
            // Clear the input field for retry
            pinInputField.text = "";
            inputPasswordList.Clear();
        }
        ClosePinInputPanel(); // Close panel whether PIN is correct or not
    }

    public void ClosePinInputPanel()
    {
        pinInputCanvas.SetActive(false);
    }
}