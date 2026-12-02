using UnityEngine;
using UnityEngine.InputSystem;

// tracks what is held, one item at a time
public class PlayerHand : MonoBehaviour
{
    // empty object as placeholder for held item
    public Transform holdPoint;
    // item currently being held, null if nothing is held
    public ItemPickup heldItem;

    // true or false if the player is holding an item for other scripts to check
    public bool IsHolding
    {
        get { return heldItem != null; }
    }

// ClaudeAi assisted especially with the Update() function
    void Update()
    {
        // true on the frame the right mouse button is pressed
        bool rightClicked = Mouse.current != null && Mouse.current.rightButton.wasPressedThisFrame;
        // true when mouse is captured in game
        bool cursorLocked = Cursor.lockState == CursorLockMode.Locked;

    // right click to return object
        if (rightClicked && cursorLocked && heldItem != null)
        {
            ReturnHeldItem();
        }
    }

    //called by item on click, returns true if item was picked up
    public bool Pickup(ItemPickup item)
    {
        //hands full, refuse pickup
        if (heldItem != null) return false;

    // move item to hold point and disable colliders and physics
        heldItem = item;
        item.OnPickedUp(holdPoint);
        return true;
    }

    // returns the currently held item to its original location and clears hand
    public void ReturnHeldItem()
    {
        if (heldItem == null) return;

        heldItem.ReturnHome();
        heldItem = null;
    }
    // hands off held item to another script (to the baby), empties hand without returning it to its original location
    public ItemPickup TakeHeldItem()
    {
        // remembers item held before emptying hand
        ItemPickup item = heldItem;
        // hand is now empty
        heldItem = null;
        return item;
    }
}