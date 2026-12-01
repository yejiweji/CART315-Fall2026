using UnityEngine;

// used by other scripts
public abstract class Interactable : MonoBehaviour
{
    //prompt text shown under the crosshair when looking at this interactable
    [Tooltip("Text shown under the crosshair when looking at this")]
    public string promptText = "Interact";

//every child must define what happens on click
    public abstract void Interact();

//returns prompt, can be overriden by child
    public virtual string GetPrompt()
    {
        return promptText;
    }
}