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

    private string correctPin = "312465"; 

    public AudioBox audioBox;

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

            audioBox.PromptToSpeech("Now the player could solve the puzzle in the first room and could reach to the second room. But the puzzle in the second room is more complex." +
                "You should congratulate him and show that you are suprised he could solve it so fast, but he should be aware of the puzzle in the second room." +
                "The message should be like 'WOW, you really solved it. Appearently the blockchain technology is not that hard to learn, ha? But now, let's see if you can solve more complex puzzles, hahaha!" +
                "Give just a message like that. Not any extra sentences. The message should be short and concise. Max 5 sentences. Can be shorter though. You can impress me.");

        }
        else
        {
            Debug.Log("Incorrect PIN! Display a message or take other actions...");
            AudioSource.PlayClipAtPoint(errorSound, transform.position);
            pinInputField.text = "";
            inputPasswordList.Clear();
        }
        ClosePinInputPanel(); 
    }

    public void ClosePinInputPanel()
    {
        pinInputCanvas.SetActive(false);
    }
}