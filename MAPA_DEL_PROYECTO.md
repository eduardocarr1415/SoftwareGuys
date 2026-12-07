# Mapa del proyecto

La raíz de esta carpeta es un proyecto Unity, no una aplicación web. Bootstrap es la escena de entrada. La siguiente lista refleja los archivos reales.

## Carpetas

| Ruta | Contenido |
|---|---|
| `Assets/SoftwareGuys/Scripts` | Código de juego dividido por sistema y assembly Runtime. |
| `Assets/SoftwareGuys/Editor` | Herramientas y assembly Editor. |
| `Assets/SoftwareGuys/Tests/Editor` | Pruebas y assembly de Unity Test Framework. |
| `Assets/SoftwareGuys/Generated/Models` | Malla compartida y material físico. |
| `Assets/SoftwareGuys/Generated/Materials` | Materiales persistentes de personajes y escenarios. |
| `Assets/SoftwareGuys/Generated/Animations` | Animator Controller, Blend Tree y clips. |
| `Assets/SoftwareGuys/Generated/Prefabs` | Softwaritos, jugador de red, estado de carrera, pelota y ambos niveles. |
| `Assets/SoftwareGuys/Art/References` | Hoja de modelado para dirección artística. |
| `Assets/SoftwareGuys/Settings` | ScriptableObjects de configuración y conceptos BIT. |
| `Assets/SoftwareGuys/Scenes` | Bootstrap y vistas editables de dos niveles. |
| `Assets/SoftwareGuys/Audio` | Cuatro pistas, 19 efectos y AudioMixer. |
| `Assets/Mirror` | Biblioteca externa original con sus licencias y metadatos. |
| `Assets/TextMesh Pro` | Fuentes, configuración y shaders de TMP. |
| `Packages` | Dependencias y lock de Unity. |
| `ProjectSettings` | Ajustes versionados del editor y del jugador. |
| `Builds/Windows/SoftwareGuys` | Compilación completa Windows de 64 bits; excluida de Git. |
| `Evidence` | Capturas reales de ejecución, cuando se generan. |
| `.internal` | Extracción de referencias, herramientas temporales y logs; excluida de Git. |

## Responsabilidades de scripts

| Archivo | Responsabilidad |
|---|---|
| `Assets/SoftwareGuys/Editor/SoftwareGuysProjectSetup.cs` | Generación conservadora de recursos, setup, horneado de niveles, validación y build Windows. |
| `Assets/SoftwareGuys/Scripts/Audio/GameAudio.cs` | Música por mapa, efectos y preferencias de volumen, con grupos AudioMixer. |
| `Assets/SoftwareGuys/Scripts/Audio/PlayerAudioController.cs` | Pasos y aterrizajes espaciales. |
| `Assets/SoftwareGuys/Scripts/Camera/PlayerCameraController.cs` | Cámara local en tercera persona, giro, suavizado y prevención de atravesar obstáculos. |
| `Assets/SoftwareGuys/Scripts/Checkpoints/CourseTrigger.cs` | Procesa contactos con checkpoint, zona de muerte y meta en el servidor. |
| `Assets/SoftwareGuys/Scripts/Core/CheckpointOrderExtensions.cs` | Ordena checkpoints por su índice para cargar un recorrido editable. |
| `Assets/SoftwareGuys/Scripts/Core/CourseBuilder.cs` | Generación de recorridos y lobby, carga de prefabs y cálculo del avance por sección. |
| `Assets/SoftwareGuys/Scripts/Core/DevelopmentChecks.cs` | Diagnósticos optativos de varias instancias, capturas y recorrido automático en builds de desarrollo. |
| `Assets/SoftwareGuys/Scripts/Core/FeedbackEffects.cs` | Partículas locales de saltos, impactos, agua y celebraciones. |
| `Assets/SoftwareGuys/Scripts/Core/GameRules.cs` | Validaciones compartidas, identificadores de aspecto y formato de tiempo. |
| `Assets/SoftwareGuys/Scripts/Core/GameSettings.cs` | ScriptableObject de movimiento, carrera, cámara y frecuencia de BIT. |
| `Assets/SoftwareGuys/Scripts/Customization/PlayerAppearance.cs` | Activa colores, emblemas, ropa y accesorios según identificadores sincronizados o de preview. |
| `Assets/SoftwareGuys/Scripts/Customization/SoftwaritoModel.cs` | Construcción de malla redondeada propia, jerarquía modular, materiales y símbolos tecnológicos. |
| `Assets/SoftwareGuys/Scripts/Education/EducationalRobotController.cs` | Renderiza BIT como pequeño Softwarito 3D en una textura para el HUD. |
| `Assets/SoftwareGuys/Scripts/Education/EducationalTipDatabase.cs` | ScriptableObject con 25 conceptos educativos en español. |
| `Assets/SoftwareGuys/Scripts/Networking/SoftwareGuysNetworkManager.cs` | Conexiones KCP, creación del estado de carrera y jugadores, mensajes de error y cierre. |
| `Assets/SoftwareGuys/Scripts/Obstacles/NetworkObstacleController.cs` | Movimientos periódicos de obstáculos con NetworkTime, plataformas y respuestas a impactos. |
| `Assets/SoftwareGuys/Scripts/Obstacles/NetworkProjectile.cs` | Trayectoria compartida de cada pelota y colisión exclusiva del servidor. |
| `Assets/SoftwareGuys/Scripts/Obstacles/ProjectilePool.cs` | Reutiliza hasta 16 pelotas de red para los cañones. |
| `Assets/SoftwareGuys/Scripts/Player/PlayerAnimationController.cs` | Parámetros Animator y animación complementaria expresiva, parpadeo y locomoción. |
| `Assets/SoftwareGuys/Scripts/Player/PlayerMovement.cs` | Entradas del cliente y simulación Rigidbody autoritativa de movimiento, saltos y gravedad. |
| `Assets/SoftwareGuys/Scripts/Player/PlayerNetworkController.cs` | Datos de jugador, solicitudes validadas de apariencia y host, checkpoints, muerte y reaparición. |
| `Assets/SoftwareGuys/Scripts/Player/SoftwaritoAnimationState.cs` | Catálogo de 23 acciones expresivas y sus identificadores Animator. |
| `Assets/SoftwareGuys/Scripts/Race/NetworkRaceManager.cs` | Estados compartidos, selección de mapa, cuenta regresiva, ganador, tiempos y regreso a sala. |
| `Assets/SoftwareGuys/Scripts/UI/CrownGraphic.cs` | Dibuja la corona del logotipo en UI sin depender de glifos de fuente. |
| `Assets/SoftwareGuys/Scripts/UI/GameUI.cs` | Menú, conexión, sala, vestidor, configuración, HUD, BIT, pausa y resultados en Canvas y TMP. |
| `Assets/SoftwareGuys/Scripts/UI/LobbyMapLabel.cs` | Actualiza mapa y cantidad de participantes en la sala. |
| `Assets/SoftwareGuys/Tests/Editor/GameRulesTests.cs` | Pruebas NUnit de validaciones, checkpoints, prefabs, recursos TMP y normales de malla. |

