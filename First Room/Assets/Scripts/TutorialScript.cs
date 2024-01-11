using System.Collections;
using System.Threading;
using UnityEngine;
using UnityEngine.UI;

public class TutorialScript : MonoBehaviour
{
    public Text moveTutorialText;
    public Text interactTutorialText;

    private bool messageChanged = false;

    private void Start()
    {
        moveTutorialText.gameObject.SetActive(false);
        interactTutorialText.gameObject.SetActive(false);

        ShowMoveTutorial();
    }

    public void ShowMoveTutorial()
    {
        moveTutorialText.gameObject.SetActive(true);
    }

    public IEnumerator ShowInteractTutorial()
    {
        if (!messageChanged)
        {
            yield return new WaitForSeconds(5f);
            //Debug.Log("Slept");
            moveTutorialText.gameObject.SetActive(false);
            interactTutorialText.gameObject.SetActive(true);
            messageChanged = true;
        }
    }
}

