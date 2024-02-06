using System.Collections;
using System.Threading;
using UnityEngine;
using UnityEngine.UI;

public class TutorialScript : MonoBehaviour
{
    public Transform player;
    public Vector3 startPosition;
    public GameObject dresser;

    public Text moveTutorialText;
    public Text moveToDresserText;
    public Text interactText;
    public Text startGameText;

    public bool playerMoved;
    public bool movedToDresser;
    public bool doorOpened;
    public bool gameStarted;

    public Transform startGameLocation;
    public Vector3 teleportPosition = new Vector3(-4, 1.27f, -5);

    public AudioBox audioBox;


    private void Start()
    {
        moveTutorialText.gameObject.SetActive(true);
        moveToDresserText.gameObject.SetActive(false);
        interactText.gameObject.SetActive(false);
        startGameText.gameObject.SetActive(false);

        startPosition = player.position;
    }


    public void Update()
    {
        if (!playerMoved)
        {
            if (player.position != startPosition)
            {
                playerMoved = true;
                moveTutorialText.gameObject.SetActive(false);
                moveToDresserText.gameObject.SetActive(true);
            }
        } 

        if (!movedToDresser)
        {
            float dist = Vector3.Distance(player.position, dresser.transform.position);

            if (dist <= 6)
            {
                movedToDresser = true;
                moveToDresserText.gameObject.SetActive(false);
                interactText.gameObject.SetActive(true);
            }
        }

        

        
    }

    public void DoorOpened()
    {
        if (!doorOpened)
        {
            interactText.gameObject.SetActive(false);
            startGameText.gameObject.SetActive(true);
            doorOpened = true;
        }
       
    }

    public void StartGame()
    {
        if (!gameStarted)
        {
            startGameText.gameObject.SetActive(false);
            gameStarted = true;
        }

        CharacterController controller = player.GetComponent<CharacterController>();
        if (controller != null)
        {
            // Disable the Character Controller
            controller.enabled = false;

            // Set the player's position and rotation
            player.position = teleportPosition;

            // Re-enable the Character Controller
            controller.enabled = true;

            audioBox.PromptToSpeech("Now when the game starts, I want the player to hear a greeting message. " +
                "The answers(with tone, context etc.) should seem like: \"HEY, you finally woke up, but all the " +
                "doors are locked hahaha. You should solve some puzzles about blockchain technology to escape but " +
                "since you never learned things about it I doubt it. Lets see if you can do it\". Give me just the " +
                "greetings message without any extra sentences. The greetings should be short and concise. Max 3 sentences.");
        }
        else
        {
            // Fallback in case there is no Character Controller
            player.position = teleportPosition;
        }

    }
}

