using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class CouchManager : XRSimpleInteractable //MonoBehaviour
{
    public GameObject placed1;
    public GameObject placed2;
    public GameObject placed3;
    public DoorOpening doorController;
    public GameObject bookImage;
    public AudioBox audioBox;

    private void Start()
    {
        placed1.SetActive(false);
        placed2.SetActive(false);
        placed3.SetActive(false);
    }

    /*
    private void OnMouseDown()
    {
        switch (PostItManager.currentPostIt.name)
        {
            case "Correct 1":
                placed1.SetActive(true);
                PostItManager.placedOnCouch = true;
                break;

            case "Correct 2":
                placed2.SetActive(true);
                PostItManager.placedOnCouch = true;
                break;

            case "Correct 3":
                placed3.SetActive(true);
                PostItManager.placedOnCouch = true;
                break;

            default:
                // GPT saying "That doesn't seem right"
                break;
        }
    }*/

    protected override void OnSelectEntered(SelectEnterEventArgs args)
    {
        base.OnSelectEntered(args);

        if(bookImage.activeSelf)
        {
            switch (PostItManager.currentPostIt.name)
            {
                case "Correct 1":
                    placed1.SetActive(true);
                    PostItManager.placedOnCouch = true;
                    break;

                case "Correct 2":
                    placed2.SetActive(true);
                    PostItManager.placedOnCouch = true;
                    break;

                case "Correct 3":
                    placed3.SetActive(true);
                    PostItManager.placedOnCouch = true;
                    break;

                default:
                    break;
            }
        }  else
        {
            audioBox.TextToSpeech("haha, you think you are so smart? Without solving the puzzle and learning about blockchain technology, you can't escape the room.");
        }
    }

    private void Update()
    {
        if (placed1.activeSelf && placed2.activeSelf && placed3.activeSelf)
        {
            doorController.OpenDoor();
            // GPT saying smth like "What? How did you solve that!? Congratulations! I'm sorry, this is all my mum allowed me to buy...
        }
    }
}
