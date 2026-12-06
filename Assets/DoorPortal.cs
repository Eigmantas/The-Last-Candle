using UnityEngine;
using UnityEngine.SceneManagement;

public class DoorPortal : MonoBehaviour
{
    public string nextScene;
    public bool isDeathDoor = false;
    public bool isEscapeDoor = false;

    private bool canEnter = false;
    private string message = "";

    void Update()
    {
        if (canEnter && (Input.GetKeyDown(KeyCode.E) || Input.GetKeyDown(KeyCode.W)))
        {
            if (isDeathDoor)
            {
                GameProgress.hasKey = false;
                SceneManager.LoadScene("SampleScene");
            }
            else if (isEscapeDoor)
            {
                if (GameProgress.hasKey)
                {
                    message = "You Escaped!";
                    GameProgress.hasKey = false;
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
        // 1. Shows current scene name in the top-left corner
        GUI.Label(new Rect(20, 20, 300, 30), "Room: " + SceneManager.GetActiveScene().name);

        // 2. Shows "Door Locked" or "You Escaped!" right in the middle of the screen
        if (message != "")
        {
            GUIStyle style = new GUIStyle(GUI.skin.label);
            style.fontSize = 40;
            style.alignment = TextAnchor.MiddleCenter;
            GUI.Label(new Rect(0, Screen.height / 2 - 50, Screen.width, 100), message, style);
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
            message = ""; // Clears the message when you walk away
        }
    }
}