using Mirror;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
namespace SoftwareGuys
{
    public class PlayfulRaceHud : MonoBehaviour
    {
        RectTransform root,controls,guide;
        TMP_Text timeLabel,placeLabel,flagsLabel,rankLabel,stateLabel,countdownLabel,tipLabel,guideTitle;
        Image progress;
        CanvasGroup guideFade;
        bool dismissed;int lastTick=-1,lastTip=-1,lessonCursor;
        static readonly Color Ink=new Color(.12f,.17f,.35f);
        public bool ControlsVisible=>controls!=null&&controls.gameObject.activeSelf;
        public bool GuideVisible=>guide!=null&&guide.gameObject.activeSelf;
        public static Sprite Asset(string name)=>Resources.Load<Sprite>("KenneyUI/"+name);
        RectTransform Rect(Transform p,string n,Vector2 lo,Vector2 hi)
        {var g=new GameObject(n,typeof(RectTransform));var r=g.GetComponent<RectTransform>();r.SetParent(p,false);r.anchorMin=lo;r.anchorMax=hi;r.offsetMin=r.offsetMax=Vector2.zero;return r;}
        Image Tile(Transform p,string n,Vector2 lo,Vector2 hi,string color="Grey",bool square=false)
        {
            var r=Rect(p,n,lo,hi);var im=r.gameObject.AddComponent<Image>();im.sprite=Asset(color+"_button_"+(square?"square":"rectangle")+"_depth_gloss");im.type=Image.Type.Sliced;im.raycastTarget=false;return im;
        }
        TMP_Text Text(Transform p,string n,Vector2 lo,Vector2 hi,string value,int size,Color? color=null)
        {
            var r=Rect(p,n,lo,hi);var t=r.gameObject.AddComponent<TextMeshProUGUI>();t.text=value;t.fontSize=size;t.color=color??Ink;t.alignment=TextAlignmentOptions.Center;t.fontStyle=FontStyles.Bold;t.enableAutoSizing=true;t.fontSizeMin=size*.8f;t.fontSizeMax=size;t.raycastTarget=false;return t;
        }
        public void Setup(GameObject robotPrefab)
        {
            root=(RectTransform)transform;lessonCursor=PlayerPrefs.GetInt("bitLessonCursor",0);
            var race=NetworkRaceManager.Instance;
            var map=Tile(root,"MapBadge",new Vector2(.025f,.91f),new Vector2(.245f,.982f),"Blue");
            Text(map.transform,"MapName",new Vector2(.04f,.12f),new Vector2(.96f,.94f),race==null?"AVENTURA":GameRules.LevelNames[race.level],22,Color.white);
            var badge=Tile(root,"ProgressBadge",new Vector2(.325f,.90f),new Vector2(.675f,.982f));
            rankLabel=Text(badge.transform,"Rank",new Vector2(.04f,.45f),new Vector2(.39f,.94f),"NOVATO",16,new Color(.39f,.21f,.7f));
            flagsLabel=Text(badge.transform,"Flags",new Vector2(.39f,.45f),new Vector2(.96f,.94f),"BANDERAS 0/10",17);
            var track=Rect(badge.transform,"ProgressTrack",new Vector2(.07f,.24f),new Vector2(.93f,.35f));var bg=track.gameObject.AddComponent<Image>();bg.color=new Color(.78f,.84f,.94f);bg.raycastTarget=false;
            var bar=Rect(track,"ProgressFill",Vector2.zero,Vector2.one);progress=bar.gameObject.AddComponent<Image>();progress.color=new Color(.16f,.78f,.68f);progress.raycastTarget=false;
            var time=Tile(root,"TimeBadge",new Vector2(.735f,.91f),new Vector2(.853f,.982f),"Blue");timeLabel=Text(time.transform,"Time",new Vector2(.03f,.15f),new Vector2(.97f,.73f),"00:00",22,Color.white);
            var place=Tile(root,"PlaceBadge",new Vector2(.865f,.91f),new Vector2(.975f,.982f),"Yellow");placeLabel=Text(place.transform,"Place",new Vector2(.02f,.15f),new Vector2(.98f,.73f),"1 / 1",23);
            Text(time.transform,"Caption",new Vector2(.03f,.69f),new Vector2(.97f,.98f),"TIEMPO",10,Color.white);
            Text(place.transform,"Caption",new Vector2(.03f,.69f),new Vector2(.97f,.98f),"POSICIÓN",10);
            var status=Tile(root,"StatusBadge",new Vector2(.025f,.855f),new Vector2(.235f,.90f));stateLabel=Text(status.transform,"SmallStatus",new Vector2(.04f,.13f),new Vector2(.96f,.94f),"",14,Ink);
            countdownLabel=Text(root,"Countdown",new Vector2(.4f,.46f),new Vector2(.6f,.69f),"",94,Color.white);var shadow=countdownLabel.gameObject.AddComponent<Shadow>();shadow.effectColor=new Color(.3f,.12f,.6f);shadow.effectDistance=new Vector2(0,-5);
            controls=Tile(root,"StartingControls",new Vector2(.26f,.12f),new Vector2(.74f,.39f)).rectTransform;
            Text(controls,"Welcome",new Vector2(.03f,.77f),new Vector2(.97f,.98f),"¡LISTO PARA LA AVENTURA!",20,new Color(.36f,.21f,.7f));
            string[] keys={"WASD","ESPACIO","RATÓN","1–5"};string[] words={"Corre","Salta","Mira","Baila"};string[] colors={"Blue","Green","Blue","Yellow"};
            for(int i=0;i<4;i++)
            {
                float x=.04f+i*.24f;var cap=Tile(controls,"Key_"+i,new Vector2(x,.31f),new Vector2(x+.20f,.73f),colors[i],true);Text(cap.transform,"Key",new Vector2(.02f,.15f),new Vector2(.98f,.98f),keys[i],i==1?13:19,i==3?Ink:Color.white);
                Text(controls,"Action_"+i,new Vector2(x,.12f),new Vector2(x+.20f,.34f),words[i],17);
            }
            Text(controls,"Help",new Vector2(.03f,.025f),new Vector2(.97f,.15f),"ESC: pausa · Estos controles se ocultan al comenzar",12,new Color(.35f,.43f,.6f));
            guide=Rect(root,"OccasionalBIT",new Vector2(.02f,.035f),new Vector2(.39f,.17f));guideFade=guide.gameObject.AddComponent<CanvasGroup>();guideFade.blocksRaycasts=false;guideFade.interactable=false;
            var bubble=Tile(guide,"HappySpeechBubble",new Vector2(.20f,.08f),new Vector2(1,.92f));
            guideTitle=Text(bubble.transform,"GuideName",new Vector2(.065f,.67f),new Vector2(.95f,.94f),BitLessons.Greeting,13,new Color(.04f,.55f,.65f));
            tipLabel=Text(bubble.transform,"GuideText",new Vector2(.07f,.14f),new Vector2(.94f,.70f),"",15);tipLabel.fontStyle=FontStyles.Normal;
            var portrait=Rect(guide,"CheerfulBIT",new Vector2(-.01f,.02f),new Vector2(.24f,1));portrait.gameObject.AddComponent<EducationalRobotController>().Setup(robotPrefab);
            controls.gameObject.SetActive(false);guide.gameObject.SetActive(false);
        }
        void Update()
        {
            var race=NetworkRaceManager.Instance;var player=PlayerNetworkController.Local;if(race==null||player==null||root==null)return;
            double elapsed=NetworkTime.time-race.startTime;
            if(elapsed>=0&&(Input.GetKeyDown(KeyCode.Space)||Input.GetKeyDown(KeyCode.Return)))dismissed=true;
            controls.gameObject.SetActive(RaceHudPolicy.Controls(elapsed,dismissed));
            timeLabel.text=GameRules.FormatTime(player.place>0?player.finishTime:elapsed);
            int place=Mathf.Max(1,player.liveRank);
            placeLabel.text=place+" / "+race.Players.Length;rankLabel.text=GameRules.Rank(player.checkpoint);flagsLabel.text="BANDERAS "+(player.checkpoint+1)+" / "+CourseBuilder.Instance.Checkpoints.Count;
            progress.rectTransform.anchorMax=new Vector2(Mathf.Clamp01((player.checkpoint+1f)/Mathf.Max(1,CourseBuilder.Instance.Checkpoints.Count)),1);
            stateLabel.text=player.dead?"¡TÚ PUEDES! OTRA VEZ…":player.place>0?"¡BAILA! ESPERANDO A TODOS":"RONDA "+(race.level+1)+"/2 · CAÍDAS "+player.falls;
            int tick=Mathf.Max(0,(int)System.Math.Ceiling(-elapsed));if(tick!=lastTick){lastTick=tick;if(tick>0)GameAudio.Instance?.Effect(9);}
            countdownLabel.text=elapsed<0?tick.ToString():elapsed<.8?"¡YA!":"";
            bool visible=RaceHudPolicy.Tip(elapsed,PlayerPrefs.GetInt("bit",1)==1,player.dead)&&player.place==0;
            guide.gameObject.SetActive(visible);
            if(visible)
            {
                int number=(int)((elapsed-RaceHudPolicy.FirstTip)/RaceHudPolicy.TipPeriod);
                int lesson=(lessonCursor+number)%BitLessons.All.Length;
                guideTitle.text=race.level==0&&number==0?BitLessons.Greeting:"BIT · "+BitLessons.At(lesson).Title.ToUpperInvariant();
                tipLabel.text=BitLessons.At(lesson).Text;
                if(number!=lastTip){lastTip=number;PlayerPrefs.SetInt("bitLessonCursor",(lesson+1)%BitLessons.All.Length);PlayerPrefs.Save();GameAudio.Instance?.Effect(10);}
                float phase=(float)((elapsed-RaceHudPolicy.FirstTip)%RaceHudPolicy.TipPeriod);
                guideFade.alpha=Mathf.Min(Mathf.Clamp01(phase*4),Mathf.Clamp01((RaceHudPolicy.TipDuration-phase)*4));
            }
        }
    }
    public static class HudPositionExtensions
    {
        public static int CountAhead(this PlayerNetworkController[] players,PlayerNetworkController local)
        {int n=0;foreach(var p in players)if(p!=local&&(p.place>0||CourseBuilder.Instance.Progress(p)>CourseBuilder.Instance.Progress(local)))n++;return n;}
    }
}
