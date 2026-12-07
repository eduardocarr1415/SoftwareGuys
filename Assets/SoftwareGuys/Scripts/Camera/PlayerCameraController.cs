using UnityEngine;

namespace SoftwareGuys
{
    public class PlayerCameraController : MonoBehaviour
    {
        public static float Yaw { get; private set; }
        float pitch = 24;
        Vector3 velocity,previousFocus;
        bool hadFocus;RacePhase lastPhase;
        void Awake()
        {
            if(PlayerPrefs.GetInt("wideCameraPreset",0)==0)
            {PlayerPrefs.SetFloat("distance",Mathf.Max(8.25f,PlayerPrefs.GetFloat("distance",6)));PlayerPrefs.SetFloat("fov",76);PlayerPrefs.SetInt("wideCameraPreset",1);PlayerPrefs.Save();}
        }
        public static Vector3 MenuPosition = new Vector3(0,4.8f,-19);
        void LateUpdate()
        {
            var p = PlayerNetworkController.Local;
            var race = NetworkRaceManager.Instance;
            bool racing = p != null && race != null && (race.phase == RacePhase.Racing || race.phase == RacePhase.Countdown || race.phase == RacePhase.RoundResults);
            if(race!=null&&race.phase==RacePhase.Results&&lastPhase!=RacePhase.Results){transform.position=MenuPosition;velocity=Vector3.zero;}
            if(race!=null)lastPhase=race.phase;
            if (!racing)
            {
                hadFocus=false;
                Cursor.lockState = CursorLockMode.None; Cursor.visible = true;
                transform.position = Vector3.SmoothDamp(transform.position, MenuPosition, ref velocity,.3f);
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(new Vector3(0,1.7f,-5)-transform.position),Time.deltaTime*5);
                GetComponent<Camera>().fieldOfView=Mathf.Lerp(GetComponent<Camera>().fieldOfView,48,Time.deltaTime*6);
                return;
            }
            bool blocked = GameUI.Instance.BlockInput;
            GetComponent<Camera>().fieldOfView=Mathf.Lerp(GetComponent<Camera>().fieldOfView,Mathf.Clamp(PlayerPrefs.GetFloat("fov",76)+p.motion*.25f,66,94),Time.deltaTime*6);
            Cursor.lockState = blocked ? CursorLockMode.None : CursorLockMode.Locked; Cursor.visible = blocked;
            if (!blocked)
            { Yaw += Input.GetAxis("Mouse X") * PlayerPrefs.GetFloat("sensitivity",2); pitch = Mathf.Clamp(pitch - Input.GetAxis("Mouse Y") * PlayerPrefs.GetFloat("sensitivity",2),8,65); }
            Vector3 focus = p.transform.position + Vector3.up * 1.5f;
            Quaternion rotation = Quaternion.Euler(pitch,Yaw,0);
            float distance = PlayerPrefs.GetFloat("distance",p.Settings.cameraDistance);
            Vector3 direction = rotation * Vector3.back;
            if (Physics.SphereCast(focus,.22f,direction,out RaycastHit hit,distance,~LayerMask.GetMask("Player"),QueryTriggerInteraction.Ignore)) distance = Mathf.Max(.7f, hit.distance-.15f);
            if(hadFocus && Vector3.Distance(previousFocus,focus)>12){transform.position=focus+direction*distance;velocity=Vector3.zero;}
            else transform.position = Vector3.SmoothDamp(transform.position,focus+direction*distance,ref velocity,.065f);
            previousFocus=focus;hadFocus=true;
            transform.rotation = Quaternion.LookRotation(focus-transform.position);
        }
    }
}
