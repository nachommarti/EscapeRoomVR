using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class DresserDoorScript : XRSimpleInteractable
{
    public Animator openandclose;
    public bool open;
    public Transform Player;
    public float interactionDistance = 6f;
    private bool enable = false;

    public GameObject dresser;

    public TutorialScript TutorialScript;

    void Start()
    {
        open = false;
    }

    /*
    void OnMouseOver()
    {
        {
            if (Player)
            {
                float dist = Vector3.Distance(Player.position, transform.position);
                if (dist < interactionDistance)
                {
                    if (open == false)
                    {
                        if (Input.GetMouseButtonDown(0))
                        {
                            StartCoroutine(opening());
                        }
                    }
                    else
                    {
                        if (open == true)
                        {
                            if (Input.GetMouseButtonDown(0))
                            {
                                StartCoroutine(closing());
                            }
                        }

                    }

                }
            }

        }
    }*/


    protected override void OnSelectEntered(SelectEnterEventArgs args)
    {
        base.OnSelectEntered(args);

        enable = !enable;
        float dist = Vector3.Distance(Player.position, dresser.transform.position);
        if (dist <= interactionDistance)
        {
            if (enable == true)
            {
                StartCoroutine(opening());
                TutorialScript.DoorOpened();
            }
            else
            {
                StartCoroutine(closing());
            }
        }
    }

    IEnumerator opening()
    {
        print("you are opening the door");
        openandclose.Play("Opening");
        open = true;
        yield return new WaitForSeconds(.5f);
    }

    IEnumerator closing()
    {
        print("you are closing the door");
        openandclose.Play("Closing");
        open = false;
        yield return new WaitForSeconds(.5f);
    }

}
