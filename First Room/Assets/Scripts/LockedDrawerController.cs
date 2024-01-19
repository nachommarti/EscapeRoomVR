using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LockedDrawerController : MonoBehaviour
{
    public Animator pull_01;
    public bool open;
    public Transform Player;
    public GameObject key;
    public AudioClip lockedSound;

    void Start()
    {
        open = false;
    }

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
                    }

                }
            }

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
