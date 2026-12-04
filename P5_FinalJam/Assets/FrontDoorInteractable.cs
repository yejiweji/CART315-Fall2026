using UnityEngine;

// the front door, it's always locked
// RequireComponent makes sure an Audio Source is on the same object, since the door plays its own sounds
[RequireComponent(typeof(AudioSource))]
public class FrontDoorInteractable : Interactable
{
    // the baby, drag it in from the Inspector so the door can set off the crying
    public BabyCare baby;

    // sound clips played from the door, drag them in from the Inspector
    // lockedClip = rattle when the player tries to leave, doorbellClip = ding dong after the cake is lit
    public AudioClip lockedClip;
    public AudioClip doorbellClip;
    // master volume for both clips, 0 is silent and 1 is full
    [Range(0f, 1f)] public float volume = 1f;

    private AudioSource source;
    // used to show on screen text like "It won't open."
    private MessageDisplay messages;

    void Awake()
    {
        // grab the audio source on this object
        source = GetComponent<AudioSource>();
        // turn off autoplay and looping so sounds only play when the script tells them to
        source.playOnAwake = false;
        source.loop = false;
    }

    void Start()
    {
        // find the on screen message text in the scene
        messages = FindFirstObjectByType<MessageDisplay>();
    }

    // text under the crosshair when looking at the door
    public override string GetPrompt()
    {
        return "Should I leave?";
    }

    // what happens when the player clicks the door
    public override void Interact()
    {
        // the door never opens
        // PlayOneShot plays the clip without cutting off any other sound on this audio source
        if (lockedClip != null) source.PlayOneShot(lockedClip, volume);
        if (messages != null) messages.Show("Hm I can't open it..");
        // the baby starts crying shortly after, so the player gets pulled back to the nursery
        baby.StartDistraction();
    }

    // called by CakeInteractable after the candles are lit
    // public so the cake script can trigger it from outside
    public void RingDoorbell()
    {
        if (doorbellClip != null) source.PlayOneShot(doorbellClip, volume);
    }
}