## Recursos principales

```text
Assets/SoftwareGuys/Scenes/
  Bootstrap.unity
  Level01_CloudCodeRace.unity
  Level02_NeonWaterChallenge.unity
Assets/SoftwareGuys/Settings/
  SO_EducationalTipDatabase.asset
  SO_GameSettings.asset
Assets/SoftwareGuys/Generated/Prefabs/
  PF_Level01.prefab
  PF_Level02.prefab
  PF_NetworkRace.prefab
  PF_PaddedBall.prefab
  PF_Player_NetworkSoftwarito.prefab
  PF_Softwarito_BYTE.prefab
  PF_Softwarito_ECHO.prefab
  PF_Softwarito_NOVA.prefab
  PF_Softwarito_PIXEL.prefab
  PF_Softwarito_Preview.prefab
Assets/SoftwareGuys/Generated/Animations/
  AC_Softwarito.controller
  ANIM_Softwarito_Accelerating.anim
  ANIM_Softwarito_Balance.anim
  ANIM_Softwarito_Braking.anim
  ANIM_Softwarito_Breathing.anim
  ANIM_Softwarito_Dance.anim
  ANIM_Softwarito_Fall.anim
  ANIM_Softwarito_FunnyIdle.anim
  ANIM_Softwarito_Hit.anim
  ANIM_Softwarito_Idle.anim
  ANIM_Softwarito_IdleFunny.anim
  ANIM_Softwarito_Jump.anim
  ANIM_Softwarito_Land.anim
  ANIM_Softwarito_LookAround.anim
  ANIM_Softwarito_Pushed.anim
  ANIM_Softwarito_Recover.anim
  ANIM_Softwarito_Respawn.anim
  ANIM_Softwarito_Run.anim
  ANIM_Softwarito_Sad.anim
  ANIM_Softwarito_Stumble.anim
  ANIM_Softwarito_Victory.anim
  ANIM_Softwarito_VictoryDance.anim
  ANIM_Softwarito_VoidDeath.anim
  ANIM_Softwarito_Walk.anim
  ANIM_Softwarito_WaterDeath.anim
  ANIM_Softwarito_Wave.anim
```

Las referencias de red se asignan en Bootstrap al componente SoftwareGuysNetworkManager. CourseBuilder referencia PF_Level01 y PF_Level02. GameUI referencia el prefab de previsualización y la base de conceptos. La ropa y los accesorios son hijos modulares del Softwarito base; no se transmiten sus mallas por la red.

No se asignan responsabilidades a los integrantes del PDF. El mapa describe componentes del software.


## Componentes de la interfaz renovada

- `Assets/SoftwareGuys/Scripts/UI/MenuButtonFeedback.cs`: estados de hover, selección y pulsación con transición de escala.
- `Assets/SoftwareGuys/Scripts/UI/FrontendBackdropGraphic.cs`: fondo degradado que conserva la visibilidad del escenario 3D y no intercepta clics.
- `Assets/SoftwareGuys/Scripts/UI/FrontendStageAnchor.cs`: mantiene las tarjetas de personaje alineadas con sus plataformas al cambiar la vista o resolución.
- `Assets/SoftwareGuys/Tests/Editor/FrontendInteractionTests.cs`: regresiones de CanvasRenderer y clic con la corona presente.
- `Assets/SoftwareGuys/Tests/Editor/FrontendTestMenu.cs`: menú Software Guys > Run Tests con exportación de informe XML.
