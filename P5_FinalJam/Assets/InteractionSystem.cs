using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using TMPro;

public class InteractionSystem : MonoBehaviour
{
    [Header("Settings")]
    // distance from clock to interact with
    public float interactRange = 3f;

    [Header("UI")]
    // UI objects taken from inspector
    public Image crosshair;
    public TextMeshProUGUI promptText;

    // interaction dot colour idle v hovering
    public Color normalColor = new Color(1f, 1f, 1f, 0.5f);
    public Color hoverColor = new Color(1f, 1f, 1f, 1f);
    public float normalSize = 8f;
    public float hoverSize = 14f;

    // the interactable object currently being looked at
    private Interactable current;

    void Start()
    {
        //set dot to idle
        SetCrosshair(false);
    }

    void Update()
    //checks every frame for interactables
    {
        LookForInteractable();
        //checks what happens when the player clicks

        bool clicked = Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame;
        bool cursorLocked = Cursor.lockState == CursorLockMode.Locked;
        
        //if player is looking and clicks, call the interact function
        if (current != null && clicked && cursorLocked)
        {
            current.Interact();
        }
    }

    //This section was aided by ClaudeAI
    void LookForInteractable()
    {
        current = null;

    //shoots a raycast from the camera to see if it hits an interactable
        Ray ray = new Ray(transform.position, transform.forward);
        if (Physics.Raycast(ray, out RaycastHit hit, interactRange,
            Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
        {
            //if it hits, check if the object has an interactable script
            current = hit.collider.GetComponentInParent<Interactable>();
        }
    //sets the crosshair to hover if looking at an interactable, idle if not
        SetCrosshair(current != null);
    }

    void SetCrosshair(bool hovering)
    {
        if (crosshair != null)
        {
            //change dot colour and size depending on whether the player is looking at an interactable
            crosshair.color = hovering ? hoverColor : normalColor;
            float size = hovering ? hoverSize : normalSize;
            crosshair.rectTransform.sizeDelta = new Vector2(size, size);
        }

        if (promptText != null)
        {
            //show object's prompt text, otherwise clear
            promptText.text = hovering ? current.GetPrompt() : "";
        }
    }
}