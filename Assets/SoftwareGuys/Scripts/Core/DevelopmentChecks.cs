using System;
using System.Collections;
using System.Linq;
using Mirror;
using UnityEngine;

namespace SoftwareGuys
{
    // Diagnósticos optativos para instancias locales. No se activa sin --sg-check.
    public partial class DevelopmentChecks : MonoBehaviour
    {
        public static bool AutoDrive;
        public static Vector2 AutoInput;
        public static bool AutoJump;
        IEnumerator Start()
        {
            GameUI.ApplyQuality(PlayerPrefs.GetInt("quality",1));
            string[] args=Environment.GetCommandLineArgs();
            bool diagnostic=args.Any(a=>a.StartsWith("--sg-",StringComparison.Ordinal));
            if(!diagnostic && PlayerPrefs.HasKey("resolution"))
            {
                int[] widths={1280,1600,1920};int width=widths[Mathf.Clamp(PlayerPrefs.GetInt("resolution",1),0,2)];
                Screen.SetResolution(width,width*9/16,PlayerPrefs.GetInt("fullscreen",1)==1);
            }
            if(Debug.isDebugBuild&&args.Contains("--sg-room-menu-gallery")){yield return RoomMenuGallery();yield break;}
            if(Debug.isDebugBuild&&args.Contains("--sg-room-negative")){yield return NegativeRoomChecks();yield break;}
            if(Debug.isDebugBuild && (args.Contains("--sg-tournament")||args.Contains("--sg-check"))){yield return TournamentCheck(args);yield break;}
            if(Debug.isDebugBuild && args.Contains("--sg-hud-gallery")){yield return HudGallery();yield break;}
            if(Debug.isDebugBuild && args.Contains("--sg-party-gallery")){yield return PartyGallery();yield break;}
            if(Debug.isDebugBuild && args.Contains("--sg-danger-gallery")){yield return DangerGallery();yield break;}
            if(Debug.isDebugBuild && args.Contains("--sg-gallery")){yield return Gallery();yield break;}
            if(Debug.isDebugBuild && args.Contains("--sg-run-course")){yield return RunCourse(args.Contains("--night")?1:0);yield break;}
            if(!Debug.isDebugBuild || !args.Contains("--sg-check"))yield break;
            string Argument(string key,string fallback){int i=Array.IndexOf(args,key);return i>=0 && i+1<args.Length?args[i+1]:fallback;}
            string role=Argument("--role","client"),port=Argument("--port","7781");
            int count=int.Parse(Argument("--players","2"));
            PlayerPrefs.SetString("playerName",role=="host"?"HostQA":"ClienteQA"+Argument("--id","1"));
            int appearance=int.Parse(Argument("--id","0"))%4;PlayerPrefs.SetInt("character",appearance);PlayerPrefs.SetInt("accessory",appearance);
            yield return new WaitForSeconds(2);
            SoftwareGuysNetworkManager.Instance.Connect("127.0.0.1",port,role=="host",false);
            float deadline=Time.realtimeSinceStartup+35;
            while(PlayerNetworkController.Local==null && Time.realtimeSinceStartup<deadline)yield return null;
            if(PlayerNetworkController.Local==null){Debug.LogError("[QA] FAIL connection");Application.Quit(2);yield break;}
            yield return new WaitForSeconds(1);
            var local=PlayerNetworkController.Local;
            if(role!="host")
            {
                local.CmdSelectLevel(1);local.CmdStart();
                yield return new WaitForSeconds(.3f);
                Debug.Log(NetworkRaceManager.Instance.phase==RacePhase.Lobby && NetworkRaceManager.Instance.level==0?"[QA] PASS client cannot change map or start":"[QA] FAIL client authority");
            }
            local.CmdReady();
            // PlayerPrefs se comparte entre procesos del mismo usuario: cada cliente fija su identidad explícitamente.
            local.CmdAppearance(role=="host"?"HostQA":"ClienteQA"+Argument("--id","1"),appearance,0,appearance);
            local.CmdStyle(appearance+4,appearance%4);
            yield return new WaitForSeconds(.3f);if(!local.ready)local.CmdReady();
            Debug.Log("[QA] CONNECTED "+local.displayName);
            if(role=="host")
            {
                while(!NetworkRaceManager.Instance.CanStart || NetworkRaceManager.Instance.Players.Length<count)
                {if(Time.realtimeSinceStartup>deadline){Debug.LogError("[QA] FAIL ready roster");Application.Quit(3);yield break;}yield return null;}
                NetworkRaceManager.Instance.SelectLevel(int.Parse(Argument("--level","0")));
                local.CmdStart();
            }
            while(NetworkRaceManager.Instance!=null && NetworkRaceManager.Instance.phase!=RacePhase.Racing && Time.realtimeSinceStartup<deadline)yield return null;
            if(NetworkRaceManager.Instance==null || NetworkRaceManager.Instance.phase!=RacePhase.Racing){Debug.LogError("[QA] FAIL synchronized start or disconnected host");Application.Quit(4);yield break;}
            Debug.Log("[QA] PASS synchronized start; players="+NetworkRaceManager.Instance.Players.Length);
            if(role=="host")
            {
                foreach(var p in NetworkRaceManager.Instance.Players)
                    Debug.Log($"[QA] APPEARANCE {p.displayName} character={p.character} accessory={p.accessory} paint={p.paint} pattern={p.pattern}");
                var race=NetworkRaceManager.Instance;
                race.endTime=NetworkTime.time-600;yield return new WaitForSeconds(.25f);
                Debug.Log(race.phase==RacePhase.Racing&&race.winner.Length==0?"[QA] PASS race cannot expire without winner":"[QA] FAIL race timed out without winner");
                race.CheckAllFinished();Debug.Log(race.phase==RacePhase.Racing?"[QA] PASS empty finish list cannot end race":"[QA] FAIL no-winner results");race.endTime=0;
                int paintBefore=local.paint;local.CmdStyle(11,3);yield return new WaitForSeconds(.1f);
                Debug.Log(local.paint==paintBefore?"[QA] PASS style locked during race":"[QA] FAIL style race lock");
                for(int em=0;em<5;em++){local.CmdEmote(em);yield return new WaitForSeconds(.1f);Debug.Log(local.emote==em&&local.emoteUntil>NetworkTime.time?"[QA] PASS emote "+em:"[QA] FAIL emote "+em);yield return new WaitForSeconds(.4f);}
                local.CmdEmote(1);yield return new WaitForSeconds(.1f);AutoDrive=true;AutoInput=Vector2.up;yield return new WaitForSeconds(.16f);AutoDrive=false;AutoInput=Vector2.zero;
                Debug.Log(local.emoteUntil<=NetworkTime.time?"[QA] PASS movement cancels emote":"[QA] FAIL movement emote cancel");
                local.CancelEmote();
                local.TouchCheckpoint(1);
                if(local.checkpoint!=-1)Debug.LogError("[QA] FAIL checkpoint skip");else Debug.Log("[QA] PASS rejected checkpoint skip");
                race.RegisterFinish(local);
                if(local.place!=0)Debug.LogError("[QA] FAIL invalid finish");else Debug.Log("[QA] PASS rejected invalid finish");
                Debug.Log(FindObjectsByType<CoursePortal>(FindObjectsSortMode.None).Length==0?"[QA] PASS portals removed":"[QA] FAIL portals remain");
                local.CmdEmote(1);yield return new WaitForSeconds(.1f);local.CancelEmote();local.MarkImpact();yield return new WaitForSeconds(.2f);
                Debug.Log(local.GetComponent<PlayerAnimationController>().CurrentState==SoftwaritoAnimationState.Pushed?"[QA] PASS pushed animation":"[QA] FAIL pushed animation");
                yield return new WaitForSeconds(.5f);
                Debug.Log(local.GetComponent<PlayerAnimationController>().CurrentState==SoftwaritoAnimationState.Recover?"[QA] PASS recovery animation":"[QA] FAIL recovery animation");
                local.Teleport(new Vector3(0,8,7),Quaternion.identity);
                bool hit=local.ApplyImpact(new Vector3(34,14,0),1.7f);
                yield return new WaitForSeconds(.2f);
                Debug.Log(hit && local.Body.linearVelocity.x>30 && local.GetComponent<PlayerAnimationController>().CurrentState==SoftwaritoAnimationState.Knockdown?"[QA] PASS ballistic knockdown preserves launch":"[QA] FAIL ballistic knockdown");
                Debug.Log(!local.ApplyImpact(Vector3.one,1)?"[QA] PASS impact cooldown":"[QA] FAIL impact cooldown");
                local.TouchCheckpoint(0);local.Die();yield return new WaitForSeconds(.2f);
                Debug.Log(local.GetComponent<PlayerAnimationController>().CurrentState==SoftwaritoAnimationState.VoidDeath?"[QA] PASS void animation":"[QA] FAIL void animation");
                yield return new WaitForSeconds(1.8f);
                if(local.dead || local.falls!=1 || Vector3.Distance(local.transform.position,CourseBuilder.Instance.Checkpoints[0])>3)Debug.LogError("[QA] FAIL respawn");else Debug.Log("[QA] PASS respawn checkpoint");
                local.Die();yield return new WaitForSeconds(.2f);
                Debug.Log(local.GetComponent<PlayerAnimationController>().CurrentState==SoftwaritoAnimationState.VoidDeath?"[QA] PASS cloud fall animation":"[QA] FAIL cloud fall animation");
                yield return new WaitForSeconds(1.8f);
                // Estas llamadas prueban reglas del servidor; no equivalen a completar el recorrido jugando.
                foreach(var p in race.Players)
                {
                    for(int i=p.checkpoint+1;i<CourseBuilder.Instance.Checkpoints.Count;i++)p.TouchCheckpoint(i);
                    race.RegisterFinish(p);
                }
                if(race.phase!=RacePhase.Results)Debug.LogError("[QA] FAIL results");else Debug.Log("[QA] PASS ordered results");
                yield return new WaitForSeconds(3);race.ReturnToLobby();yield return new WaitForSeconds(2);
                Debug.Log(race.phase==RacePhase.Lobby?"[QA] PASS return to lobby":"[QA] FAIL return to lobby");
                foreach(var p in race.Players)p.ready=true;
                race.StartRace();yield return new WaitForSeconds(4);
                Debug.Log(race.phase==RacePhase.Racing?"[QA] PASS second race":"[QA] FAIL second race");
                yield return new WaitForSeconds(2);SoftwareGuysNetworkManager.Instance.Leave();
            }
            else
            {
                var seen=new System.Collections.Generic.HashSet<int>();bool colors=false;float until=Time.realtimeSinceStartup+27;
                while(Time.realtimeSinceStartup<until)
                {
                    if(NetworkRaceManager.Instance==null)break;
                    foreach(var remote in NetworkRaceManager.Instance.Players.Where(p=>!p.isLocalPlayer))
                    {
                        if(remote.emote>=0&&remote.emoteUntil>NetworkTime.time)seen.Add(remote.emote);
                        if(remote.paint==4&&remote.pattern==0)colors=true;
                    }
                    yield return null;
                }
                Debug.Log(seen.Count==5?"[QA] PASS all five remote emotes synchronized":"[QA] FAIL remote emote synchronization count="+seen.Count);
                Debug.Log(colors?"[QA] PASS remote custom color synchronized":"[QA] FAIL remote custom color");
            }
            Debug.Log("[QA] COMPLETE");Application.Quit();
        }
        IEnumerator HudGallery()
        {
            System.IO.Directory.CreateDirectory("Evidence");
            yield return new WaitForSeconds(2);
            Debug.Log(FindObjectsByType<UnityEngine.UI.Button>(FindObjectsSortMode.None).All(b=>b.name!="Button_Learn"&&b.name!="Learning_Next")?"[PARKOUR] PASS no workshop menu":"[PARKOUR] FAIL workshop remains");
            SoftwareGuysNetworkManager.Instance.Connect("127.0.0.1","7798",true,true);
            yield return new WaitForSeconds(2);var race=NetworkRaceManager.Instance;var player=PlayerNetworkController.Local;
            for(int level=0;level<2;level++)
            {
                if(level>0){race.ReturnToLobby();yield return new WaitForSeconds(.5f);}
                race.SelectLevel(level);player.CmdReady();yield return new WaitForSeconds(.5f);player.CmdStart();
                yield return new WaitForSeconds(1);yield return Capture("HUD_Controls_"+level);
                yield return new WaitForSeconds(7);var hud=FindAnyObjectByType<PlayfulRaceHud>();
                Debug.Log(!hud.ControlsVisible&&!hud.GuideVisible?"[HUD] PASS controls end and BIT initially hidden level="+level:"[HUD] FAIL persistent overlay");
                yield return Capture("HUD_Clean_"+level);yield return Capture("RealCloud_Game_"+level);
                if(level==0)
                {
                    while(NetworkTime.time-race.startTime<16)yield return null;
                    Debug.Log(hud.GuideVisible?"[HUD] PASS occasional guide appears":"[HUD] FAIL guide did not appear");yield return Capture("HUD_BIT_Happy");
                    var visibleText=FindObjectsByType<TMPro.TMP_Text>(FindObjectsSortMode.None).Select(t=>t.text).ToArray();
                    Debug.Log(visibleText.Count(t=>t.IndexOf("hola",StringComparison.OrdinalIgnoreCase)>=0)==1?"[LEARN] PASS greeting appears once":"[LEARN] FAIL repeated greeting");
                    while(NetworkTime.time-race.startTime<23)yield return null;
                    Debug.Log(hud.GuideVisible?"[HUD] PASS guide remains visible for reading":"[HUD] FAIL short guide duration");yield return Capture("BIT_Ingeniero_Extended");
                    while(NetworkTime.time-race.startTime<26)yield return null;
                    Debug.Log(!hud.GuideVisible?"[HUD] PASS entire guide disappears":"[HUD] FAIL empty guide panel");yield return Capture("HUD_BIT_Hidden");
                    double realStart=race.startTime;bool allFit=true;
                    for(int lesson=0;lesson<BitLessons.All.Length;lesson++)
                    {
                        race.startTime=NetworkTime.time-(RaceHudPolicy.FirstTip+lesson*RaceHudPolicy.TipPeriod+1);yield return null;Canvas.ForceUpdateCanvases();
                        var texts=FindObjectsByType<TMPro.TextMeshProUGUI>(FindObjectsSortMode.None);
                        foreach(var text in texts.Where(t=>t.name=="GuideText"||t.name=="GuideName")){text.ForceMeshUpdate();if(text.isTextOverflowing)allFit=false;}
                        if(lesson==1||lesson==6||lesson==11)yield return Capture("BIT_InGame_"+lesson);
                    }
                    race.startTime=realStart;yield return null;
                    Debug.Log(allFit?"[PARKOUR] PASS all 40 educational tips fit during gameplay":"[PARKOUR] FAIL tip overflow");
                }
                Debug.Log(FindObjectsByType<CoursePortal>(FindObjectsSortMode.None).Length==0?"[HUD] PASS no portals level="+level:"[HUD] FAIL portal remains");
                var computer=FindAnyObjectByType<VictoryComputer>();player.StopMotion();player.Teleport(computer.transform.position+Vector3.back*1.1f,Quaternion.identity);yield return new WaitForSeconds(.2f);
                Debug.Log(player.place==0&&race.phase==RacePhase.Racing?"[PARKOUR] PASS computer rejects missing flags level="+level:"[PARKOUR] FAIL computer bypass");
                player.StopMotion();player.Teleport(CourseBuilder.Instance.StartPosition(0),Quaternion.identity);
                var audio=GameAudio.Instance;
                float musicPeak=0;for(int sample=0;sample<12;sample++){yield return new WaitForSeconds(.05f);musicPeak=Mathf.Max(musicPeak,audio.MusicOutputPeak());}
                Debug.Log(audio.MusicPlaying&&audio.MusicVolume>.02f&&musicPeak>.00001f?"[WORLDS] PASS gameplay music has audible output level="+level+" clip="+audio.MusicName:"[WORLDS] FAIL gameplay music level="+level+" playing="+audio.MusicPlaying+" volume="+audio.MusicVolume+" peak="+musicPeak+" clip="+audio.MusicName);
                var feature=level==0?FindObjectsByType<SharkPatrol>(FindObjectsSortMode.None).OrderBy(t=>t.transform.position.z).First().transform:FindObjectsByType<ImpactHazard>(FindObjectsSortMode.None).First(h=>h.name=="Night_Spike_Gate").transform;
                if(level==0)
                {
                    Vector3 first=feature.position;yield return new WaitForSeconds(.3f);Vector3 second=feature.position;
                    Debug.Log(Mathf.Abs(first.y-second.y)<.001f&&Mathf.Abs(first.z-second.z)<.001f&&Mathf.Abs(first.x-second.x)>.1f?"[HUD] PASS straight flying shark level=0":"[HUD] FAIL shark trajectory");
                }
                var cam=Camera.main;var behaviours=cam.GetComponents<MonoBehaviour>();foreach(var b in behaviours)b.enabled=false;
                var canvases=FindObjectsByType<Canvas>(FindObjectsSortMode.None);foreach(var c in canvases)c.enabled=false;
                cam.transform.position=level==0?new Vector3(16,10,4):new Vector3(22,14,70);cam.transform.LookAt(level==0?new Vector3(0,-1,32):new Vector3(2,1,115));yield return Capture(level==0?"World_Day_Overview":"World_Night_Overview");
                cam.transform.position=feature.position+new Vector3(7,3,-7);cam.transform.LookAt(feature.position);yield return Capture("World_Exclusive_Trap_"+level);
                foreach(var c in canvases)c.enabled=true;foreach(var b in behaviours)b.enabled=true;
                player.StopMotion();player.Teleport(feature.position-Vector3.up*.8f,Quaternion.identity);yield return new WaitForSeconds(.15f);
                Debug.Log(player.knockdownUntil>NetworkTime.time&&player.Body.linearVelocity.magnitude>20?"[WORLDS] PASS exclusive trap launches player level="+level:"[WORLDS] FAIL exclusive trap collision level="+level);
                yield return new WaitForSeconds(2.2f);player.StopMotion();player.dead=false;
                var finalPads=FindObjectsByType<Transform>(FindObjectsSortMode.None).Where(t=>t.name.StartsWith("Final_Pad_")).OrderBy(t=>t.name).ToArray();
                player.Teleport(finalPads[0].position+Vector3.up*.5f,Quaternion.identity);yield return new WaitForSeconds(.2f);
                int fallsBefore=player.falls;Vector3 direction=finalPads[1].position-finalPads[0].position;direction.y=0;direction.Normalize();
                Vector3 relative=Quaternion.Euler(0,-PlayerCameraController.Yaw,0)*direction;AutoInput=new Vector2(relative.x,relative.z);AutoDrive=true;AutoJump=true;
                yield return new WaitForSeconds(.08f);AutoJump=false;yield return new WaitForSeconds(.64f);AutoDrive=false;AutoInput=Vector2.zero;yield return new WaitForSeconds(.4f);
                bool landed=Physics.SphereCast(player.transform.position+Vector3.up*.42f,.28f,Vector3.down,out RaycastHit landing,.22f,~LayerMask.GetMask("Player"),QueryTriggerInteraction.Ignore)&&landing.collider.name==finalPads[1].name;
                Debug.Log(landed&&player.falls==fallsBefore?"[PARKOUR] PASS real jump between separated platforms level="+level:"[PARKOUR] FAIL jump landing position="+player.transform.position);
                player.StopMotion();player.Teleport(finalPads[5].position+Vector3.up*.5f,Quaternion.identity);yield return new WaitForSeconds(.3f);yield return Capture("Parkour_Final_Play_"+level);yield return Capture("World_Small_Player_"+level);
                foreach(var b in behaviours)b.enabled=false;foreach(var c in canvases)c.enabled=false;
                cam.transform.position=new Vector3(computer.transform.position.x+12,12,computer.transform.position.z-40);cam.transform.LookAt(new Vector3(computer.transform.position.x,1,computer.transform.position.z-20));yield return Capture("Parkour_Final_Path_"+level);
                cam.transform.position=computer.transform.position+new Vector3(7,5,-10);cam.transform.LookAt(computer.transform.position+Vector3.up*2.5f);yield return Capture("Victory_Computer_"+level);
                foreach(var c in canvases)c.enabled=true;foreach(var b in behaviours)b.enabled=true;
                for(int i=player.checkpoint+1;i<10;i++)player.TouchCheckpoint(i);
                player.StopMotion();player.Teleport(computer.transform.position+Vector3.back*1.1f,Quaternion.identity);yield return new WaitForSeconds(.25f);
                Debug.Log(player.place==1&&race.phase==RacePhase.Results?"[PARKOUR] PASS computer trigger grants victory level="+level:"[PARKOUR] FAIL computer victory");yield return new WaitForSeconds(.5f);
            }
            Debug.Log("[HUD] Gallery COMPLETE");SoftwareGuysNetworkManager.Instance.Leave();Application.Quit();
        }
        IEnumerator PartyGallery()
        {
            System.IO.Directory.CreateDirectory("Evidence");
            int oldHat=PlayerPrefs.GetInt("accessory"),oldPaint=PlayerPrefs.GetInt("paint",0),oldPattern=PlayerPrefs.GetInt("pattern"),oldOutfit=PlayerPrefs.GetInt("outfit");
            float oldRotation=PlayerPrefs.GetFloat("previewRotation",15);PlayerPrefs.SetFloat("previewRotation",0);
            yield return new WaitForSeconds(2);
            for(int i=0;i<3;i++)
            {
                PlayerPrefs.SetInt("paint",i==0?5:i==1?7:2);PlayerPrefs.SetInt("pattern",i+1);PlayerPrefs.SetInt("accessory",i==0?4:i==1?7:8);PlayerPrefs.SetInt("outfit",i==0?0:i==1?4:6);
                GameUI.Instance.Navigate("Vestidor");yield return new WaitForSeconds(.7f);yield return Capture("Party_0"+i+"_Wardrobe");
            }
            var preview=FindObjectsByType<PlayerAppearance>(FindObjectsSortMode.None).First(a=>a.transform.parent!=null&&a.transform.parent.name=="PreviewSoftwaritos");
            for(int i=0;i<5;i++){var animation=preview.GetComponent<PlayerAnimationController>();animation.previewEmote=i;animation.previewEmoteUntil=Time.time+3.4f;yield return new WaitForSeconds(.5f);yield return Capture("Party_Emote_"+(i+1));}
            PlayerPrefs.SetInt("accessory",4);PlayerPrefs.SetInt("outfit",0);PlayerPrefs.SetInt("paint",5);PlayerPrefs.SetInt("pattern",2);
            GameUI.Instance.Navigate("Inicio");
            SoftwareGuysNetworkManager.Instance.Connect("127.0.0.1","7793",true,true);yield return new WaitForSeconds(2);
            var race=NetworkRaceManager.Instance;var player=PlayerNetworkController.Local;
            for(int level=0;level<2;level++)
            {
                if(level>0){race.ReturnToLobby();yield return new WaitForSeconds(.5f);}
                race.SelectLevel(level);player.CmdReady();yield return new WaitForSeconds(.5f);player.CmdStart();yield return new WaitForSeconds(4);
                yield return Capture("Party_Play_"+level);
                var cam=Camera.main;var behaviours=cam.GetComponents<MonoBehaviour>();foreach(var b in behaviours)b.enabled=false;
                var canvases=FindObjectsByType<Canvas>(FindObjectsSortMode.None);foreach(var c in canvases)c.enabled=false;
                cam.transform.position=new Vector3(22,17,2);cam.transform.LookAt(new Vector3(0,0,55));yield return Capture("Party_Map_"+level);
                var shark=FindObjectsByType<SharkPatrol>(FindObjectsSortMode.None).First();
                float deadline=Time.time+8;while(shark.transform.position.y<-.5f&&Time.time<deadline)yield return null;
                cam.transform.position=shark.transform.position+new Vector3(5,2,5);cam.transform.LookAt(shark.transform.position);yield return Capture("Party_Shark_"+level);
                foreach(var c in canvases)c.enabled=true;foreach(var b in behaviours)b.enabled=true;
                player.StopMotion();player.dead=false;for(int i=player.checkpoint+1;i<10;i++)player.TouchCheckpoint(i);race.RegisterFinish(player);yield return new WaitForSeconds(.5f);
            }
            PlayerPrefs.SetInt("accessory",oldHat);PlayerPrefs.SetInt("paint",oldPaint);PlayerPrefs.SetInt("pattern",oldPattern);PlayerPrefs.SetInt("outfit",oldOutfit);PlayerPrefs.SetFloat("previewRotation",oldRotation);PlayerPrefs.Save();
            Debug.Log("[PARTY] Gallery COMPLETE");SoftwareGuysNetworkManager.Instance.Leave();Application.Quit();
        }
        IEnumerator DangerGallery()
        {
            System.IO.Directory.CreateDirectory("Evidence");
            yield return new WaitForSeconds(2);
            SoftwareGuysNetworkManager.Instance.Connect("127.0.0.1","7792",true,true);
            yield return new WaitForSeconds(2);
            var race=NetworkRaceManager.Instance;var player=PlayerNetworkController.Local;
            for(int level=0;level<2;level++)
            {
                if(level>0){race.ReturnToLobby();yield return new WaitForSeconds(.5f);}
                race.SelectLevel(level);player.CmdReady();yield return new WaitForSeconds(.5f);player.CmdStart();yield return new WaitForSeconds(4);
                yield return Capture(level==0?"09_Danger_Day_Play":"10_Danger_Night_Play");
                var cam=Camera.main;var behaviours=cam.GetComponents<MonoBehaviour>();
                foreach(var b in behaviours)b.enabled=false;
                var canvases=FindObjectsByType<Canvas>(FindObjectsSortMode.None);foreach(var c in canvases)c.enabled=false;
                cam.transform.position=new Vector3(17,13,-3);cam.transform.LookAt(new Vector3(0,0,31));
                yield return Capture(level==0?"11_Day_Map":"12_Night_Map");
                var mace=FindObjectsByType<ImpactHazard>(FindObjectsSortMode.None).FirstOrDefault(h=>h.name=="Impact_Head");
                if(mace!=null){cam.transform.position=mace.transform.position+new Vector3(9,5,-10);cam.transform.LookAt(mace.transform.position);yield return Capture(level==0?"13_Spiked_Mace":"14_Neon_Mace");}
                if(mace!=null)
                {
                    player.StopMotion();player.Teleport(mace.transform.position,Quaternion.identity);
                    yield return new WaitForSeconds(.12f);
                    bool struck=player.knockdownUntil>NetworkTime.time && player.Body.linearVelocity.magnitude>25;
                    Debug.Log(struck?"[DANGER] PASS actual mace trigger launches and knocks down level="+level:"[DANGER] FAIL mace trigger level="+level);
                    cam.transform.position=player.transform.position+new Vector3(5,2,-6);cam.transform.LookAt(player.transform.position+Vector3.up*.8f);
                    yield return Capture(level==0?"15_Actual_Knockdown":"16_Neon_Knockdown");
                }
                foreach(var c in canvases)c.enabled=true;foreach(var b in behaviours)b.enabled=true;
                player.StopMotion();player.dead=false;
                for(int i=player.checkpoint+1;i<10;i++)player.TouchCheckpoint(i);race.RegisterFinish(player);
                yield return new WaitForSeconds(.5f);
            }
            Debug.Log("[DANGER] Gallery COMPLETE");SoftwareGuysNetworkManager.Instance.Leave();Application.Quit();
        }
        IEnumerator Gallery()
        {
            System.IO.Directory.CreateDirectory("Evidence");
            yield return new WaitForSeconds(3);
            yield return Capture("01_Menu");
            GameUI.Instance.Navigate("Configuración");yield return new WaitForSeconds(.6f);yield return Capture("07_Configuracion");
            GameUI.Instance.Navigate("Crear partida");yield return new WaitForSeconds(.6f);yield return Capture("08_Conexion");
            GameUI.Instance.Navigate("Vestidor");yield return new WaitForSeconds(1);yield return Capture("02_Vestidor");
            GameUI.Instance.Navigate("Inicio");
            PlayerPrefs.SetString("playerName","NOVA");
            SoftwareGuysNetworkManager.Instance.Connect("127.0.0.1","7789",true,true);
            yield return new WaitForSeconds(2);yield return Capture("03_Sala");
            PlayerNetworkController.Local.CmdReady();yield return new WaitForSeconds(.5f);PlayerNetworkController.Local.CmdStart();
            yield return new WaitForSeconds(4);yield return Capture("04_CloudCode");
            var race=NetworkRaceManager.Instance;var player=PlayerNetworkController.Local;
            for(int i=0;i<10;i++)player.TouchCheckpoint(i);race.RegisterFinish(player);
            yield return new WaitForSeconds(2);yield return Capture("05_Resultados");
            race.ReturnToLobby();yield return new WaitForSeconds(.5f);race.SelectLevel(1);player.CmdReady();yield return new WaitForSeconds(.5f);player.CmdStart();
            yield return new WaitForSeconds(4);yield return Capture("06_NeonWater");
            SoftwareGuysNetworkManager.Instance.Leave();yield return new WaitForSeconds(.5f);Application.Quit();
        }
        IEnumerator Capture(string name)
        {
            yield return new WaitForEndOfFrame();
            // Captura real fuera de pantalla, incluso con la ventana de prueba oculta.
            var camera=Camera.main;var canvas=FindAnyObjectByType<Canvas>();
            var target=new RenderTexture(1280,720,24);target.Create();
            var previous=camera.targetTexture;var previousActive=RenderTexture.active;
            if(canvas!=null){canvas.renderMode=RenderMode.ScreenSpaceCamera;canvas.worldCamera=camera;canvas.planeDistance=.4f;}
            camera.targetTexture=target;camera.Render();RenderTexture.active=target;
            var texture=new Texture2D(1280,720,TextureFormat.RGB24,false);texture.ReadPixels(new Rect(0,0,1280,720),0,0);texture.Apply();
            System.IO.File.WriteAllBytes("Evidence/"+name+".png",texture.EncodeToPNG());
            if(canvas!=null)canvas.renderMode=RenderMode.ScreenSpaceOverlay;
            camera.targetTexture=previous;RenderTexture.active=previousActive;target.Release();Destroy(target);Destroy(texture);
            yield return new WaitForSeconds(.2f);
        }
        IEnumerator RunCourse(int level)
        {
            yield return new WaitForSeconds(2);PlayerPrefs.SetString("playerName","RunnerQA");
            SoftwareGuysNetworkManager.Instance.Connect("127.0.0.1","7790",true,true);
            yield return new WaitForSeconds(1);var race=NetworkRaceManager.Instance;var player=PlayerNetworkController.Local;
            race.SelectLevel(level);player.CmdReady();yield return new WaitForSeconds(.5f);player.CmdStart();
            yield return new WaitForSeconds(4);AutoDrive=true;
            float deadline=Time.realtimeSinceStartup+180;int previous=-1;
            while(race.phase==RacePhase.Racing && Time.realtimeSinceStartup<deadline)
            {
                int next=Mathf.Min(player.checkpoint+1,9);
                Vector3 target=CourseBuilder.Instance.Checkpoints[next];
                if(player.checkpoint==9)target+=Vector3.forward*10;
                Vector3 delta=target-player.transform.position;
                AutoInput=new Vector2(Mathf.Clamp(delta.x*.6f,-1,1),delta.z>.5f?1:0).normalized;
                AutoJump=Time.time%1.05f<.07f;
                if(previous!=player.checkpoint){previous=player.checkpoint;Debug.Log($"[RUN] checkpoint={previous} falls={player.falls} position={player.transform.position}");}
                yield return null;
            }
            AutoDrive=false;AutoInput=Vector2.zero;
            Debug.Log(player.place>0?$"[RUN] PASS level={level} time={player.finishTime:F2} falls={player.falls}":$"[RUN] PENDING level={level} checkpoint={player.checkpoint} falls={player.falls}");
            SoftwareGuysNetworkManager.Instance.Leave();Application.Quit();
        }
    }
}
