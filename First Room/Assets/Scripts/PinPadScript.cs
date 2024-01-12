using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PinPadScript : MonoBehaviour
{
    public GameObject textBoxPrefab;
    public AudioClip errorSound;
    public Transform Player;

    private string correctPin = "231465";

    private void OnMouseDown()
    {
        Debug.Log("Mouse over pinpad");

        if (Player)
        {
            float dist = Vector3.Distance(Player.position, transform.position);
            if (dist < 15)
            {
                GameObject textBox = Instantiate(textBoxPrefab, transform.position + Vector3.up, Quaternion.identity);
                InputField inputField = textBox.GetComponentInChildren<InputField>();

                // Check if the InputField is found
                if (inputField != null)
                {
                    // Set up the function to be called when the TextBox input is submitted
                    inputField.onEndEdit.AddListener(delegate { CheckPin(inputField.text, textBox); });
                }
                else
                {
                    Debug.LogError("InputField not found in textBoxPrefab structure.");
                }
            }
        }
        
    }

    private void CheckPin(string input, GameObject textBox)
    {
        if (input == correctPin)
        {
            // You can add your door opening logic here
        }
        else
        {
            AudioSource.PlayClipAtPoint(errorSound, transform.position);
            Destroy(textBox);
        }
    }
}