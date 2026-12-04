using UnityEngine;


// a candle in the bedroom, click to take a "flame" for the cake
public class CandleInteractable : Interactable
{
    // drag the cake in from the Inspector
    public CakeInteractable cake;

    private MessageDisplay messages;

// ClaudeAI aided
    void Start()
    {
        messages = FindFirstObjectByType<MessageDisplay>();
    }

    // prompt changes once the player already has a flame
    public override string GetPrompt()
    {
        if (cake != null && cake.hasFlame) return "You already have a flame";
        return "Take a flame";
    }

    // on click, give the flame to the cake script to remember
    public override void Interact()
    {
        if (cake == null || cake.hasFlame) return;

        cake.hasFlame = true;
        if (messages != null) messages.Show("Flame gathered.");
    }
}