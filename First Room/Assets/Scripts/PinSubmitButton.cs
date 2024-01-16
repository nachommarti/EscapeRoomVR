using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class PinSubmitButton : MonoBehaviour
{
    public TMP_InputField pinInputField;
    public PinpadInteraction pinpadInteraction;

    private string correctPin = "231465";

    public void SubmitPin()
    {
        string enteredPin = pinInputField.text;
        if (enteredPin == correctPin)
        {
            Debug.Log("Correct PIN entered");
            // Code to open the door
        }
        else
        {
            Debug.Log("Incorrect PIN");
            // Optionally, provide feedback to the player
        }
        pinpadInteraction.ClosePinInputPanel();
    }
}
