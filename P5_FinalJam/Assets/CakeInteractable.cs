using UnityEngine;
// System.Collections is needed for IEnumerator, which coroutines(stop here n come back) are built on
using System.Collections;

// inherits Interactable so InteractionSystem can click it without knowing its a cake
public class CakeInteractable : Interactable
{
    // public so the baby and door can be game objects dragged in from through Inspector
    // labled as script names so they can be called directly
    public BabyCare baby;
    public FrontDoorInteractable door;
    // GameObject responsible of handling the lighting of the cake (on and off)
    public GameObject flameVisual;
    // public so the candle script can set it to true when the player has a flame
    public bool hasFlame = false;
    // public so pause before sfx can be set in Inspector
    public float doorbellDelay = 1f;

    // private so the cake can only be lit once and the prompt disappears after that
    private bool lit;
    private MessageDisplay messages;

    // ClaudeAI aided in implementing this script
    // start instead of awake so other objects exist before this looks for them
    void Start()
    {
        messages = FindFirstObjectByType<MessageDisplay>();

        // always start without a flame, so a ticked box in the Inspector can't skip the candles
        hasFlame = false;
 
        // IsChildOf check so the cake can never hide itself unlike flameVisual which is the child of cake
        if (flameVisual != null && flameVisual != gameObject && !transform.IsChildOf(flameVisual.transform))
        {
            // SetActive(false) so the candle and light hide together until the cake is lit
            flameVisual.SetActive(false);
        }
    }

    // override so cake displaystext under the crosshair
    public override string GetPrompt()
    {
        if (lit) return "";
        return "Light the cake";
    }

    // define Interact for each click so override
    public override void Interact()
    {
        // return if the cake is already lit, so the player can't click it again
        if (lit) return;

        // if no flame, get prompted to get one and baby starts crying
        if (!hasFlame)
        {
            if (messages != null) messages.Show("There's nothing to light it with.");
            baby.StartDistraction();
            return;
        }

        lit = true;
        // SetActive(true) so the candle and light appear together once the cake is "lit"
        if (flameVisual != null) flameVisual.SetActive(true);
        // prints message
        if (messages != null) messages.Show("Happy Birthday!");

        // break the loop so the baby never cries again and ring the doorbell after a delay
        baby.BreakLoop();
        // coroutine to handle the delay of doorbell
        StartCoroutine(RingDoorbellAfterDelay());
    }

    IEnumerator RingDoorbellAfterDelay()
    {
        // WaitForSeconds pauses the coroutine for a set time but doesn't pause the whole game
        yield return new WaitForSeconds(doorbellDelay);
        // plays sfx
        if (door != null) door.RingDoorbell();
    }
}