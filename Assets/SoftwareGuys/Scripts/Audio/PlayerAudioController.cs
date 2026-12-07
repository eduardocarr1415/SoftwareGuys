using UnityEngine;

namespace SoftwareGuys
{
    [RequireComponent(typeof(PlayerNetworkController))]
    public class PlayerAudioController : MonoBehaviour
    {
        PlayerNetworkController player;
        AudioSource source;
        bool previousGrounded;
        float nextStep;
        void Awake()
        {
            player=GetComponent<PlayerNetworkController>();source=gameObject.AddComponent<AudioSource>();
            source.spatialBlend=.8f;source.minDistance=2;source.maxDistance=16;source.rolloffMode=AudioRolloffMode.Linear;
        }
        void Update()
        {
            var race=NetworkRaceManager.Instance;
            if(GameAudio.Instance==null || GameAudio.Instance.effects==null || race==null || race.phase!=RacePhase.Racing)return;
            source.volume=PlayerPrefs.GetFloat("effects",.7f)*.24f;
            if(player.grounded && !previousGrounded && !player.dead)
            {source.pitch=.9f;source.PlayOneShot(GameAudio.Instance.effects[Mathf.Min(8,GameAudio.Instance.effects.Length-1)]);}
            if(player.grounded && player.motion>1 && Time.time>nextStep && !player.dead)
            {nextStep=Time.time+.32f;source.pitch=.8f;source.PlayOneShot(GameAudio.Instance.effects[Mathf.Min(7,GameAudio.Instance.effects.Length-1)]);}
            previousGrounded=player.grounded;
        }
    }
}
