using UnityEngine;
using TMPro;
using System.Collections;

//pulls from Interactable.cs
public class ClockInteractable : Interactable
{
    // popup text on screen when looking at the clock
    public TextMeshProUGUI popupText;
    // how long the time is displayed for
    public float showDuration = 2.5f;

//ClaudeAi assisted throughout code below esp Coroutine

    [Header("Time creep")]
    //what time the clock starts at (military time)
    public int startHour = 23;
    // the clock can never go past this many minutes after the start (359 = 4:59 AM)
    public int maxMinutesPassed = 359;
    // how much of the remaining time to progress when clock is clicked (0.025 = 2.5% of remaining time)
    [Range(0.005f, 0.2f)] public float creepFraction = 0.025f;
    public bool advanceOnClick = true;

    private int minutesPassed = 0;
    
    //tracks running timer so it can restart
    private Coroutine routine;

    //on click actions
    public override void Interact()
    {
        //stop timer if running, so double clicks dont clear text early
        if (routine != null) StopCoroutine(routine);
        routine = StartCoroutine(ShowTime());
    }

    public void AdvanceTime()
    {
        //how much time left before clock hits limit
        int remaining = maxMinutesPassed - minutesPassed;
        // move a fraction of time left, at least 1min
        int step = Mathf.Max(1, Mathf.RoundToInt(remaining * creepFraction));
        // never go past the max time
        minutesPassed = Mathf.Min(minutesPassed + step, maxMinutesPassed);
    }

    //turns minutesPassed into text
    string GetTimeString()
    {
        //total minutes since midnight, wrapped around 24 hours
        int total = (startHour * 60 + minutesPassed) % 1440;
        int hour24 = total / 60;
        int minute = total % 60;

        string ampm = hour24 >= 12 ? "PM" : "AM";
        int hour12 = hour24 % 12;
        if (hour12 == 0) hour12 = 12;

        return hour12 + ":" + minute.ToString("00") + " " + ampm;
    }
    // displays the time for a set duration, then clears the text
    IEnumerator ShowTime()
    {
        // display current time
        popupText.text = GetTimeString();
        //advance time for next click
        if (advanceOnClick) AdvanceTime();

        yield return new WaitForSeconds(showDuration);
        popupText.text = "";
    }
}