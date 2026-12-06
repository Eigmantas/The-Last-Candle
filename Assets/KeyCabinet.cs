using UnityEngine;

public class KeyCabinet : MonoBehaviour
{
    private bool canOpen = false;

    void Update()
    {
        if (canOpen && Input.GetKeyDown(KeyCode.E))
        {
            GameProgress.hasKey = true;
            Debug.Log("Got the key");
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player")) canOpen = true;
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player")) canOpen = false;
    }
}