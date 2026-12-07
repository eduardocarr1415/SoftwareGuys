using System;
using System.Linq;
using Mirror;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace SoftwareGuys
{
    public class GameUI : MonoBehaviour
    {
        public static GameUI Instance;
        public EducationalTipDatabase tips;
        public GameObject previewPrefab;
        public bool BlockInput=>modal || !IsRacing;
        bool IsRacing=>NetworkRaceManager.Instance!=null && NetworkRaceManager.Instance.phase is RacePhase.Racing or RacePhase.Countdown;
        Canvas canvas;
        RectTransform root,content,overlay;
        TMP_Text status,roster;
        Button start;
        TMP_InputField nameInput,ipInput,portInput;
        bool modal;
        string screen="",page="Inicio";
        Transform previews;
        PlayerAppearance selectedPreview;
        static Sprite roundedSprite;
        readonly Color navy=new Color(.035f,.055f,.15f,.93f),purple=new Color(.38f,.22f,.78f),gold=new Color(1,.76f,.17f),cyan=new Color(.025f,.62f,.77f);

        void Awake()
        {
            Instance=this;
            var go=new GameObject("UI_SoftwareGuys",typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster));
            canvas=go.GetComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceOverlay;
            var scaler=go.GetComponent<CanvasScaler>();scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;scaler.referenceResolution=new Vector2(1280,720);scaler.matchWidthOrHeight=.5f;
            root=go.GetComponent<RectTransform>();
            var events=FindAnyObjectByType<EventSystem>();
            if(events==null)events=new GameObject("EventSystem",typeof(EventSystem),typeof(StandaloneInputModule)).GetComponent<EventSystem>();
            if(events.GetComponent<BaseInputModule>()==null)events.gameObject.AddComponent<StandaloneInputModule>();
            Cursor.lockState=CursorLockMode.None;Cursor.visible=true;
        }
        void Update()
        {
            var race=NetworkRaceManager.Instance;
            string desired=race==null?"Menu":race.phase.ToString();
            if(screen!=desired){screen=desired;page="Inicio";modal=false;Build();}
            if(Input.GetKeyDown(KeyCode.Escape))
            {
                if(modal){modal=false;Build();}
                else if(IsRacing){modal=true;BuildPause();}
                else{page="Inicio";Build();}
            }
            if(status!=null)status.text=SoftwareGuysNetworkManager.ConnectionMessage;
            if(page=="Vestidor" && selectedPreview!=null)selectedPreview.transform.Rotate(Vector3.up,Time.deltaTime*PlayerPrefs.GetFloat("previewRotation",15));
            if(race==null)return;
            var players=race.Players;
            if(roster!=null && race.phase==RacePhase.Lobby)
                roster.text=string.Join("\n\n",players.OrderBy(p=>p.slot).Select(p=>$"<color=#{ColorUtility.ToHtmlStringRGB(GameRules.CharacterColors[p.character])}>{GameRules.CharacterNames[p.character]}</color>  {p.displayName} {(p.isLocalPlayer?"(TÚ)":"")}\n{(p.ready?"<color=#86E59A>PREPARADO</color>":"Eligiendo…")}  ·  {GameRules.OutfitNames[p.outfit]} / {GameRules.AccessoryNames[p.accessory]}"));
            if(start!=null)start.interactable=NetworkServer.active && race.CanStart;
            if(Input.GetKeyDown(KeyCode.Return) && !modal && race.phase==RacePhase.Lobby && NetworkServer.active)PlayerNetworkController.Local?.CmdStart();

        }
        void Clear()
        {
            for(int i=root.childCount-1;i>=0;i--){root.GetChild(i).gameObject.SetActive(false);Destroy(root.GetChild(i).gameObject);}
            if(previews!=null)Destroy(previews.gameObject);
            previews=null;selectedPreview=null;roster=null;status=null;start=null;overlay=null;
        }
        void Build()
        {
            Clear();
            if(IsRacing){BuildHud();return;}
            var backdrop=Box(root,"FrontendBackdrop",Vector2.zero,Vector2.one);backdrop.gameObject.AddComponent<FrontendBackdropGraphic>();
            CourseBuilder.Instance?.SetWardrobeView(page=="Vestidor");
            var race=NetworkRaceManager.Instance;
            if(race!=null && race.phase==RacePhase.Results){BuildResults();return;}
            if(page=="Vestidor"){BuildWardrobe();return;}
            if(page=="Configuración"){BuildSettings();return;}
            if(page=="Cómo jugar" || page=="Créditos"){BuildInfo();return;}
            if(page=="Crear partida" || page=="Unirse"){BuildConnection();return;}
            if(race!=null){BuildLobby();return;}
            BuildMenu();
        }
        RectTransform Box(Transform parent,string name,Vector2 min,Vector2 max,Color? color=null)
        {
            var go=new GameObject(name,typeof(RectTransform),typeof(CanvasRenderer));var rect=go.GetComponent<RectTransform>();rect.SetParent(parent,false);rect.anchorMin=min;rect.anchorMax=max;rect.offsetMin=Vector2.zero;rect.offsetMax=Vector2.zero;
            if(color.HasValue){var background=go.AddComponent<Image>();StyleImage(background,color.Value);background.raycastTarget=false;}return rect;
        }
        static void StyleImage(Image image,Color color)
        {
            if(roundedSprite==null)
            {
                const int size=96;const float radius=18;
                var texture=new Texture2D(size,size,TextureFormat.RGBA32,false){name="UI_RoundedPanel",filterMode=FilterMode.Bilinear,wrapMode=TextureWrapMode.Clamp};
                var pixels=new Color[size*size];
                for(int y=0;y<size;y++)for(int x=0;x<size;x++)
                {
                    float dx=Mathf.Max(radius-Mathf.Min(x,size-1-x),0),dy=Mathf.Max(radius-Mathf.Min(y,size-1-y),0);
                    pixels[y*size+x]=new Color(1,1,1,Mathf.Clamp01(radius-Mathf.Sqrt(dx*dx+dy*dy)+.5f));
                }
                texture.SetPixels(pixels);texture.Apply();
                roundedSprite=Sprite.Create(texture,new Rect(0,0,size,size),new Vector2(.5f,.5f),100,0,SpriteMeshType.FullRect,new Vector4(radius,radius,radius,radius));
            }
            image.sprite=roundedSprite;image.type=Image.Type.Sliced;image.color=color;
        }
        TMP_Text Label(Transform parent,string text,int size=24,Color? color=null)
        {
            var go=new GameObject("Text",typeof(RectTransform),typeof(TextMeshProUGUI));go.transform.SetParent(parent,false);
            var label=go.GetComponent<TextMeshProUGUI>();label.text=text;label.fontSize=size;label.enableAutoSizing=true;label.fontSizeMin=size*.75f;label.fontSizeMax=size;label.color=color??Color.white;label.alignment=TextAlignmentOptions.Center;label.textWrappingMode=TextWrappingModes.Normal;label.richText=true;label.raycastTarget=false;
            var layout=go.AddComponent<LayoutElement>();layout.minHeight=size*1.5f;layout.preferredHeight=size*1.6f;
            return label;
        }
        TMP_Text FixedLabel(Vector2 min,Vector2 max,string text,int size=24,Color? color=null)
        { var container=Box(root,"TextAnchor",min,max);var label=Label(container,text,size,color);Stretch(label.rectTransform);return label; }
        void Stretch(RectTransform rect){rect.anchorMin=Vector2.zero;rect.anchorMax=Vector2.one;rect.offsetMin=Vector2.zero;rect.offsetMax=Vector2.zero;}
        RectTransform Panel(string title,Vector2 min,Vector2 max)
        {
            var panel=Box(root,title,min,max,navy);
            var border=panel.gameObject.AddComponent<Outline>();border.effectColor=new Color(.5f,.72f,1,.26f);border.effectDistance=new Vector2(1,-1);
            var layout=panel.gameObject.AddComponent<VerticalLayoutGroup>();layout.padding=new RectOffset(26,26,24,24);layout.spacing=12;layout.childControlHeight=true;layout.childForceExpandHeight=false;layout.childControlWidth=true;layout.childForceExpandWidth=true;
            var heading=Label(panel,title,26,Color.white);heading.fontStyle=FontStyles.Bold;return panel;
        }
        Button Action(Transform parent,string text,Action callback,Color? color=null)
        {
            var go=new GameObject(text,typeof(RectTransform),typeof(Image),typeof(Button),typeof(LayoutElement));go.transform.SetParent(parent,false);
            StyleImage(go.GetComponent<Image>(),color??purple);
            var outline=go.AddComponent<Outline>();outline.effectColor=new Color(.85f,.94f,1,.5f);outline.effectDistance=new Vector2(1,-1);
            var shadow=go.AddComponent<Shadow>();shadow.effectColor=new Color(.015f,.02f,.085f,.65f);shadow.effectDistance=new Vector2(0,-4);
            var button=go.GetComponent<Button>();button.targetGraphic=go.GetComponent<Image>();var colors=button.colors;colors.highlightedColor=new Color(1.16f,1.16f,1.16f);colors.pressedColor=new Color(.78f,.86f,1);colors.disabledColor=new Color(.5f,.5f,.6f,.55f);colors.fadeDuration=.12f;colors.colorMultiplier=1;button.colors=colors;
            go.GetComponent<LayoutElement>().preferredHeight=46;go.AddComponent<MenuButtonFeedback>();
            var label=Label(go.transform,text,21,(color.HasValue&&color.Value==gold)?navy:Color.white);Stretch(label.rectTransform);
            label.fontStyle=FontStyles.Bold;
            button.onClick.AddListener(()=>{GameAudio.Instance?.Effect(6);callback();});return button;
        }
        TMP_InputField Field(Transform parent,string caption,string value,int limit)
        {
            var go=new GameObject(caption,typeof(RectTransform),typeof(Image),typeof(TMP_InputField),typeof(LayoutElement));go.transform.SetParent(parent,false);StyleImage(go.GetComponent<Image>(),new Color(.13f,.18f,.29f));go.GetComponent<LayoutElement>().preferredHeight=40;
            var label=Label(go.transform,"",20);Stretch(label.rectTransform);label.rectTransform.offsetMin=new Vector2(12,0);label.alignment=TextAlignmentOptions.MidlineLeft;label.richText=false;
            var field=go.GetComponent<TMP_InputField>();field.textViewport=go.GetComponent<RectTransform>();field.textComponent=(TextMeshProUGUI)label;field.characterLimit=limit;field.text=value;return field;
        }
        public void Navigate(string next){page=next;Build();}
        void IdentityFields(Transform parent)
        {
            nameInput=Field(parent,"Tu nombre",PlayerPrefs.GetString("playerName","Jugador"),16);nameInput.onEndEdit.AddListener(value=>PlayerPrefs.SetString("playerName",value));
            ipInput=Field(parent,"IP",PlayerPrefs.GetString("ip","127.0.0.1"),45);ipInput.onEndEdit.AddListener(value=>PlayerPrefs.SetString("ip",value));
            portInput=Field(parent,"Puerto",PlayerPrefs.GetString("port","7777"),5);portInput.onEndEdit.AddListener(value=>PlayerPrefs.SetString("port",value));
        }
        void Connect(bool host,bool solo)
        {
            PlayerPrefs.SetString("playerName",nameInput.text);PlayerPrefs.Save();
            SoftwareGuysNetworkManager.Instance.Connect(ipInput.text,portInput.text,host,solo);
        }
        Button FixedAction(Vector2 min,Vector2 max,string text,Action callback,Color? color=null)
        {
            var holder=Box(root,"ActionAnchor",min,max);
            var button=Action(holder,text,callback,color);Stretch(button.GetComponent<RectTransform>());return button;
        }
        void PageHeader(string kicker,string title,string subtitle)
        {
            FixedLabel(new Vector2(.41f,.89f),new Vector2(.96f,.94f),kicker,16,new Color(.66f,.88f,1));
            var heading=FixedLabel(new Vector2(.4f,.77f),new Vector2(.97f,.89f),title,46,Color.white);heading.fontStyle=FontStyles.Bold;heading.outlineColor=new Color(.025f,.05f,.13f);heading.outlineWidth=.15f;
            FixedLabel(new Vector2(.42f,.70f),new Vector2(.96f,.77f),subtitle,19,new Color(.82f,.91f,1));
        }
        void BuildMenu()
        {
            FixedLabel(new Vector2(.045f,.88f),new Vector2(.34f,.95f),"GAMERFEST  /  EDICIÓN UNIVERSITARIA",15,new Color(.73f,.9f,1));
            var crown=Box(root,"LogoCrown",new Vector2(.675f,.88f),new Vector2(.735f,.955f));crown.gameObject.AddComponent<CrownGraphic>().color=gold;
            var shadow=FixedLabel(new Vector2(.398f,.753f),new Vector2(.977f,.87f),"SOFTWARE",56,new Color(.035f,.08f,.22f));shadow.fontStyle=FontStyles.Bold;
            var title=FixedLabel(new Vector2(.395f,.76f),new Vector2(.975f,.877f),"SOFTWARE",56);title.fontStyle=FontStyles.Bold;
            var subtitle=FixedLabel(new Vector2(.435f,.635f),new Vector2(.94f,.77f),"GUYS",83,gold);subtitle.fontStyle=FontStyles.Bold;
            content=Panel("TU PRÓXIMA GRAN CARRERA",new Vector2(.045f,.255f),new Vector2(.34f,.845f));
            Label(content,"Corre, salta y conviértete en Senior.",19,new Color(.74f,.85f,1));
            var practice=Action(content,"PRACTICAR\n<size=13>Descubre los circuitos a tu ritmo</size>",Practice,gold);practice.gameObject.name="Button_Practice";practice.GetComponent<LayoutElement>().preferredHeight=70;
            var host=Action(content,"CREAR PARTIDA",()=>Navigate("Crear partida"));host.gameObject.name="Button_Create";host.GetComponent<LayoutElement>().preferredHeight=56;
            var join=Action(content,"UNIRSE A PARTIDA",()=>Navigate("Unirse"),cyan);join.gameObject.name="Button_Join";join.GetComponent<LayoutElement>().preferredHeight=56;
            var wardrobe=Action(content,"ELIGE TU SOFTWARITO",()=>Navigate("Vestidor"));wardrobe.gameObject.name="Button_Wardrobe";wardrobe.GetComponent<LayoutElement>().preferredHeight=56;
            var config=FixedAction(new Vector2(.045f,.16f),new Vector2(.185f,.222f),"AJUSTES",()=>Navigate("Configuración"),new Color(.11f,.19f,.34f));config.gameObject.name="Button_Settings";
            FixedAction(new Vector2(.195f,.16f),new Vector2(.34f,.222f),"CÓMO JUGAR",()=>Navigate("Cómo jugar"),new Color(.11f,.19f,.34f));
            FixedAction(new Vector2(.045f,.072f),new Vector2(.185f,.13f),"CRÉDITOS",()=>Navigate("Créditos"),new Color(.08f,.13f,.25f));
            FixedAction(new Vector2(.195f,.072f),new Vector2(.34f,.13f),"SALIR",Application.Quit,new Color(.08f,.13f,.25f));
            status=FixedLabel(new Vector2(.045f,.015f),new Vector2(.34f,.07f),"",16,gold);
            FixedLabel(new Vector2(.43f,.12f),new Vector2(.96f,.18f),"DE NOVATO A SENIOR. ¡A POR TODAS!",22,Color.white);
            FixedLabel(new Vector2(.43f,.075f),new Vector2(.96f,.12f),"DOS CIRCUITOS  /  2–4 JUGADORES CON AMIGOS",15,new Color(.74f,.88f,1));
            CreatePreviews(false);
            for(int i=0;i<4;i++)
            {
                int character=i;
                var tag=FixedAction(Vector2.zero,Vector2.zero,GameRules.CharacterNames[i],()=>{PlayerPrefs.SetInt("character",character);Navigate("Vestidor");},new Color(.055f,.095f,.2f,.96f));
                var anchor=tag.transform.parent.GetComponent<RectTransform>();anchor.sizeDelta=new Vector2(115,33);
                anchor.gameObject.AddComponent<FrontendStageAnchor>().worldPosition=CourseBuilder.LobbyPosition(i)+new Vector3(0,-.36f,-1.35f);
                tag.GetComponentInChildren<TMP_Text>().color=GameRules.CharacterColors[i];
            }
        }
        void Practice()
        {
            if(GameRules.CleanName(PlayerPrefs.GetString("playerName","Jugador")).Length==0)PlayerPrefs.SetString("playerName","Jugador");
            SoftwareGuysNetworkManager.Instance.Connect("127.0.0.1",PlayerPrefs.GetString("port","7777"),true,true);
        }
        void BuildConnection()
        {
            bool host=page=="Crear partida";
            PageHeader("JUEGA CON TUS COMPAÑEROS",host?"CREA TU SALA":"ÚNETE A LA CARRERA",host?"Tú eliges el mapa. Todos compiten con las mismas reglas.":"Pide a quien creó la sala el código de su equipo y su número de sala.");
            content=Panel(host?"CREAR PARTIDA":"UNIRSE A PARTIDA",new Vector2(.045f,.12f),new Vector2(.355f,.9f));
            Label(content,"TU NOMBRE",15,new Color(.65f,.81f,1));
            nameInput=Field(content,"Tu nombre",PlayerPrefs.GetString("playerName","Jugador"),16);
            nameInput.onEndEdit.AddListener(value=>PlayerPrefs.SetString("playerName",value));
            Label(content,"CÓDIGO DEL EQUIPO",15,new Color(.65f,.81f,1));
            ipInput=Field(content,"IP",host?"127.0.0.1":PlayerPrefs.GetString("ip","127.0.0.1"),45);
            Label(content,"NÚMERO DE SALA",15,new Color(.65f,.81f,1));
            portInput=Field(content,"Puerto",PlayerPrefs.GetString("port","7777"),5);
            Label(content,host?"Un adulto puede ayudarte a compartir el código de tu equipo.":"Para jugar aquí mismo puedes dejar este código.",16,new Color(.72f,.82f,.94f)).GetComponent<LayoutElement>().preferredHeight=45;
            Action(content,host?"CREAR SALA":"CONECTARME",()=>{PlayerPrefs.SetString("ip",ipInput.text);PlayerPrefs.SetString("port",portInput.text);Connect(host,false);},gold);
            Action(content,"VOLVER",()=>Navigate("Inicio"),new Color(.1f,.17f,.3f));
            status=FixedLabel(new Vector2(.43f,.14f),new Vector2(.95f,.22f),"",19,gold);
            CreatePreviews(false);
        }

        void CreatePreviews(bool single)
        {
            previews=new GameObject("PreviewSoftwaritos").transform;
            for(int i=0;i<(single?1:4);i++)
            {
                var obj=Instantiate(previewPrefab,previews);var appearance=obj.GetComponent<PlayerAppearance>();
                appearance.previewPaint=single?PlayerPrefs.GetInt("paint",PlayerPrefs.GetInt("character")):-1;appearance.previewPattern=single?PlayerPrefs.GetInt("pattern"):0;
                appearance.previewCharacter=single?PlayerPrefs.GetInt("character"):i;appearance.previewOutfit=single?PlayerPrefs.GetInt("outfit"):0;appearance.previewAccessory=single?PlayerPrefs.GetInt("accessory"):0;
                obj.transform.position=single?CourseBuilder.WardrobePosition:CourseBuilder.LobbyPosition(i);
                obj.transform.rotation=Quaternion.Euler(0,180,0);obj.transform.localScale=Vector3.one*(single?1.55f:1.3f);
                if(single)selectedPreview=appearance;
            }
        }

        void BuildWardrobe()
        {
            int current=PlayerPrefs.GetInt("character");
            PageHeader("¡HAZLO A TU MANERA!",GameRules.CharacterNames[current],"");
            FixedLabel(new Vector2(.43f,.255f),new Vector2(.98f,.305f),"¡TU ESTILO, TUS BAILES, TU AVENTURA!",17);
            content=Panel("MI ESTILO",new Vector2(.035f,.065f),new Vector2(.36f,.93f));
            var layout=content.GetComponent<VerticalLayoutGroup>();layout.spacing=8;layout.padding=new RectOffset(22,22,18,18);
            Action(content,"AMIGO: "+GameRules.CharacterNames[current],()=>SetAppearance("character",(current+1)%4),GameRules.CharacterColors[current]);
            int paint=Mathf.Clamp(PlayerPrefs.GetInt("paint",current),0,11);
            Action(content,"COLOR: "+GameRules.PaintNames[paint]+"  >",()=>SetAppearance("paint",(paint+1)%12),GameRules.PaintColors[paint]);
            var colors=Box(content,"ColorChoices",Vector2.zero,Vector2.one);colors.gameObject.AddComponent<LayoutElement>().preferredHeight=70;
            var grid=colors.gameObject.AddComponent<GridLayoutGroup>();grid.cellSize=new Vector2(46,29);grid.spacing=new Vector2(7,8);grid.constraint=GridLayoutGroup.Constraint.FixedColumnCount;grid.constraintCount=6;
            for(int i=0;i<12;i++){int c=i;var button=Action(colors,paint==i?"*":"",()=>SetAppearance("paint",c),GameRules.PaintColors[i]);button.gameObject.name="Paint_"+i;}
            Action(content,"DISEÑO: "+GameRules.PatternNames[PlayerPrefs.GetInt("pattern")]+"  >",()=>SetAppearance("pattern",(PlayerPrefs.GetInt("pattern")+1)%4),cyan);
            Action(content,"ROPA: "+GameRules.OutfitNames[PlayerPrefs.GetInt("outfit")]+"  >",()=>SetAppearance("outfit",(PlayerPrefs.GetInt("outfit")+1)%GameRules.OutfitNames.Length));
            Action(content,"GORRO: "+GameRules.AccessoryNames[PlayerPrefs.GetInt("accessory")]+"  >",()=>SetAppearance("accessory",(PlayerPrefs.GetInt("accessory")+1)%GameRules.AccessoryCount));
            Action(content,"< GORRO ANTERIOR",()=>SetAppearance("accessory",(PlayerPrefs.GetInt("accessory")+GameRules.AccessoryCount-1)%GameRules.AccessoryCount),new Color(.14f,.22f,.37f));
            Action(content,"¡ME ENCANTA!",()=>Navigate("Inicio"),gold);
            CreatePreviews(true);
            FixedAction(new Vector2(.52f,.19f),new Vector2(.65f,.245f),"GIRAR <",()=>{selectedPreview.transform.Rotate(0,-35,0);PlayerPrefs.SetFloat("previewRotation",0);},cyan);
            FixedAction(new Vector2(.71f,.19f),new Vector2(.84f,.245f),"> GIRAR",()=>{selectedPreview.transform.Rotate(0,35,0);PlayerPrefs.SetFloat("previewRotation",0);},cyan);
            FixedLabel(new Vector2(.43f,.13f),new Vector2(.98f,.18f),"PRUEBA TUS BAILES · EN LA CARRERA USA 1–5",17);
            for(int i=0;i<5;i++){int e=i;float x=.4f+i*.116f;FixedAction(new Vector2(x,.055f),new Vector2(x+.108f,.12f),(i+1)+" "+GameRules.EmoteNames[i],()=>{var a=selectedPreview.GetComponent<PlayerAnimationController>();a.previewEmote=e;a.previewEmoteUntil=Time.time+3.4f;},purple);}
        }

        void SetAppearance(string key,int value)
        {
            PlayerPrefs.SetInt(key,value);PlayerPrefs.Save();
            PlayerNetworkController.Local?.CmdAppearance(PlayerPrefs.GetString("playerName","Jugador"),PlayerPrefs.GetInt("character"),PlayerPrefs.GetInt("outfit"),PlayerPrefs.GetInt("accessory"));
            PlayerNetworkController.Local?.CmdStyle(PlayerPrefs.GetInt("paint",PlayerPrefs.GetInt("character")),PlayerPrefs.GetInt("pattern"));
            Build();
        }
        void BuildLobby()
        {
            var race=NetworkRaceManager.Instance;
            FixedLabel(new Vector2(.42f,.84f),new Vector2(.97f,.96f),"SALA DE ESPERA",42,Color.white);
            content=Panel("PREPARA TU CARRERA",new Vector2(.045f,.05f),new Vector2(.35f,.95f));
            roster=Label(content,"",17);roster.GetComponent<LayoutElement>().preferredHeight=210;
            Action(content,"CAMBIAR SOFTWARITO",()=>Navigate("Vestidor"));
            Action(content,"¡ESTOY LISTO! / ESPERAR",()=>{PlayerNetworkController.Local?.CmdReady();GameAudio.Instance?.Effect(18);},cyan);
            start=Action(content,"INICIAR PARTIDA (ENTER)",()=>PlayerNetworkController.Local?.CmdStart(),gold);
            Action(content,"ABANDONAR SALA",()=>SoftwareGuysNetworkManager.Instance.Leave());
            var map=Panel(NetworkServer.active?"TÚ ELIGES EL MAPA":"ESPERA EL MAPA DE TU AMIGO",new Vector2(.58f,.035f),new Vector2(.965f,.34f));
            if(NetworkServer.active)
            {
                Action(map,"ISLA AVENTURA",()=>{PlayerNetworkController.Local?.CmdSelectLevel(0);});
                Action(map,"FIESTA LUNAR",()=>{PlayerNetworkController.Local?.CmdSelectLevel(1);});
            }
            var mapLabel=FixedLabel(new Vector2(.43f,.74f),new Vector2(.97f,.83f),"",23);
            mapLabel.gameObject.AddComponent<LobbyMapLabel>();
            FixedLabel(new Vector2(.43f,.665f),new Vector2(.97f,.73f),$"NÚMERO DE SALA: {SoftwareGuysNetworkManager.Instance.GetComponent<kcp2k.KcpTransport>().Port}\nCompetitivo: 2–4 jugadores · Práctica: 1 jugador",17);
        }
        void BuildHud()
        {
            var view=Box(root,"PlayfulRaceHUD",Vector2.zero,Vector2.one);
            view.gameObject.AddComponent<PlayfulRaceHud>().Setup(previewPrefab);
            if(modal)BuildPause();
        }
        void BuildPause()
        {
            overlay=Panel("UN RESPIRO",new Vector2(.32f,.2f),new Vector2(.68f,.8f));
            Label(overlay,"La carrera continúa para todos.",22);
            Action(overlay,"CONTINUAR",()=>{modal=false;Build();},gold);
            Action(overlay,"CONFIGURACIÓN",()=>{Clear();BuildSettings();});
            Action(overlay,"SALIR AL MENÚ",()=>{modal=false;SoftwareGuysNetworkManager.Instance.Leave();});
        }
        void BuildResults()
        {
            var race=NetworkRaceManager.Instance;
            if(PlayerNetworkController.Local!=null && PlayerNetworkController.Local.place!=1)GameAudio.Instance?.Effect(11);
            FixedLabel(new Vector2(.1f,.8f),new Vector2(.9f,.97f),"¡LO LOGRASTE!",46,gold);
            content=Panel(race.winner.Length>0?"GANADOR: "+race.winner:"RESULTADOS",new Vector2(.5f,.05f),new Vector2(.97f,.79f));
            foreach(var p in race.Players.OrderBy(p=>p.place==0?99:p.place))
            {
                var row=Label(content,$"{(p.place>0?p.place.ToString():"—")}  {p.displayName} · {GameRules.CharacterNames[p.character]}\n{(p.place>0?GameRules.FormatTime(p.finishTime):"No terminó")} · {p.falls} caídas · {GameRules.Rank(p.checkpoint)}\n{GameRules.OutfitNames[p.outfit]} · {GameRules.AccessoryNames[p.accessory]}",20);
                row.GetComponent<LayoutElement>().preferredHeight=65;
            }
            if(NetworkServer.active)Action(content,"VOLVER A LA SALA",()=>PlayerNetworkController.Local?.CmdReturn(),gold);
            else Label(content,"Esperando a tu amigo para volver a la sala.",20);
            Action(content,"SALIR AL MENÚ",()=>SoftwareGuysNetworkManager.Instance.Leave());
        }
        void BuildSettings()
        {
            var title=FixedLabel(new Vector2(.2f,.86f),new Vector2(.8f,.97f),"AJUSTA TU EXPERIENCIA",36);title.fontStyle=FontStyles.Bold;
            content=Panel("AUDIO Y ASISTENTE",new Vector2(.065f,.145f),new Vector2(.48f,.84f));
            SettingSlider("Volumen general","master",.7f,0,1);SettingSlider("Música","music",.35f,0,1);SettingSlider("Efectos","effects",.7f,0,1);SettingSlider("Sonidos de las pistas","education",.45f,0,1);
            Action(content,"PISTAS: "+(PlayerPrefs.GetInt("bit",1)==1?"ACTIVADO":"DESACTIVADO"),()=>{PlayerPrefs.SetInt("bit",1-PlayerPrefs.GetInt("bit",1));RebuildSettings();},cyan);
            content=Panel("CÁMARA Y PANTALLA",new Vector2(.52f,.145f),new Vector2(.935f,.84f));
            SettingSlider("Sensibilidad","sensitivity",2,.3f,5);SettingSlider("Distancia de cámara","distance",8.25f,5,12);SettingSlider("Campo de visión","fov",76,66,92);
            Action(content,"PANTALLA COMPLETA: "+(Screen.fullScreen?"SÍ":"NO"),()=>{Screen.fullScreen=!Screen.fullScreen;PlayerPrefs.SetInt("fullscreen",Screen.fullScreen?1:0);RebuildSettings();});
            int[] widths={1280,1600,1920};int resolution=Mathf.Clamp(PlayerPrefs.GetInt("resolution",1),0,2);
            Action(content,"RESOLUCIÓN: "+widths[resolution]+" × "+widths[resolution]*9/16,()=>{int i=(resolution+1)%3;PlayerPrefs.SetInt("resolution",i);Screen.SetResolution(widths[i],widths[i]*9/16,Screen.fullScreen);RebuildSettings();});
            Action(content,"CALIDAD: "+new[]{"Baja","Media","Alta"}[PlayerPrefs.GetInt("quality",1)],()=>{int q=(PlayerPrefs.GetInt("quality",1)+1)%3;PlayerPrefs.SetInt("quality",q);ApplyQuality(q);RebuildSettings();});
            FixedAction(new Vector2(.34f,.04f),new Vector2(.66f,.115f),"GUARDAR Y VOLVER",()=>{PlayerPrefs.Save();if(IsRacing){modal=false;Build();}else Navigate("Inicio");},gold);
        }
        void RebuildSettings()
        {
            Clear();var backdrop=Box(root,"SettingsBackdrop",Vector2.zero,Vector2.one);backdrop.gameObject.AddComponent<FrontendBackdropGraphic>();BuildSettings();
        }
        public static void ApplyQuality(int q)
        { QualitySettings.shadows=q==0?ShadowQuality.Disable:ShadowQuality.All;QualitySettings.shadowDistance=q==0?0:q==1?35:65;QualitySettings.antiAliasing=q==0?0:q==1?2:4;Application.targetFrameRate=60; }
        void SettingSlider(string title,string key,float fallback,float min,float max)
        {
            var row=Box(content,title,Vector2.zero,Vector2.one,new Color(0,0,0,0));row.GetComponent<Image>().raycastTarget=true;row.gameObject.AddComponent<LayoutElement>().preferredHeight=52;
            var titleRect=Box(row,"Label",new Vector2(.02f,.5f),new Vector2(.98f,1));var text=Label(titleRect,title,18);Stretch(text.rectTransform);text.alignment=TextAlignmentOptions.MidlineLeft;
            var track=Box(row,"Track",new Vector2(.025f,.16f),new Vector2(.975f,.32f),new Color(.19f,.25f,.4f));
            var fill=Box(track,"Progress",Vector2.zero,Vector2.one,cyan);
            var handle=Box(track,"Handle",Vector2.zero,Vector2.one,Color.white);handle.sizeDelta=new Vector2(19,19);handle.GetComponent<Image>().raycastTarget=true;
            var slider=row.gameObject.AddComponent<Slider>();slider.targetGraphic=handle.GetComponent<Image>();slider.handleRect=handle;slider.fillRect=fill;slider.direction=Slider.Direction.LeftToRight;slider.minValue=min;slider.maxValue=max;slider.value=PlayerPrefs.GetFloat(key,fallback);
            void UpdateLabel(float value)=>text.text=title+"  <color=#79DBED>"+(max<=1?Mathf.RoundToInt(value*100)+"%":value.ToString("0.0"))+"</color>";
            UpdateLabel(slider.value);slider.onValueChanged.AddListener(value=>{PlayerPrefs.SetFloat(key,value);UpdateLabel(value);});
        }
        void BuildInfo()
        {
            content=Panel(page.ToUpperInvariant(),new Vector2(.15f,.1f),new Vector2(.85f,.9f));
            string text=page=="Cómo jugar"?"¡BIENVENIDO A LA AVENTURA!\n\nWASD: corre · Espacio: salta\nRatón: mira a tu alrededor · Escape: descansa\n1: saludo · 2: baile loco · 3: robot · 4: victoria · 5: aplausos\n\nSigue las flechas y toca todas las banderas.\nEmpiezas como NOVATO: ¡avanza hasta ser SENIOR!\nSi caes, vuelves a la última bandera.\nLuz ámbar: ¡los pinchos están por salir!\nEspera a que pase la maza y busca tu momento.\n¡Mira a los lados! Los tiburones cruzan volando.\nDebajo hay nubes. Si caes, vuelve a intentarlo.\n\nEn práctica puedes aprender a tu ritmo.\nPara jugar en grupo, creen una sala y pulsen ¡ESTOY LISTO!.":"SOFTWARE GUYS\nPersonajes: SOFTWARITOS\n\nProyecto universitario · Unity 3D y C#\nRed: Mirror Networking + KCP (MIT)\nSoftwaritos y audio: creación propia\nInterfaz y detalles 3D: Kenney (CC0)\nNubes: WickedInsignia (CC0)\nReferencia artística: anexos aportados por el usuario\nHoja de modelado: generada con la herramienta de imágenes\n\nTodos los personajes y accesorios son gratuitos.\nLicencias detalladas en ASSETS_LICENSES.md";
            var label=Label(content,text,25);label.GetComponent<LayoutElement>().preferredHeight=420;
            Action(content,"VOLVER",()=>Navigate("Inicio"),gold);
        }
    }
}

