using UnityEngine;
using UnityEngine.SceneManagement;

public class DoorPortal : MonoBehaviour
{
    public string nextScene;
    public bool isDeathDoor;
    public bool isEscapeDoor;

    [Header("Timer Settings")]
    public float gameTime = 120f; // 120 seconds = 2 minute

    private bool canEnter;
    private string message = "";
    private static bool escaped = false;
    private static bool failed = false;
    private static float timeRemaining = -1f;
    private static int lastFrameChecked = -1; // Prevents multiple doors from ticking at once

    void Start()
    {
        if (timeRemaining < 0)
        {
            timeRemaining = gameTime;
        }
    }

    void Update()
    {
        if (escaped || failed) return;

        // Count down ONLY ONCE per frame, even with multiple doors in the scene
        if (Time.frameCount != lastFrameChecked)
        {
            lastFrameChecked = Time.frameCount;

            if (timeRemaining > 0)
            {
                timeRemaining -= Time.deltaTime;
            }
            else
            {
                timeRemaining = 0;
                failed = true;
            }
        }

        if (canEnter && (Input.GetKeyDown(KeyCode.E) || Input.GetKeyDown(KeyCode.W)))
        {
            if (isDeathDoor)
            {
                SceneManager.LoadScene("SampleScene");
            }
            else if (isEscapeDoor)
            {
                if (GameProgress.hasKey)
                {
                    escaped = true;
                }
                else
                {
                    message = "Door Locked";
                }
            }
            else
            {
                SceneManager.LoadScene(nextScene);
            }
        }
    }

    void OnGUI()
    {
        // 1. Show Room and Key in top-left corner
        GUI.Label(new Rect(20, 20, 200, 25), "Room: " + SceneManager.GetActiveScene().name);
        GUI.Label(new Rect(20, 45, 200, 25), "Key: " + (GameProgress.hasKey ? "Yes" : "No"));

        // 2. Show Timer in top-right corner
        GUIStyle timerStyle = new GUIStyle(GUI.skin.label) { fontSize = 25, alignment = TextAnchor.UpperRight };
        GUI.Label(new Rect(Screen.width - 220, 20, 200, 40), "Time: " + Mathf.CeilToInt(timeRemaining) + "s", timerStyle);

        // 3. Show "Door Locked" in the middle of the screen
        if (message != "" && !escaped && !failed)
        {
            GUIStyle textStyle = new GUIStyle(GUI.skin.label) { fontSize = 35, alignment = TextAnchor.MiddleCenter };
            GUI.Label(new Rect(0, Screen.height / 2 - 50, Screen.width, 100), message, textStyle);
        }

        // 4. Show Win or Fail Screen & Play Again Button
        if (escaped || failed)
        {
            GUI.Box(new Rect(0, 0, Screen.width, Screen.height), "");
            
            GUIStyle endStyle = new GUIStyle(GUI.skin.label) { fontSize = 50, alignment = TextAnchor.MiddleCenter };
            string endText = escaped ? "You Escaped!" : "You Failed!";
            GUI.Label(new Rect(0, Screen.height / 2 - 80, Screen.width, 100), endText, endStyle);

            if (GUI.Button(new Rect(Screen.width / 2 - 100, Screen.height / 2 + 20, 200, 50), "Play Again"))
            {
                escaped = false;
                failed = false;
                timeRemaining = gameTime;
                GameProgress.hasKey = false;
                SceneManager.LoadScene("SampleScene");
            }
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player")) canEnter = true;
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            canEnter = false;
            message = "";
        }
    }
}