using UnityEngine;

// Original synthesized placeholders. Clips can be replaced in the Inspector without code changes.
public class CaseExperienceAudio : MonoBehaviour
{
    public static CaseExperienceAudio Instance;
    public AudioSource effectsSource, ambienceSource;
    public AudioClip knock, paper, page, click, note, door, ambience, footsteps, arrival;

    void Awake()
    {
        Instance = this;
        if (ambienceSource != null && ambience != null)
        {
            ambienceSource.clip = ambience;
            ambienceSource.volume = .18f;
            ambienceSource.loop = true;
            ambienceSource.Play();
        }
    }
    void OnDestroy() { if (Instance == this) Instance = null; }
    public static void TryPlay(string kind)
    {
        if (Instance == null || Instance.effectsSource == null) return;
        AudioClip clip = null;
        switch (kind)
        {
            case "knock": clip=Instance.knock; break;
            case "paper": clip=Instance.paper; break;
            case "page": clip=Instance.page; break;
            case "click": clip=Instance.click; break;
            case "note": clip=Instance.note; break;
            case "door": clip=Instance.door; break;
            case "footsteps": clip=Instance.footsteps; break;
            case "arrival": clip=Instance.arrival; break;
        }
        if (clip != null) Instance.effectsSource.PlayOneShot(clip, .66f);
    }
}
