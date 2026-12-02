using UnityEngine;
using System.Collections;
// ClaudeAi aided in implementing this script
// the bed, click it to sleep and start the next cycle
public class BedInteractable : Interactable
{

    public BabyCare baby;
    public ScreenFader fader;
    public ClockInteractable clock;
    // where the player wakes up after sleeping
    public Transform wakePoint;

    // how long the fades take, and how long the screen stays black
    public float fadeTime = 1f;
    public float blackHold = 1.5f;

    private PlayerHand hand;
    // stops the player clicking the bed again while already sleeping
    private bool sleeping;

    void Start()
    {
        hand = FindFirstObjectByType<PlayerHand>();
    }

    // prompt is blank while sleeping, and says the baby is crying if the player cant sleep yet
    public override string GetPrompt()
    {
        if (sleeping) return "";
        if (baby.IsCrying) return "The baby is crying";
        return "Go to bed";
    }

    // can only sleep once the baby is settled
    public override void Interact()
    {
        if (sleeping || baby.IsCrying) return;
        StartCoroutine(Sleep());
    }

    // the whole sleep sequence, a coroutine so it can wait between steps
    IEnumerator Sleep()
    {
        sleeping = true;
        // pause the game while the screen goes black
        Time.timeScale = 0f;

        yield return fader.Fade(1f, fadeTime);
        yield return new WaitForSecondsRealtime(blackHold);

        // while its black: put back any held item, nudge the clock, and move the player
        if (hand != null) hand.ReturnHeldItem();
        if (clock != null) clock.AdvanceTime();
        MovePlayerToWakePoint();

        // resume the game and start the baby's next cycle, so it cries when the player wakes up
        Time.timeScale = 1f;
        baby.StartNextCycle();

        yield return fader.Fade(0f, fadeTime);
        sleeping = false;
    }

    // moves the player to the wake point if there is one
    void MovePlayerToWakePoint()
    {
        if (wakePoint == null) return;

        CharacterController player = FindFirstObjectByType<CharacterController>();
        if (player == null) return;

        // the CharacterController has to be off while teleporting, otherwise it pushes the player back
        player.enabled = false;
        player.transform.position = wakePoint.position;
        player.enabled = true;
    }
}