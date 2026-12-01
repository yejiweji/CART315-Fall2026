using UnityEngine;
using TMPro;
using System.Collections;

//pulls from Interactable.cs
public class ClockInteractable : Interactable
{
    // popup text on screen when looking at the clock
    public TextMeshProUGUI popupText;
    // time displayed
    public string currentTime = "3:00 AM";
    // how long the time is displayed for
    public float showDuration = 2.5f;

    //ClaudeAi aided to implement this portion 
    //tracks running timer so it can restart
    private Coroutine routine;

    //on click actions
    public override void Interact()
    {
        //stop timer if running, so double clicks dont clear text early
        if (routine != null) StopCoroutine(routine);
        routine = StartCoroutine(ShowTime());
    }

    // displays the time for a set duration, then clears the text
    IEnumerator ShowTime()
    {
        popupText.text = currentTime;
        yield return new WaitForSeconds(showDuration);
        popupText.text = "";
    }
}