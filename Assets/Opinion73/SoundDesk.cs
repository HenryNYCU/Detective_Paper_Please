using UnityEngine;
using UnityEngine.Audio;
namespace RainSevenThree {
 public enum Cue { Rain,Room,Crowd,Page,Knock,Door,Talk,Select,Pin,Power,Search,Phone,Steps,Window,Night,End,Key,Exit,File,Opening,Interview,Evening,Finale,Score }
 [RequireComponent(typeof(AudioSource))]
 public class SoundDesk:MonoBehaviour {
    [System.Serializable] public class Slot {public Cue cue; public AudioClip clip; [Range(0,1)]public float volume=1;}
    public Slot[] sounds;
    public AudioSource ambient,music;
    public AudioMixerGroup effectsBus,roomBus,musicBus;
    public bool muted;
    float bgm=1,room=1,sfx=1,baseMusic=1,baseRoom=1;
    public void SetVolumes(float m,float a,float e){bgm=m;room=a;sfx=e;music.volume=m*baseMusic;ambient.volume=a*baseRoom;}
    void Awake(){
        GetComponent<AudioSource>().outputAudioMixerGroup=effectsBus;
        ambient.outputAudioMixerGroup=roomBus;music.outputAudioMixerGroup=musicBus;
    }
    public void Play(Cue id){
        if(muted||sounds==null)return;
        foreach(var item in sounds)if(item.cue==id){
            if((int)id<3||((int)id>=(int)Cue.Opening&&id!=Cue.Score)){
                var channel=(int)id<3?ambient:music;
                if(channel.clip==item.clip&&channel.isPlaying)return;
                channel.Stop();channel.clip=item.clip;if(channel==music)baseMusic=item.volume;else baseRoom=item.volume;channel.volume=item.volume*(channel==music?bgm:room);if(item.clip)channel.Play();
            }else if(item.clip)GetComponent<AudioSource>().PlayOneShot(item.clip,item.volume*sfx);
            return;
        }
    }
 }
}
