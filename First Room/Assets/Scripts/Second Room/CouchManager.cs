using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CouchManager : MonoBehaviour
{
    public GameObject placed1;
    public GameObject placed2;
    public GameObject placed3;
    public DoorOpening doorController;

    private void Start()
    {
        placed1.SetActive(false);
        placed2.SetActive(false);
        placed3.SetActive(false);
    }

    private void OnMouseDown()
    {
        switch (PostItManager.currentPostIt.name)
        {
            case "Correct 1":
                placed1.SetActive(true);
                //PostItManager.currentPostIt.SetActive(false);
                break;

            case "Correct 2":
                placed2.SetActive(true);
                //PostItManager.currentPostIt.SetActive(false);
                break;

            case "Correct 3":
                placed3.SetActive(true);
                //PostItManager.currentPostIt.SetActive(false);
                break;

            default:
                // GPT saying "That doesn't seem right"
                break;
        }
    }

    private void Update()
    {
        if (placed1.activeSelf && placed2.activeSelf && placed3.activeSelf)
        {
            doorController.OpenDoor();
            // GPT saying smth like "What? How did you solve that!? Anyway, this is the real and final test!"
        }
    }
}
