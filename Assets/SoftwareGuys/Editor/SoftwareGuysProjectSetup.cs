using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using Mirror;
using kcp2k;
using TMPro;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;

namespace SoftwareGuys.Editor
{
    public static class SoftwareGuysProjectSetup
    {
        const string Root="Assets/SoftwareGuys/";
        const string Generated=Root+"Generated/";
        const string Bootstrap=Root+"Scenes/Bootstrap.unity";
        static readonly HashSet<UnityEngine.Object> Saved=new HashSet<UnityEngine.Object>();
        static void Folders()
        {
            foreach(string folder in new[]{"Scenes","Settings","Generated/Models","Generated/Materials","Generated/Prefabs","Generated/Animations","Audio/Music","Audio/SoundEffects","Audio/AudioMixers","Tests/Editor"})Directory.CreateDirectory(Root+folder);
            AssetDatabase.Refresh();
        }
        static T ExistingOrCreate<T>(string path) where T:ScriptableObject
        {
            var obj=AssetDatabase.LoadAssetAtPath<T>(path);
            if(obj==null){obj=ScriptableObject.CreateInstance<T>();AssetDatabase.CreateAsset(obj,path);}return obj;
        }
        [MenuItem("Software Guys/Setup Project")]
        public static void SetupProject()
        {
            Folders();PlayerSettings.companyName="Software Guys";PlayerSettings.productName="Software Guys";
            PlayerSettings.defaultScreenWidth=1280;PlayerSettings.defaultScreenHeight=720;
            PlayerSettings.runInBackground=true;PlayerSettings.colorSpace=ColorSpace.Linear;
            PlayerSettings.SetScriptingBackend(UnityEditor.Build.NamedBuildTarget.Standalone,ScriptingImplementation.Mono2x);
            PlayerSettings.allowFullscreenSwitch=true;
            var tagAsset=new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
            tagAsset.FindProperty("layers").GetArrayElementAtIndex(8).stringValue="Player";tagAsset.ApplyModifiedProperties();
            Physics.IgnoreLayerCollision(8,8,false);
            ExistingOrCreate<GameSettings>(Root+"Settings/SO_GameSettings.asset");
            ExistingOrCreate<EducationalTipDatabase>(Root+"Settings/SO_EducationalTipDatabase.asset");
            ImportTMP();
            AssetDatabase.SaveAssets();
        }
        static void ImportTMP()
        {
            if(AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset")!=null)return;
            string package="Packages/com.unity.ugui/Package Resources/TMP Essential Resources.unitypackage";
            if(!File.Exists(package))
                package=Directory.GetFiles("Library/PackageCache","TMP Essential Resources.unitypackage",SearchOption.AllDirectories).FirstOrDefault();
            if(package!=null && File.Exists(package)){AssetDatabase.ImportPackage(package,false);AssetDatabase.Refresh();}
        }
        static void SaveGeometry(GameObject root)
        {
            foreach(var filter in root.GetComponentsInChildren<MeshFilter>(true))
            {
                Mesh mesh=filter.sharedMesh;
                if(mesh!=null && !AssetDatabase.Contains(mesh))
                {
                    string path=Generated+"Models/"+mesh.name+".asset";
                    var existing=AssetDatabase.LoadAssetAtPath<Mesh>(path);
                    if(existing==null){AssetDatabase.CreateAsset(mesh,path);existing=mesh;}
                    filter.sharedMesh=existing;
                }
            }
            foreach(var renderer in root.GetComponentsInChildren<Renderer>(true))
            {
                var materials=renderer.sharedMaterials;
                for(int i=0;i<materials.Length;i++)
                {
                    Material mat=materials[i];if(mat==null || AssetDatabase.Contains(mat))continue;
                    string path=Generated+"Materials/"+mat.name+".mat";
                    var existing=AssetDatabase.LoadAssetAtPath<Material>(path);
                    if(existing==null){AssetDatabase.CreateAsset(mat,path);existing=mat;}
                    materials[i]=existing;
                }
                renderer.sharedMaterials=materials;
            }
        }
        [MenuItem("Software Guys/Generate Softwaritos")]
        public static void GenerateSoftwaritos()
        {
            Folders();GenerateAnimations();
            string previewPath=Generated+"Prefabs/PF_Softwarito_Preview.prefab";
            if(AssetDatabase.LoadAssetAtPath<GameObject>(previewPath)==null)
            {
                var root=new GameObject("Softwarito_Base");SoftwaritoModel.Create(root.transform);
                root.AddComponent<PlayerAppearance>();root.AddComponent<PlayerAnimationController>();
                var animator=root.AddComponent<Animator>();animator.runtimeAnimatorController=AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(Generated+"Animations/AC_Softwarito.controller");
                SaveGeometry(root);PrefabUtility.SaveAsPrefabAsset(root,previewPath);UnityEngine.Object.DestroyImmediate(root);
            }
            for(int i=0;i<4;i++)
            {
                string path=Generated+"Prefabs/PF_Softwarito_"+GameRules.CharacterNames[i]+".prefab";
                if(File.Exists(path))continue;
                var root=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(previewPath));root.name="Softwarito_"+GameRules.CharacterNames[i];root.GetComponent<PlayerAppearance>().previewCharacter=i;
                PrefabUtility.SaveAsPrefabAsset(root,path);UnityEngine.Object.DestroyImmediate(root);
            }
            string networkPath=Generated+"Prefabs/PF_Player_NetworkSoftwarito.prefab";
            if(!File.Exists(networkPath))
            {
                var root=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(previewPath));root.name="PF_Player_NetworkSoftwarito";root.layer=8;
                root.AddComponent<NetworkIdentity>();var rigidbody=root.AddComponent<Rigidbody>();rigidbody.mass=1;rigidbody.useGravity=false;rigidbody.constraints=RigidbodyConstraints.FreezeRotation;rigidbody.interpolation=RigidbodyInterpolation.Interpolate;rigidbody.collisionDetectionMode=CollisionDetectionMode.ContinuousDynamic;
                var collider=root.AddComponent<CapsuleCollider>();collider.height=2.1f;collider.radius=.34f;collider.center=new Vector3(0,1.05f,0);
                var physicsMaterial=new PhysicsMaterial("Player_NoFriction"){dynamicFriction=0,staticFriction=0,frictionCombine=PhysicsMaterialCombine.Minimum};
                string materialPath=Generated+"Models/Player_NoFriction.physicMaterial";
                var savedMaterial=AssetDatabase.LoadAssetAtPath<PhysicsMaterial>(materialPath);if(savedMaterial==null){AssetDatabase.CreateAsset(physicsMaterial,materialPath);savedMaterial=physicsMaterial;}collider.sharedMaterial=savedMaterial;
                var networkTransform=root.AddComponent<NetworkTransformReliable>();networkTransform.target=root.transform;networkTransform.syncDirection=SyncDirection.ServerToClient;
                root.AddComponent<PlayerNetworkController>();root.AddComponent<PlayerMovement>();
                var networkAnimator=root.AddComponent<NetworkAnimator>();networkAnimator.animator=root.GetComponent<Animator>();networkAnimator.syncDirection=SyncDirection.ServerToClient;
                PrefabUtility.SaveAsPrefabAsset(root,networkPath);UnityEngine.Object.DestroyImmediate(root);
            }
            AssetDatabase.SaveAssets();
        }
        [MenuItem("Software Guys/Generate Clothing")]
        public static void GenerateClothing()=>GenerateSoftwaritos();
        [MenuItem("Software Guys/Generate Accessories")]
        public static void GenerateAccessories()=>GenerateSoftwaritos();
        [MenuItem("Software Guys/Generate Materials")]
        public static void GenerateMaterials()=>GenerateSoftwaritos();
        [MenuItem("Software Guys/Generate Prefabs")]
        public static void GeneratePrefabs()
        {
            GenerateSoftwaritos();
            if(!File.Exists(Generated+"Prefabs/PF_NetworkRace.prefab"))
            {var go=new GameObject("NetworkRaceManager",typeof(NetworkIdentity),typeof(NetworkRaceManager));PrefabUtility.SaveAsPrefabAsset(go,Generated+"Prefabs/PF_NetworkRace.prefab");UnityEngine.Object.DestroyImmediate(go);}
            if(!File.Exists(Generated+"Prefabs/PF_PaddedBall.prefab"))
            {
                var go=SoftwaritoModel.Part(null,"PaddedBall",Vector3.zero,Vector3.one*.9f,SoftwaritoModel.Material("Ball_Pink",new Color(.95f,.25f,.5f)));
                go.AddComponent<SphereCollider>().isTrigger=true;go.AddComponent<Rigidbody>().isKinematic=true;go.AddComponent<NetworkIdentity>();go.AddComponent<NetworkProjectile>();SaveGeometry(go);
                PrefabUtility.SaveAsPrefabAsset(go,Generated+"Prefabs/PF_PaddedBall.prefab");UnityEngine.Object.DestroyImmediate(go);
            }
        }
        [MenuItem("Software Guys/Generate Animations")]
        public static void GenerateAnimations()
        {
            Folders();string path=Generated+"Animations/AC_Softwarito.controller";if(File.Exists(path))return;
            var controller=AnimatorController.CreateAnimatorControllerAtPath(path);
            controller.AddParameter("Speed",AnimatorControllerParameterType.Float);controller.AddParameter("Dead",AnimatorControllerParameterType.Bool);controller.AddParameter("Grounded",AnimatorControllerParameterType.Bool);controller.AddParameter("Victory",AnimatorControllerParameterType.Bool);
            AnimationClip Clip(string name,float angle,float duration)
            {
                var clip=new AnimationClip{name="ANIM_Softwarito_"+name,frameRate=30};
                clip.SetCurve("Model/LeftArm",typeof(Transform),"localEulerAnglesRaw.x",AnimationCurve.EaseInOut(0,-angle,duration*.5f,angle));
                clip.SetCurve("Model/RightArm",typeof(Transform),"localEulerAnglesRaw.x",AnimationCurve.EaseInOut(0,angle,duration*.5f,-angle));
                clip.SetCurve("Model/LeftLeg",typeof(Transform),"localEulerAnglesRaw.x",new AnimationCurve(new Keyframe(0,angle),new Keyframe(duration*.5f,-angle),new Keyframe(duration,angle)));
                var settings=AnimationUtility.GetAnimationClipSettings(clip);settings.loopTime=true;AnimationUtility.SetAnimationClipSettings(clip,settings);
                AssetDatabase.CreateAsset(clip,Generated+"Animations/"+clip.name+".anim");return clip;
            }
            var idle=Clip("Idle",3,2);var walk=Clip("Walk",18,1);var run=Clip("Run",35,.55f);
            var state=controller.CreateBlendTreeInController("Locomotion",out BlendTree tree);tree.blendParameter="Speed";tree.useAutomaticThresholds=false;tree.AddChild(idle,0);tree.AddChild(walk,3);tree.AddChild(run,8);
            var machine=controller.layers[0].stateMachine;machine.defaultState=state;
            foreach(var pair in new[]{("WaterDeath","Dead",75f),("VictoryDance","Victory",140f)})
            {
                var special=machine.AddState(pair.Item1);special.motion=Clip(pair.Item1,pair.Item3,1);
                var into=machine.AddAnyStateTransition(special);into.hasExitTime=false;into.duration=.15f;into.AddCondition(AnimatorConditionMode.If,0,pair.Item2);into.canTransitionToSelf=false;
                var back=special.AddTransition(state);back.hasExitTime=false;back.duration=.2f;back.AddCondition(AnimatorConditionMode.IfNot,0,pair.Item2);
            }
            foreach(string action in new[]{"Jump","Fall","Land","IdleFunny","Wave","Stumble","Respawn","Sad"})Clip(action,action=="Wave"?100:12,1);
        }
        [MenuItem("Software Guys/Setup Complete Game")]
        public static void SetupCompleteGame()
        {
            SetupProject();GeneratePrefabs();
            if(File.Exists(Bootstrap)){Debug.Log("[SoftwareGuys] Bootstrap conservado. El setup no sobrescribe escenas existentes.");return;}
            var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
            var camera=new GameObject("Main Camera",typeof(Camera),typeof(AudioListener),typeof(PlayerCameraController));camera.tag="MainCamera";camera.transform.position=PlayerCameraController.MenuPosition;camera.GetComponent<Camera>().farClipPlane=450;
            var light=new GameObject("Sun",typeof(Light));light.GetComponent<Light>().type=LightType.Directional;light.GetComponent<Light>().shadows=LightShadows.Soft;light.transform.rotation=Quaternion.Euler(48,-30,0);
            new GameObject("CourseBuilder",typeof(CourseBuilder));
            var net=new GameObject("SoftwareGuysNetworkManager");var transport=net.AddComponent<KcpTransport>();var manager=net.AddComponent<SoftwareGuysNetworkManager>();manager.transport=transport;manager.maxConnections=4;manager.sendRate=30;manager.dontDestroyOnLoad=false;
            manager.settings=AssetDatabase.LoadAssetAtPath<GameSettings>(Root+"Settings/SO_GameSettings.asset");manager.playerPrefab=AssetDatabase.LoadAssetAtPath<GameObject>(Generated+"Prefabs/PF_Player_NetworkSoftwarito.prefab");manager.racePrefab=AssetDatabase.LoadAssetAtPath<GameObject>(Generated+"Prefabs/PF_NetworkRace.prefab");manager.spawnPrefabs.Add(manager.racePrefab);
            var ball=AssetDatabase.LoadAssetAtPath<GameObject>(Generated+"Prefabs/PF_PaddedBall.prefab");manager.spawnPrefabs.Add(ball);
            var pool=new GameObject("ProjectilePool",typeof(ProjectilePool)).GetComponent<ProjectilePool>();pool.projectilePrefab=ball;
            var ui=new GameObject("GameUI",typeof(GameUI)).GetComponent<GameUI>();ui.previewPrefab=AssetDatabase.LoadAssetAtPath<GameObject>(Generated+"Prefabs/PF_Softwarito_Preview.prefab");ui.tips=AssetDatabase.LoadAssetAtPath<EducationalTipDatabase>(Root+"Settings/SO_EducationalTipDatabase.asset");
            var audio=new GameObject("GameAudio",typeof(GameAudio)).GetComponent<GameAudio>();audio.menuMusic=AssetDatabase.LoadAssetAtPath<AudioClip>(Root+"Audio/Music/MUS_Menu.wav");audio.dayMusic=AssetDatabase.LoadAssetAtPath<AudioClip>(Root+"Audio/Music/MUS_CloudCode.wav");audio.nightMusic=AssetDatabase.LoadAssetAtPath<AudioClip>(Root+"Audio/Music/MUS_NeonWater.wav");
            audio.effects=Enumerable.Range(0,7).Select(i=>AssetDatabase.LoadAssetAtPath<AudioClip>(Root+"Audio/SoundEffects/SFX_"+i+".wav")).ToArray();
            audio.mixer=CreateMixer();
            new GameObject("DevelopmentChecks",typeof(DevelopmentChecks));
            EditorSceneManager.SaveScene(scene,Bootstrap);
            EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(Bootstrap,true)};
            AssetDatabase.SaveAssets();ValidateProject();
            GenerateLevel(0);GenerateLevel(1);LinkLevels();
            Debug.Log("[SoftwareGuys] Setup finalizado.");
        }
        static AudioMixer CreateMixer()
        {
            string path=Root+"Audio/AudioMixers/SoftwareGuys.mixer";
            var existing=AssetDatabase.LoadAssetAtPath<AudioMixer>(path);if(existing!=null)return existing;
            // La API pública de Unity no ofrece un constructor de AudioMixer.
            var type=typeof(UnityEditor.Editor).Assembly.GetType("UnityEditor.Audio.AudioMixerController");
            if(type==null)return null;
            var method=type.GetMethod("CreateMixerControllerAtPath",System.Reflection.BindingFlags.Static|System.Reflection.BindingFlags.Public|System.Reflection.BindingFlags.NonPublic);
            if(method==null)return null;
            try
            {
                var mixer=method.Invoke(null,new object[]{path}) as AudioMixer;
                var master=type.GetProperty("masterGroup").GetValue(mixer);
                var groupType=master.GetType();
                var create=type.GetMethod("CreateNewGroup",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.Public|System.Reflection.BindingFlags.NonPublic,null,new[]{typeof(string),typeof(bool)},null);
                if(create!=null)
                {
                    var groups=Array.CreateInstance(groupType,2);
                    groups.SetValue(create.Invoke(mixer,new object[]{"Music",true}),0);groups.SetValue(create.Invoke(mixer,new object[]{"Effects",true}),1);
                    groupType.GetProperty("children").SetValue(master,groups);
                }
                EditorUtility.SetDirty(mixer);AssetDatabase.SaveAssets();return mixer;
            }
            catch(Exception e){Debug.LogWarning("[SoftwareGuys] Mezclador: "+e.Message);return null;}
        }
        [MenuItem("Software Guys/Generate Level 01")]
        public static void GenerateLevel01()=>GenerateLevel(0);
        [MenuItem("Software Guys/Generate Level 02")]
        public static void GenerateLevel02()=>GenerateLevel(1);
        static void GenerateLevel(int index)
        {
            SetupCompleteGame();
            string path=Root+"Scenes/Level0"+(index+1)+"_"+(index==0?"CloudCodeRace":"NeonWaterChallenge")+".unity";
            if(File.Exists(path)){Debug.Log("[SoftwareGuys] Escena existente conservada.");return;}
            EditorSceneManager.OpenScene(Bootstrap);
            var course=UnityEngine.Object.FindAnyObjectByType<CourseBuilder>();
            // La vista de edición contiene el recorrido completo. En juego el director usa la selección de la sala.
            course.SendMessage("Awake");course.Show(index,true);
            SaveGeometry(GameObject.Find(GameRules.LevelNames[index]));
            string prefabPath=Generated+"Prefabs/PF_Level0"+(index+1)+".prefab";
            if(!File.Exists(prefabPath))PrefabUtility.SaveAsPrefabAsset(GameObject.Find(GameRules.LevelNames[index]),prefabPath);
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene(),path);EditorSceneManager.OpenScene(Bootstrap);
        }
        static void LinkLevels()
        {
            EditorSceneManager.OpenScene(Bootstrap);
            var course=UnityEngine.Object.FindAnyObjectByType<CourseBuilder>();
            course.levelTemplates=new[]{AssetDatabase.LoadAssetAtPath<GameObject>(Generated+"Prefabs/PF_Level01.prefab"),AssetDatabase.LoadAssetAtPath<GameObject>(Generated+"Prefabs/PF_Level02.prefab")};
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene());
        }
        public static void BakeLevels(){GenerateLevel(0);GenerateLevel(1);LinkLevels();}
        [MenuItem("Software Guys/Generate Wardrobe")]
        public static void GenerateWardrobe()=>SetupCompleteGame();
        [MenuItem("Software Guys/Generate UI")]
        public static void GenerateUI()=>SetupCompleteGame();
        [MenuItem("Software Guys/Configure Mirror")]
        public static void ConfigureMirror()=>SetupCompleteGame();
        [MenuItem("Software Guys/Validate Project")]
        public static void ValidateProject()
        {
            int errors=0;
            var prefab=AssetDatabase.LoadAssetAtPath<GameObject>(Generated+"Prefabs/PF_Player_NetworkSoftwarito.prefab");
            if(prefab==null || prefab.GetComponent<NetworkIdentity>()==null || prefab.GetComponent<NetworkTransformReliable>()==null){Debug.LogError("[SoftwareGuys] Prefab de jugador incompleto.");errors++;}
            if(!File.Exists(Bootstrap)){Debug.LogError("[SoftwareGuys] Falta Bootstrap.");errors++;}
            var tips=AssetDatabase.LoadAssetAtPath<EducationalTipDatabase>(Root+"Settings/SO_EducationalTipDatabase.asset");
            if(tips==null || tips.tips.Length<25){Debug.LogError("[SoftwareGuys] Faltan conceptos BIT.");errors++;}
            if(errors>0)throw new Exception("Validación fallida: "+errors);
            Debug.Log("[SoftwareGuys] Validación estructural aprobada.");
        }
        [MenuItem("Software Guys/Build Windows")]
        public static void BuildWindows()
        {
            Directory.CreateDirectory(".internal");
            SetupCompleteGame();
            RepairLevelSigns();
            RepairPlayerAudio();
            UpgradeExpressiveAnimations();
            CompleteAudioReferences();
            PartyParkourUpgrade.Upgrade();
            DownloadedAssetsUpgrade.Upgrade();
            CloudFlightUpgrade.Upgrade();
            SeparatedParkourUpgrade.Upgrade();
            DistinctWorldUpgrade.Upgrade();
            DistinctWorldUpgrade.UpgradeChampionship();
            DistinctWorldUpgrade.UpgradeFairCourses();
            BuildReport report=BuildPipeline.BuildPlayer(new BuildPlayerOptions{scenes=new[]{Bootstrap},locationPathName="Builds/Windows/SoftwareGuys/SoftwareGuys.exe",target=BuildTarget.StandaloneWindows64,options=BuildOptions.Development});
            File.WriteAllText(".internal/build-result.txt",report.summary.result+"\n"+report.summary.totalSize+" bytes\n"+report.summary.totalTime);
            if(report.summary.result!=BuildResult.Succeeded)throw new Exception("Falló la compilación Windows.");
        }
        static void RepairLevelSigns()
        {
            for(int i=1;i<=2;i++)
            {
                string path=Generated+"Prefabs/PF_Level0"+i+".prefab";
                if(!File.Exists(path))continue;
                var root=PrefabUtility.LoadPrefabContents(path);bool changed=false;
                foreach(var text in root.GetComponentsInChildren<TextMeshPro>(true))
                {
                    if(Mathf.Abs(Mathf.DeltaAngle(text.transform.localEulerAngles.y,180))<.1f)
                    {text.transform.localRotation=Quaternion.identity;changed=true;}
                }
                if(changed)PrefabUtility.SaveAsPrefabAsset(root,path);
                PrefabUtility.UnloadPrefabContents(root);
            }
        }
        static void RepairPlayerAudio()
        {
            string path=Generated+"Prefabs/PF_Player_NetworkSoftwarito.prefab";
            var root=PrefabUtility.LoadPrefabContents(path);
            if(root.GetComponent<PlayerAudioController>()==null)
            {root.AddComponent<PlayerAudioController>();PrefabUtility.SaveAsPrefabAsset(root,path);}
            PrefabUtility.UnloadPrefabContents(root);
        }
        static void UpgradeExpressiveAnimations()
        {
            var controller=AssetDatabase.LoadAssetAtPath<AnimatorController>(Generated+"Animations/AC_Softwarito.controller");
            if(controller==null)return;
            if(!controller.parameters.Any(p=>p.name=="Action"))controller.AddParameter("Action",AnimatorControllerParameterType.Int);
            var machine=controller.layers[0].stateMachine;
            foreach(var transition in machine.anyStateTransitions.ToArray())
                if(transition.destinationState!=null && (transition.destinationState.name=="WaterDeath" || transition.destinationState.name=="VictoryDance"))machine.RemoveAnyStateTransition(transition);
            var locomotion=machine.states.First(s=>s.state.name=="Locomotion").state;
            if(!machine.anyStateTransitions.Any(t=>t.destinationState==locomotion))
            {var transition=machine.AddAnyStateTransition(locomotion);transition.hasExitTime=false;transition.duration=.12f;transition.canTransitionToSelf=false;transition.AddCondition(AnimatorConditionMode.Less,3,"Action");}
            foreach(SoftwaritoAnimationState action in Enum.GetValues(typeof(SoftwaritoAnimationState)))
            {
                if((int)action<3)continue;
                string name="Action_"+action;
                if(machine.states.Any(s=>s.state.name==name))continue;
                string clipPath=Generated+"Animations/ANIM_Softwarito_"+action+".anim";
                var clip=AssetDatabase.LoadAssetAtPath<AnimationClip>(clipPath);
                if(clip==null)
                {
                    clip=new AnimationClip{name="ANIM_Softwarito_"+action,frameRate=30};
                    float angle=action is SoftwaritoAnimationState.Wave or SoftwaritoAnimationState.Victory or SoftwaritoAnimationState.Dance?110:20;
                    clip.SetCurve("Model/RightArm",typeof(Transform),"localEulerAnglesRaw.z",new AnimationCurve(new Keyframe(0,-angle),new Keyframe(.5f,-angle-15),new Keyframe(1,-angle)));
                    var settings=AnimationUtility.GetAnimationClipSettings(clip);settings.loopTime=true;AnimationUtility.SetAnimationClipSettings(clip,settings);AssetDatabase.CreateAsset(clip,clipPath);
                }
                var state=machine.AddState(name);state.motion=clip;
                var into=machine.AddAnyStateTransition(state);into.hasExitTime=false;into.duration=.12f;into.canTransitionToSelf=false;into.AddCondition(AnimatorConditionMode.Equals,(int)action,"Action");
            }
            EditorUtility.SetDirty(controller);AssetDatabase.SaveAssets();
        }
        static void CompleteAudioReferences()
        {
            Scene scene=SceneManager.GetSceneByPath(Bootstrap);bool opened=!scene.isLoaded;
            if(opened)scene=EditorSceneManager.OpenScene(Bootstrap,OpenSceneMode.Additive);
            var audio=scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<GameAudio>(true)).First();
            if(audio.lobbyMusic==null)audio.lobbyMusic=AssetDatabase.LoadAssetAtPath<AudioClip>(Root+"Audio/Music/MUS_Lobby.wav");
            audio.nightMusic=AssetDatabase.LoadAssetAtPath<AudioClip>(Root+"Audio/Music/MUS_CyberNight.wav");
            var previous=audio.effects;audio.effects=new AudioClip[19];
            for(int i=0;i<audio.effects.Length;i++)audio.effects[i]=previous!=null && i<previous.Length && previous[i]!=null?previous[i]:AssetDatabase.LoadAssetAtPath<AudioClip>(Root+"Audio/SoundEffects/SFX_"+i+".wav");
            EditorUtility.SetDirty(audio);EditorSceneManager.SaveScene(scene);
            if(opened)EditorSceneManager.CloseScene(scene,true);
        }
    }
}



