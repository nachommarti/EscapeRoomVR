using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PostItScript : MonoBehaviour
{
    public GameObject postItPicked;
    public RawImage postItImage;

    void Start()
    {
        postItPicked = null;
    }

    private void OnMouseDown()
    {
        if (postItPicked == null)
        {
            postItPicked = gameObject;
            postItPicked.SetActive(false);
            postItImage.gameObject.SetActive(true);

            Renderer renderer = postItPicked.GetComponent<Renderer>();

            if (renderer != null && renderer.material != null)
            {
                postItImage.texture = renderer.material.mainTexture;
            }
        }
        else
        {
            // GPT saying "You should drop the post-it you're holding now"
        }
    }
}
