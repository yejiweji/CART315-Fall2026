using UnityEngine;
using System.Collections;
// ClaudeAI aided in implementing multiple parts of this script

// the baby's brain, tracks what it needs and whether its settled (needs BabyAudio)
[RequireComponent(typeof(BabyAudio))]
public class BabyCare : Interactable
{
    [Header("Items in the order the baby asks for them")]
    // bottle, diaper, toy, drag them in this order
    public ItemPickup[] items;

    [Header("How many items the baby needs each cycle")]
    // cycle 1 needs 1 item, cycle 2 needs 2, cycle 3 and after need all 3
    public int[] itemsNeededPerCycle = { 1, 2, 3 };

    // which time through the night this is
    public int cycle = 1;

    // seconds between the cake/door click and the baby starting to cry
    public float distractionDelay = 0.7f;

    // set to true once the cake is lit, the baby never cries again after this
    public bool loopBroken = false;

    private BabyAudio babyAudio;
    private PlayerHand hand;

    // tracks which items were already given this cycle
    private bool[] delivered;
    private int deliveredCount;
    // how many items the baby needs this cycle
    private int needCount;
    // stops the distraction from being triggered twice while waiting
    private bool distractionPending;

    // true while the baby is still crying, the bed checks this
    public bool IsCrying
    {
        get { return babyAudio.IsCrying; }
    }

    void Awake()
    {
        babyAudio = GetComponent<BabyAudio>();
    }

    void Start()
    {
        hand = FindFirstObjectByType<PlayerHand>();
        // baby starts crying as soon as the game starts
        StartCycle();
    }

    // called by the bed when the player wakes up
    public void StartNextCycle()
    {
        cycle++;
        StartCycle();
    }

    // called by the cake and the door, makes the baby cry again if its settled
    public void StartDistraction()
    {
        if (loopBroken || IsCrying || distractionPending) return;
        StartCoroutine(DistractionRoutine());
    }

    IEnumerator DistractionRoutine()
    {
        distractionPending = true;
        yield return new WaitForSeconds(distractionDelay);

        // check again after the wait, things may have changed
        if (!loopBroken && !IsCrying)
        {
            // put back anything in hand so the item list resets cleanly
            if (hand != null) hand.ReturnHeldItem();
            StartCycle();
        }
        distractionPending = false;
    }

    // called by the cake when its lit, the baby settles and stays settled
    public void BreakLoop()
    {
        loopBroken = true;
        babyAudio.StopCrying();
    }

    // resets everything for a new cycle and starts the crying
    void StartCycle()
    {
        if (loopBroken) return;

        // bring back all the items from last cycle
        foreach (ItemPickup item in items)
        {
            if (item != null) item.ResetItem();
        }

        delivered = new bool[items.Length];
        deliveredCount = 0;

        // look up how many items this cycle needs, Min keeps it on the last number once the list runs out
        int index = Mathf.Min(cycle - 1, itemsNeededPerCycle.Length - 1);
        needCount = Mathf.Min(itemsNeededPerCycle[index], items.Length);

        babyAudio.StartCrying();
    }

    // prompt changes depending on if the baby is crying and what the player is holding
    public override string GetPrompt()
    {
        if (!IsCrying) return "The baby is asleep";
        if (hand != null && hand.IsHolding) return "Give " + hand.heldItem.itemName;
        return "The baby is crying";
    }

    // on click, try to give the held item to the baby
    public override void Interact()
    {
        // nothing happens if the baby is quiet or the player has nothing in hand
        if (!IsCrying || hand == null || !hand.IsHolding) return;

        ItemPickup held = hand.heldItem;
        // find where this item is in the items list
        int index = System.Array.IndexOf(items, held);

        // ignore items the baby doesnt need this cycle, or ones already given
        bool wrongItem = index < 0 || index >= needCount || delivered[index];
        if (wrongItem) return;

        // empty the hand and hide the item
        hand.TakeHeldItem();
        held.Consume();
        delivered[index] = true;
        deliveredCount++;

        // once every needed item is given, the baby settles and the crying fades out
        if (deliveredCount >= needCount)
        {
            babyAudio.StopCrying();
        }
    }
}