using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.XR.Interaction.Toolkit;

public class PinpadInteraction : XRSimpleInteractable
{
    public GameObject pinInputPanel;
    public TMP_InputField pinInputField;
    public DoorOpening doorController;

    public AudioClip errorSound;

    private string correctPin = "231465"; 

    private void Start()
    {
        pinInputPanel.SetActive(false);
        pinInputField.onValueChanged.AddListener(OnPinValueChanged);
    }
    /*
    private void OnMouseDown()
    {
        pinInputPanel.SetActive(true);
        pinInputField.ActivateInputField();
    }*/

    protected override void OnSelectEntered(SelectEnterEventArgs args)
    {
        base.OnSelectEntered(args);

        pinInputPanel.SetActive(true);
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
        }
        ClosePinInputPanel(); // Close panel whether PIN is correct or not
    }

    public void ClosePinInputPanel()
    {
        pinInputPanel.SetActive(false);
    }
}