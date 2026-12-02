using UnityEngine;

[RequireComponent(typeof(BabyAudio))]
public class BabyCare : Interactable
{
    [Header("Items in the order the baby asks for them")]
    public ItemPickup[] items;

    [Header("How many items the baby needs each cycle")]
    public int[] itemsNeededPerCycle = { 1, 2, 3 };

    public int cycle = 1;

    private BabyAudio babyAudio;
    private PlayerHand hand;
    private bool[] delivered;
    private int deliveredCount;
    private int needCount;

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
        StartCycle();
    }

    public void StartNextCycle()
    {
        cycle++;
        StartCycle();
    }

    void StartCycle()
    {
        foreach (ItemPickup item in items)
        {
            if (item != null) item.ResetItem();
        }

        delivered = new bool[items.Length];
        deliveredCount = 0;

        int index = Mathf.Min(cycle - 1, itemsNeededPerCycle.Length - 1);
        needCount = Mathf.Min(itemsNeededPerCycle[index], items.Length);

        babyAudio.StartCrying();
    }

    public override string GetPrompt()
    {
        if (!IsCrying) return "The baby is asleep";
        if (hand != null && hand.IsHolding) return "Give " + hand.heldItem.itemName;
        return "The baby is crying";
    }

    public override void Interact()
    {
        if (!IsCrying || hand == null || !hand.IsHolding) return;

        ItemPickup held = hand.heldItem;
        int index = System.Array.IndexOf(items, held);

        bool wrongItem = index < 0 || index >= needCount || delivered[index];
        if (wrongItem) return;

        hand.TakeHeldItem();
        held.Consume();
        delivered[index] = true;
        deliveredCount++;

        if (deliveredCount >= needCount)
        {
            babyAudio.StopCrying();
        }
    }
}