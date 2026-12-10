using UnityEngine;

// v4.2: temporarily mute ALL v4 placeholder audio. Keep serialized clips so the sound
// team can reconnect them later, without altering gameplay or deleting Unity assets.
public class CaseExperienceAudio : MonoBehaviour
{
    public static CaseExperienceAudio Instance;
    public AudioSource effectsSource, ambienceSource;
    public AudioClip knock, paper, page, click, note, door, ambience, footsteps, arrival;
    void Awake()
    {
        Instance=this;
        if (effectsSource!=null) { effectsSource.Stop(); effectsSource.mute=true; }
        if (ambienceSource!=null) { ambienceSource.Stop(); ambienceSource.mute=true;ambienceSource.playOnAwake=false; }
    }
    void OnDestroy() { if (Instance==this) Instance=null; }
    public static void TryPlay(string kind) { /* Intentionally silent pending the team's sound pass. */ }
}
