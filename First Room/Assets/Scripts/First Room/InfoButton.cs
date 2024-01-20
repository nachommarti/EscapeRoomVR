using UnityEngine;
using UnityEngine.Networking;
using System.Collections;

public class InfoButton : MonoBehaviour
{
    private string apiURL = "https://api.openai.com/v1/chat/completions";
    private string apiKey = "YOUR_API_KEY";

    public Transform playerTransform;
    private float timeCounter = 0f;
    private float interval = 10f;

    [System.Serializable]
    public class Message
    {
        public string role;
        public string content;
    }

    [System.Serializable]
    public class ChatRequestData
    {
        public string model = "gpt-3.5-turbo";
        public Message[] messages;
    }

    [System.Serializable]
    public class ChatResponseData
    {
        public Choice[] choices;
    }

    [System.Serializable]
    public class Choice
    {
        public Message message;
    }
    
    public void OnMouseDown()
    {
        Debug.Log("Button clicked!");
        StartCoroutine(SendRequestToChatGPT("Explain me the blockchain technology in 3 sentences."));
    }

    /*void Update()
    {

        timeCounter += Time.deltaTime;


        // is player near
        if (timeCounter >= interval &&
            playerTransform.position.x > 2.5 &&
            playerTransform.position.x < 5 &&
            playerTransform.position.z > -12 &&
            playerTransform.position.z < -7)
        {
            StartCoroutine(SendRequestToChatGPT("Explain me the blockchain technology in 3 sentences."));
            timeCounter= 0f;
        }
    }*/

    public void isPlayerNear()
    {

    }

    IEnumerator SendRequestToChatGPT(string userMessage)
    {
        ChatRequestData requestData = new ChatRequestData
        {
            messages = new Message[]
            {
                new Message { role = "system", content = "You are a helpful assistant." },
                new Message { role = "user", content = userMessage }
            }
        };

        string json = JsonUtility.ToJson(requestData);
        Debug.Log("Request JSON: " + json);

        using (UnityWebRequest webRequest = new UnityWebRequest(apiURL, "POST"))
        {
            byte[] jsonToSend = new System.Text.UTF8Encoding().GetBytes(json);
            webRequest.uploadHandler = (UploadHandler)new UploadHandlerRaw(jsonToSend);
            webRequest.downloadHandler = (DownloadHandler)new DownloadHandlerBuffer();
            webRequest.SetRequestHeader("Content-Type", "application/json");
            webRequest.SetRequestHeader("Authorization", "Bearer " + apiKey);

            yield return webRequest.SendWebRequest();

            if (webRequest.isNetworkError || webRequest.isHttpError)
            {
                Debug.LogError("Error: " + webRequest.error);
                Debug.LogError("Response Code: " + webRequest.responseCode);
                Debug.LogError("Response Body: " + webRequest.downloadHandler.text);
            }
            else
            {
                string responseJson = webRequest.downloadHandler.text;
                Debug.Log("Response: " + responseJson);

                var responseObject = JsonUtility.FromJson<ChatResponseData>(responseJson);
                string assistantMessage = responseObject.choices[0].message.content;
                Debug.Log(assistantMessage);
            }
        }
    }
}
