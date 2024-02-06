using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class LockedDrawerController : XRSimpleInteractable //MonoBehaviour
{
    public Animator pull_01;
    bool open;
    bool hasBeenOpened;
    public Transform Player;
    public GameObject key;
    public AudioClip lockedSound;
    private bool enable = false;

    public AudioBox audioBox;

    void Start()
    {
        open = false;
        hasBeenOpened = false;
    }

    /*
    void OnMouseDown()
    {
        {
            if (Player)
            {
                float dist = Vector3.Distance(Player.position, transform.position);
                if (dist < 5)
                {
                    if (!key.activeSelf)
                    {
                        print("object name");
                        if (open == false)
                        { 
                            if (!hasBeenOpened)
                            {
                                // GPT saying smth like "How did you find out!"
                                hasBeenOpened = true;
                            }
                            StartCoroutine(opening());
                        }
                        else
                        {
                            if (open == true)
                            {
                                StartCoroutine(closing());
                            }

                        }
                    } 
                    else
                    {
                        AudioSource.PlayClipAtPoint(lockedSound, transform.position);
                        // GPT saying "That seems locked for now"
                    }

                }
            }

        }

    }*/

    protected override void OnSelectEntered(SelectEnterEventArgs args)
    {
        base.OnSelectEntered(args);

        enable = !enable;
        if (!key.activeSelf) 
        {
            if (enable == true)
            {
                StartCoroutine(opening());
            }
            else
            {
                StartCoroutine(closing());
            }
        }
        else
        {
            AudioSource.PlayClipAtPoint(lockedSound, transform.position);
            // GPT saying "That seems locked for now"
            audioBox.TextToSpeech("Oh, I guess you are missing something to open the drawer.");
        }

    }

    IEnumerator opening()
    {
        print("you are opening the door");
        pull_01.Play("openpull_01");
        open = true;
        yield return new WaitForSeconds(.5f);
    }

    IEnumerator closing()
    {
        print("you are closing the door");
        pull_01.Play("closepush_01");
        open = false;
        yield return new WaitForSeconds(.5f);
    }
}
