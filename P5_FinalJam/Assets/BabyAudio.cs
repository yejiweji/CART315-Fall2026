using UnityEngine;

// controls the baby crying sound, needs an Audio Source on the same object
[RequireComponent(typeof(AudioSource))]
public class BabyAudio : MonoBehaviour
{
    public bool cryOnStart = false;
    // how loud the crying gets
    public float cryVolume = 1f;
    // how fast the sound fades in and out
    public float fadeSpeed = 2f;

    private AudioSource source;
    // whether the baby should be crying right now
    private bool crying;

    // lets other scripts (bed, baby care) check if the baby is crying
    public bool IsCrying
    {
        get { return crying; }
    }

    void Awake()
    {
        // loop the clip, dont play automatically, and start silent so it can fade in
        source = GetComponent<AudioSource>();
        source.loop = true;
        source.playOnAwake = false;
        source.volume = 0f;
    }

    void Start()
    {
        if (cryOnStart) StartCrying();
    }

    // starts the crying sound
    public void StartCrying()
    {
        crying = true;
        if (!source.isPlaying) source.Play();
    }

    // doesnt cut the sound, just tells it to fade out (handled in Update)
    public void StopCrying()
    {
        crying = false;
    }

    void Update()
    {
        // every frame move the volume a little toward loud (crying) or silent (not crying)
        float target = crying ? cryVolume : 0f;
        source.volume = Mathf.MoveTowards(source.volume, target, fadeSpeed * Time.deltaTime);

        // once its fully faded out, actually stop the clip
        if (!crying && source.volume <= 0f && source.isPlaying)
        {
            source.Stop();
        }
    }
}