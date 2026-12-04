using UnityEngine;
using TMPro;
using System.Collections;

// shows a line of text on screen, goes on the MessageText object
[RequireComponent(typeof(TextMeshProUGUI))]
public class MessageDisplay : MonoBehaviour
{
    // how long each message stays up
    public float showDuration = 2.5f;

    private TextMeshProUGUI messageText;
    private Coroutine routine;

    void Awake()
    {
        messageText = GetComponent<TextMeshProUGUI>();
        messageText.text = "";
    }

    // other scripts call this to show a message
    public void Show(string message)
    {
        // restart the timer if a message is already showing
        if (routine != null) StopCoroutine(routine);
        routine = StartCoroutine(ShowRoutine(message));
    }

    // displays the message for a set time, then clears it
    IEnumerator ShowRoutine(string message)
    {
        messageText.text = message;
        yield return new WaitForSeconds(showDuration);
        messageText.text = "";
    }
}