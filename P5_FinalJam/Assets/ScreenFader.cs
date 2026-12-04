using UnityEngine;
// used for coroutine
using System.Collections;

// ClaudeAi aided to implement this script (I had no idea how to go about it at first)
// RequireComponent so a Canvas Group is added automatically, the script needs it to change the screen's alpha (opacity of object)
[RequireComponent(typeof(CanvasGroup))]
public class ScreenFader : MonoBehaviour
{
    // private so only the fader changes the screen's opacity, other scripts just call Fade
    private CanvasGroup group;

    // awake so the fader is set up before the bed tries to use it
    void Awake()
    {
        // start see through and make sure the black screen doesnt block clicks
        group = GetComponent<CanvasGroup>();
        // alpha 0 = clear (starts off see through)
        group.alpha = 0f;
        // raycats and interactable false so the black screen doesn't block clicks
        group.blocksRaycasts = false;
        group.interactable = false;
    }

    // fades to a target opacity (0 = clear, 1 = black) over a set number of seconds
    // IEnumerator so black screen fades instead of jumping straight to full opaquness
    public IEnumerator Fade(float target, float duration)
    {
        // start from current opacity and move toward the target over time
        float start = group.alpha;
        // how mnay seconds the fade has been running for, starts at 0 and counts up to duration
        float t = 0f;

        // during the fade, keep moving the opacity toward the target until the time is up
        while (t < duration)
        {
            // unscaled time so the fade still works while the game is paused (bed sets timeScale 0) 
            t += Time.unscaledDeltaTime;
            // Lerp picks a value between start and target
            // t / duration is how far through the fade it is (0 to 1)
            group.alpha = Mathf.Lerp(start, target, t / duration);
            // wait until the next frame so the fade happens over time instead of instantly
            yield return null;
        }
        // snap to the exact target so it doesnt stop slightly off
        group.alpha = target;
    }
}