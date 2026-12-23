using UnityEngine;
using UnityEngine.Audio;

namespace RainSevenThree
{
    public enum Cue
    {
        // 原本的音效代號（保留原始順序）
        Rain,
        Room,
        Crowd,
        Page,
        Knock,
        Door,
        Talk,
        Select,
        Pin,
        Power,
        Search,
        Phone,
        Steps,
        Window,
        Night,
        End,
        Key,
        Exit,
        File,
        Opening,
        Interview,
        Evening,
        Finale,
        Score,

        // 新增音效代號
        BlindDown,
        BlindUp,
        ManyBooks,
        PCKeyboard,
        Receiver,
        RoomDoorClose,
        RoomDoorOpen,
        ShedDoorOpen,
        WalkingAtNight
    }

    [RequireComponent(typeof(AudioSource))]
    public class SoundDesk : MonoBehaviour
    {
        [System.Serializable]
        public class Slot
        {
            public Cue cue;
            public AudioClip clip;

            [Range(0, 1)]
            public float volume = 1;
        }

        public Slot[] sounds;

        public AudioSource ambient, music;

        public AudioMixerGroup effectsBus;
        public AudioMixerGroup roomBus;
        public AudioMixerGroup musicBus;

        public bool muted;

        float bgm = 1;
        float room = 1;
        float sfx = 1;
        float baseMusic = 1;
        float baseRoom = 1;

        public void SetVolumes(float m, float a, float e)
        {
            bgm = m;
            room = a;
            sfx = e;

            music.volume = m * baseMusic;
            ambient.volume = a * baseRoom;
        }

        void Awake()
        {
            GetComponent<AudioSource>()
                .outputAudioMixerGroup = effectsBus;

            ambient.outputAudioMixerGroup = roomBus;
            music.outputAudioMixerGroup = musicBus;
        }

        public void Play(Cue id)
        {
            if (muted || sounds == null)
                return;

            foreach (var item in sounds)
            {
                if (item.cue != id)
                    continue;

                // 判斷是否為環境音效
                bool isAmbient =
                    id == Cue.Rain ||
                    id == Cue.Room ||
                    id == Cue.Crowd;

                // 判斷是否為背景音樂
                bool isMusic =
                    id == Cue.Opening ||
                    id == Cue.Interview ||
                    id == Cue.Evening ||
                    id == Cue.Finale;

                if (isAmbient || isMusic)
                {
                    var channel = isAmbient
                        ? ambient
                        : music;

                    if (channel.clip == item.clip &&
                        channel.isPlaying)
                        return;

                    channel.Stop();
                    channel.clip = item.clip;

                    if (channel == music)
                        baseMusic = item.volume;
                    else
                        baseRoom = item.volume;

                    channel.volume = item.volume *
                        (channel == music ? bgm : room);

                    if (item.clip)
                        channel.Play();
                }
                else if (item.clip)
                {
                    // 播放短音效
                    GetComponent<AudioSource>()
                        .PlayOneShot(
                            item.clip,
                            item.volume * sfx
                        );
                }

                return;
            }
        }
    }
}