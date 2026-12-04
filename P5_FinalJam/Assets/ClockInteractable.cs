using UnityEngine;
using TMPro;
using System.Collections;

//pulls from Interactable.cs so the camera can click it
public class ClockInteractable : Interactable
{
    // popup text on screen when looking at the clock
    public TextMeshProUGUI popupText;
    // how long the time stays on screen
    public float showDuration = 2.5f;

    [Header("Time creep")]
    // night starts at 11pm (23 on a 24 hour clock)
    public int startHour = 23;
    // clock can never pass this many minutes after the start, 359 keeps it stuck at 4:59am
    public int maxMinutesPassed = 359;
    // each advance moves this fraction of the time left, smaller = slower creep
    [Range(0.005f, 0.2f)] public float creepFraction = 0.025f;
    // if on, the time moves every time the player checks it (turn off once the bed handles it)
    public bool advanceOnClick = true;

    // minutes since 11pm
    private int minutesPassed = 0;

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

    // moves the clock forward, the bed calls this when the player sleeps
    public void AdvanceTime()
    {
        // minutes left before the clock hits its limit
        int remaining = maxMinutesPassed - minutesPassed;
        // move a fraction of whats left so steps get smaller, but always at least 1 minute so it doesnt stall
        int step = Mathf.Max(1, Mathf.RoundToInt(remaining * creepFraction));
        // Min stops it from ever going past the limit
        minutesPassed = Mathf.Min(minutesPassed + step, maxMinutesPassed);
    }

    // turns minutesPassed into text like "11:10 PM"
    string GetTimeString()
    {
        // minutes since midnight, % 1440 wraps it around the 24 hour day
        int total = (startHour * 60 + minutesPassed) % 1440;
        int hour24 = total / 60;
        int minute = total % 60;

        // convert from 24 hour to 12 hour with am/pm
        string ampm = hour24 >= 12 ? "PM" : "AM";
        int hour12 = hour24 % 12;
        if (hour12 == 0) hour12 = 12;

        // "00" keeps minutes as two digits, so 5 shows as 05
        return hour12 + ":" + minute.ToString("00") + " " + ampm;
    }

    // shows the time for a set duration, then clears the text
    IEnumerator ShowTime()
    {
        popupText.text = GetTimeString();
        // show the current time first, then creep forward so the next check is a bit later
        if (advanceOnClick) AdvanceTime();

        yield return new WaitForSeconds(showDuration);
        popupText.text = "";
    }
}