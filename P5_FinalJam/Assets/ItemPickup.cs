// ClaudeAi assisted throughout code below

using UnityEngine;

// calls from Interactable.cs so camera can click items
public class ItemPickup : Interactable
{
    // name displayed in prompt ("pick up diaper" popup)
    public string itemName = "Item";

    // refrence to the PlayerHand script
    private PlayerHand hand;
    // remembers where item was before pickup
    private Transform homeParent;
    private Vector3 homeLocalPosition;
    private Quaternion homeLocalRotation;
    private Vector3 homeLocalScale;
    // item colliders and physics so they can be disabled
    private Collider[] colliders;
    private Rigidbody body;
    // remembers if the rigidbody was kinematic so it can be restored
    private bool bodyWasKinematic;

    void Awake()
    {
        // remember where the item was before pickup
        homeParent = transform.parent;
        homeLocalPosition = transform.localPosition;
        homeLocalRotation = transform.localRotation;
        homeLocalScale = transform.localScale;

    // get colliders and rigidbody incl child objects 
        colliders = GetComponentsInChildren<Collider>();
        body = GetComponent<Rigidbody>();
        if (body != null) bodyWasKinematic = body.isKinematic;
    }

    void Start()
    {
        // find the PlayerHand script in the scene so it can be called when item is clicked
        hand = FindFirstObjectByType<PlayerHand>();
    }

    // changes prompt whether the player is holding an item or not
    public override string GetPrompt()
    {
        if (hand != null && hand.IsHolding) return "Hands full";
        return "Pick up " + itemName;
    }

    // what happens on click
    public override void Interact()
    {
        if (hand == null) return;
        hand.Pickup(this);
    }

    // when picked up, called by PlayerHand
    public void OnPickedUp(Transform holdPoint)
    {
        // turn off colliders so item doesn't block crosshair raycast
        foreach (Collider c in colliders) c.enabled = false;
        // stop physics so item stays in "hand"
        if (body != null) body.isKinematic = true;

        // attach item to hold point centered
        transform.SetParent(holdPoint, true);
        transform.localPosition = Vector3.zero;
        transform.localRotation = Quaternion.identity;
    }

    // called by PlayerHand to return item
    public void ReturnHome()
    {
        // restore original parent and position
        transform.SetParent(homeParent, true);
        transform.localPosition = homeLocalPosition;
        transform.localRotation = homeLocalRotation;
        transform.localScale = homeLocalScale;

        // restore colliders and physics
        foreach (Collider c in colliders) c.enabled = true;
        if (body != null) body.isKinematic = bodyWasKinematic;
    }
    // called by baby to take item, disables item so it can't be picked up again
    public void Consume()
    {
        // turns entire object off so it can't be picked up again, but keeps it in the scene so it can be reset later
        gameObject.SetActive(false);
    }

    // called each start of cycle to reset item to original location and make it pickable again
    public void ResetItem()
    {
        // turn entire object on again
        gameObject.SetActive(true);
        // return item to original location and position
        ReturnHome();
    }
}