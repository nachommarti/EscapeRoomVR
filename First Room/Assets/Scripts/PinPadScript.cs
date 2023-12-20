using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PinPadScript : MonoBehaviour
{
    public GameObject textBoxPrefab;
    public AudioClip errorSound;

    private string correctPin = "231465";

    // Start is called before the first frame update
    private void OnMouseDown()
    {
        GameObject textBox = Instantiate(textBoxPrefab, transform.position + Vector3.up, Quaternion.identity);
        InputField inputField = textBox.GetComponentInChildren<InputField>();

        // Set up the function to be called when the TextBox input is submitted
        inputField.onEndEdit.AddListener(delegate { CheckPin(inputField.text, textBox); });
    }

    // Update is called once per frame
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
