using UnityEngine;
using TMPro;

public class gameManager : MonoBehaviour
{
    public GameObject[] bowlingPins;
    private int pinsLeft;
    private GameObject scoreText;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        scoreText = GameObject.Find("Score").gameObject;
    }

    // Update is called once per frame
    void Update()
    {
        int numberOfFallenPins = 0;
        for (int i = 0; i < bowlingPins.Length; i++)
        {
            BowlingPin pinScript = bowlingPins[i].GetComponent<BowlingPin>();
            if (pinScript.fallen)
            {
                numberOfFallenPins++;
            }
        }

        pinsLeft = bowlingPins.Length - numberOfFallenPins;

        if (pinsLeft == 0)
        {
            // wait for 2 seconds and then load the next scene
            Invoke("LoadNextScene", 1.5f);
        }

        scoreText.GetComponent<TMP_Text>().text = "Pins Left: " + pinsLeft;
    }

    public void LoadNextScene()
    {
        // Load the next scene in the build settings
        int currentSceneIndex = UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex;
        int nextSceneIndex = (currentSceneIndex + 1) % UnityEngine.SceneManagement.SceneManager.sceneCountInBuildSettings;
        UnityEngine.SceneManagement.SceneManager.LoadScene(nextSceneIndex);
    }

    public void RestartScene()
    {
        // Reload the current scene
        int currentSceneIndex = UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex;
        UnityEngine.SceneManagement.SceneManager.LoadScene(currentSceneIndex);
    }
}
