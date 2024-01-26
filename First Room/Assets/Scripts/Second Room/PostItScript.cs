using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PostItScript : MonoBehaviour
{
    public RawImage postItImage;
    public Text postItText;

    void Start()
    {
        postItImage.gameObject.SetActive(false);
        postItText.gameObject.SetActive(false);
    }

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
        } /*
        else
        {
            // GPT saying "You should drop the post-it you're holding now"
        } */
    }

    private void Update()
    {
        if (PostItManager.currentPostIt == gameObject) 
        {
            if (!PostItManager.postItOnHand)
            {
                PostItManager.postItOnHand = true;
                Debug.Log("Post-it on hand!");
            }
            else
            {
                if (Input.GetMouseButtonDown(0))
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
                }
            }
        }

    }
}
