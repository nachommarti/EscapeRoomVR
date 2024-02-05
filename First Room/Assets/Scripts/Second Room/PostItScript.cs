using System.Collections;
using System.Collections.Generic;
using UnityEngine.XR;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit;
using Unity.VisualScripting;

public class PostItScript : XRSimpleInteractable //MonoBehaviour
{
    public RawImage postItImage;
    public Text postItText;
    InputDevice device;
    public bool triggerButton;
    private float cooldownTime = 1.0f;
    private float lastInteractionTime = -1.0f; 

    void Start()
    {
        postItImage.gameObject.SetActive(false);
        postItText.gameObject.SetActive(false);
        InitializeDevice();
    }

    /*
    private void OnMouseDown()
    {
        if (PostItManager.currentPostIt == null)
        {
            Debug.Log("Post-it picked!");
            PostItManager.currentPostIt = gameObject;
            GetComponent<MeshRenderer>().enabled = false;
            postItImage.gameObject.SetActive(true);
            postItText.gameObject.SetActive(true);

            Renderer renderer = gameObject.GetComponent<Renderer>();

            if (renderer != null && renderer.material != null)
            {
                postItImage.texture = renderer.material.mainTexture;
            }
        }
        else
        {
            // GPT saying "You should drop the post-it you're holding now"
        } 
    } */

    protected override void OnSelectEntered(SelectEnterEventArgs args)
    {
        base.OnSelectEntered(args);

        if (PostItManager.currentPostIt == null)
        {
            Debug.Log("Post-it picked!");
            PostItManager.currentPostIt = gameObject;
            GetComponent<MeshRenderer>().enabled = false;
            postItImage.gameObject.SetActive(true);
            postItText.gameObject.SetActive(true);

            Renderer renderer = gameObject.GetComponent<Renderer>();

            if (renderer != null && renderer.material != null)
            {
                postItImage.texture = renderer.material.mainTexture;
            }
        }
    }
    
    private void Update()
    {
        if (Time.time - lastInteractionTime < cooldownTime)
        {
            return;
        }

        if (PostItManager.currentPostIt == gameObject)
        {
            if (!PostItManager.postItOnHand)
            {
                PostItManager.postItOnHand = true;
                Debug.Log("Post-it on hand!");
                lastInteractionTime = Time.time;
            }
            else
            {
                //if (Input.GetMouseButtonDown(0))
                if (Input.GetMouseButtonDown(0) || (device.isValid && device.TryGetFeatureValue(CommonUsages.triggerButton, out triggerButton) && triggerButton))
                {
                    Debug.Log("Post-it dropped!");
                    postItImage.gameObject.SetActive(false);
                    postItText.gameObject.SetActive(false);
                    if (name == "Plane" || !PostItManager.placedOnCouch)
                    {
                        GetComponent<MeshRenderer>().enabled = true;
                    }
                    if (PostItManager.placedOnCouch) PostItManager.placedOnCouch = false;
                    PostItManager.postItOnHand = false;
                    PostItManager.currentPostIt = null;
                    lastInteractionTime = Time.time;
                }
            }
        }
    }

    void InitializeDevice()
    {
        var rightHandDevices = new List<InputDevice>();
        InputDevices.GetDevicesAtXRNode(XRNode.RightHand, rightHandDevices);

        if (rightHandDevices.Count == 1)
        {
            device = rightHandDevices[0];
            UnityEngine.Debug.Log(string.Format("Device name '{0}' with role '{1}'", device.name, device.role.ToString()));
        }
        else if (rightHandDevices.Count > 1)
        {
            UnityEngine.Debug.LogWarning("Found more than one right hand!");
        }
        else
        {
            UnityEngine.Debug.LogWarning("No right hand device found!");
        }
    }
}
