using UnityEngine;
using UnityEngine.Audio;

namespace SoftwareGuys
{
    public class GameAudio : MonoBehaviour
    {
        public static GameAudio Instance;
        public AudioClip menuMusic,lobbyMusic,dayMusic,nightMusic;
        public AudioClip[] effects;
        public AudioMixer mixer;
        AudioSource music,fx,education;
        int current=-99;
        public bool MusicPlaying=>music!=null&&music.isPlaying&&music.clip!=null;
        public string MusicName=>music!=null&&music.clip!=null?music.clip.name:"";
        public float MusicVolume=>music!=null?music.volume*AudioListener.volume:0;
        public float MusicOutputPeak()
        {var samples=new float[1024];music.GetOutputData(samples,0);float peak=0;foreach(float v in samples)peak=Mathf.Max(peak,Mathf.Abs(v));return peak;}
        void Awake()
        {
            if(PlayerPrefs.GetInt("raceMusicPreset2",0)==0)
            {if(PlayerPrefs.GetFloat("music",.4f)<.02f)PlayerPrefs.SetFloat("music",.4f);if(PlayerPrefs.GetFloat("master",.7f)<.02f)PlayerPrefs.SetFloat("master",.7f);PlayerPrefs.SetInt("raceMusicPreset2",1);}
            Instance=this; music=gameObject.AddComponent<AudioSource>();fx=gameObject.AddComponent<AudioSource>();education=gameObject.AddComponent<AudioSource>();music.loop=true;music.spatialBlend=0;music.priority=16;music.ignoreListenerPause=true;
            if(dayMusic!=null)dayMusic.LoadAudioData();if(nightMusic!=null)nightMusic.LoadAudioData();
            if(mixer!=null)
            {
                var musicGroups=mixer.FindMatchingGroups("Music");var effectGroups=mixer.FindMatchingGroups("Effects");
                if(musicGroups.Length>0)music.outputAudioMixerGroup=musicGroups[0];
                if(effectGroups.Length>0)fx.outputAudioMixerGroup=effectGroups[0];
                if(effectGroups.Length>0)education.outputAudioMixerGroup=effectGroups[0];
            }
        }
        void Update()
        {
            var race=NetworkRaceManager.Instance;
            int track=race!=null && race.phase is RacePhase.Countdown or RacePhase.Racing or RacePhase.RoundResults?race.level:race!=null && race.phase==RacePhase.Lobby?2:-1;
            if(track!=current){current=track;music.clip=track==0?dayMusic:track==1?nightMusic:track==2&&lobbyMusic!=null?lobbyMusic:menuMusic;music.Play();}
            if(music.clip!=null&&!music.isPlaying)music.Play();
            AudioListener.volume=PlayerPrefs.GetFloat("master",.7f);
            music.volume=PlayerPrefs.GetFloat("music",.35f);fx.volume=PlayerPrefs.GetFloat("effects",.7f);
            education.volume=PlayerPrefs.GetFloat("education",.45f);
        }
        public void Effect(int index)
        { if(effects!=null && effects.Length>0)(index==10?education:fx).PlayOneShot(effects[Mathf.Clamp(index,0,effects.Length-1)],.7f); }
    }
}
