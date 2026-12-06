using UnityEngine;

public class KeyCabinet : MonoBehaviour
{
    private bool canOpen = false;
    private string message = "";

    void Update()
    {
        if (canOpen && (Input.GetKeyDown(KeyCode.E) || Input.GetKeyDown(KeyCode.W)))
        {
            GameProgress.hasKey = true;
            message = "Picked up the key!";
        }
    }

    void OnGUI()
    {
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
        if (other.CompareTag("Player")) canOpen = true;
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            canOpen = false;
            message = ""; // Clears the message when you walk away
        }
    }
}