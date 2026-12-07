## Nubes descargadas, lectura de BIT y duración de partida

- `Assets/ThirdParty/WickedInsignia/Clouds`: PNG originales descargados, licencia y procedencia.
- `Resources/RealClouds/Day` y `Night`: materiales que usan esas texturas. `CloudFlightUpgrade.PrepareCloudAssets` configura importación y materiales.
- `CloudLayer.Create` distribuye las tarjetas transparentes bajo las islas; `CloudBillboard` las orienta hacia la cámara. `Shaders/SoftCloud.shader` interpreta el alpha original. No se generan dibujos ni nuevas texturas.
- `RaceHudPolicy.TipDuration=10`: tiempo para leer cada consejo; `TipPeriod=38`: intervalo de aparición.
- `NetworkRaceManager`: `endTime=0` al empezar y sin plazo mientras no exista ganador. La primera llegada válida inicia `finishGrace` (30 segundos); las demás reglas de llegada y banderas permanecen activas. El campo legado `raceLimit` ya no se utiliza.

---

## Modificar nubes y tiburones

- `Scripts/Core/CloudLayer.cs`: bancos de nubes compartidos por los dos mapas, sin colisión y siempre bajo el recorrido.
- `Scripts/Obstacles/SharkPatrol.cs`: `speed` controla velocidad horizontal y `halfWidth` la mitad del ancho del trayecto. `PositionAt` conserva altura y profundidad; usa tiempo de red para el movimiento.
- `Editor/CloudFlightUpgrade.cs`: elimina el mar y los portales de los prefabs, configura doce tiburones y mantiene libres las banderas. Se aplica al final de BuildWindows. Es idempotente.
- `Scripts/Checkpoints/CourseTrigger.cs`: caer debajo del recorrido produce una caída y reaparición; ya no activa una muerte en agua.

Abre Bootstrap para probar el juego. Los prefabs `Generated/Prefabs/PF_Level01.prefab` y `PF_Level02.prefab` son los mapas usados en partida.

---

## Interfaz nueva y portales

`PlayfulRaceHud.cs` construye el marcador con sprites descargados de Kenney. Todo su contenido decorativo tiene raycastTarget desactivado. `RaceHudPolicy.cs` define la ventana inicial de controles y los intervalos de BIT; los mensajes cortos se encuentran en su lista Tips. `EducationalRobotController` apaga el escenario y su cámara de retrato cuando el guía está oculto.

Los niveles conservan los prefabs PF_Level01 y PF_Level02. El grupo `PortalParty_V1` añade los recursos descargados, sierras y portales, y conserva la distribución de banderas. `DownloadedAssetsUpgrade` importa sprites, asigna el atlas de Kenney y mantiene esta ampliación sin duplicarla. `Software Guys > Upgrade HUD Assets And Portals` aplica la preparación; Build Windows también la ejecuta.

`CoursePortal` enlaza destination y exitPoint. El servidor comprueba carrera activa, jugador vivo, llegada aún pendiente, bandera requerida y espera de dos segundos. El transporte no concede banderas. La posición de las salidas se mantiene al menos tres metros antes de la siguiente bandera y fuera del radio de las barras giratorias. La colisión de las sierras usa ImpactHazard; no son solo decoración. `PortalSwirl.shader` dibuja el interior luminoso de las puertas.

El ajuste `wideCameraPreset` migra la cámara una sola vez a una vista más abierta; después se respetan los controles del menú. Los materiales y mallas nuevos están en `Generated/PortalParty`. Copia anterior a estos cambios: `.internal/hud-portals-before`.

## Edición de Fiesta Parkour

Los circuitos actuales están en `Assets/SoftwareGuys/Generated/Prefabs/PF_Level01.prefab` y `PF_Level02.prefab`. El grupo `PartyParkour_V1` contiene la distribución nueva. Los dos prefabs conservan sus GUID para que Bootstrap mantenga sus referencias. Las escenas originales de nivel son instantáneas de la versión anterior; para jugar y comprobar la versión actual, abre **Bootstrap**.

`Software Guys > Upgrade Party Parkour` prepara los recursos, amplía los personajes y genera los mapas si no tienen la marca de esta revisión. El build Windows también ejecuta esa preparación. Una vez generados, mantiene las modificaciones que hagas al trazado. La copia anterior a esta revisión está en `.internal/parkour-before`.

- `PartyParkourUpgrade.cs`: distribución por tramos, longitud, carteles, colores y decoración.
- `SharkPatrol.cs`: salto, fase y movimiento de cola; el contacto se resuelve mediante ImpactHazard en el servidor.
- `PartyCosmetics.cs`: geometría de los accesorios y prendas. El prefab base se procesa antes que sus variantes para evitar grupos duplicados.
- `PartyOutfit.shader`: liso, rayas, lunares y dos colores; PlayerAppearance aplica color y diseño sin modificar materiales compartidos entre jugadores.
- `GameRules.cs`: catálogo de prendas, colores, gorros, nombres de mapas, rangos y validación de índices.
- `PlayerNetworkController`: comandos validados de personalización y emotes, con tiempo compartido, pausa entre gestos y bloqueo al estar derribado.
- `PlayerAnimationController`: cinco poses animadas, interpolación y acompañamiento de ropa y accesorios.
- `PartyTips.cs`: pistas infantiles que aparecen durante la carrera. EducationalTipDatabase conserva el recurso histórico para el proyecto, pero sus conceptos técnicos no se muestran en el juego.

# Guía de modificaciones

Todas las rutas de esta guía son relativas a la raíz del proyecto. Guarda la escena y una copia del recurso antes de cambiarlo. Conserva los `.meta`: Unity los usa para mantener las referencias.

## Flujo seguro de edición

1. Abre Unity 6000.3.26f1 y `Assets/SoftwareGuys/Scenes/Bootstrap.unity`.
2. Localiza el recurso indicado en la tabla y selecciónalo en Project o Hierarchy.
3. Cambia sus propiedades en el Inspector; para prefabs, ábrelos en Prefab Mode.
4. Guarda, ejecuta Play y comprueba el comportamiento. Las modificaciones realizadas durante Play normalmente se descartan al detenerlo.
5. Repite en host y cliente cuando afectes red, colisiones o apariencia. Después usa **Software Guys > Validate Project** y **Build Windows**.

Los archivos en `Generated` están separados del código y las referencias. Los menús de generación conservan los assets existentes. Los prefabs se pueden editar directamente; para experimentar, duplícalos fuera de Generated y cambia la referencia correspondiente en Bootstrap. No borres prefabs o escenas para forzar una regeneración sin conservar una copia.

## Softwaritos

Modelo visual base: `Assets/SoftwareGuys/Generated/Prefabs/PF_Softwarito_Preview.prefab`. El jugador de red es una variante: `Assets/SoftwareGuys/Generated/Prefabs/PF_Player_NetworkSoftwarito.prefab`. Los cambios heredados del prefab base llegan al jugador salvo propiedades sobrescritas.

| Elemento | Archivo y ubicación exacta | Cómo modificarlo |
|---|---|---|
| Cuerpo base | Prefab Preview, `Model/Body` | Ajusta escala y posición de la malla. Mantén espacio para brazos y ropa. La generación original está en `Scripts/Customization/SoftwaritoModel.cs`, método `Create`. |
| Forma suave | `Generated/Models/MDL_Softwarito_RoundedShell.asset`; `SoftwaritoModel.RoundedMesh` | La malla compartida usa 16 anillos, 24 segmentos y exponente .48. Para sustituirla, asigna tu nueva malla a MeshFilter; cambiar el generador no sobrescribe el asset existente. |
| Cabeza y casco | Preview, `Model/Head/HelmetShell`, `HelmetCrown`, `FaceRim` | Cambia proporciones y materiales; el visor debe permanecer delante de la cabeza. |
| Ojos | Preview, `Model/Head/LeftEye` y `RightEye` | Ajusta posición o material. PlayerAnimationController controla escala y parpadeo en LateUpdate; modifica allí las expresiones. |
| Visor | Preview, `Model/Head/FaceDisplay`; material `Generated/Materials/MAT_FaceDisplay.mat` | Ajusta color oscuro y suavidad sin ocultar los ojos. |
| Colores de personajes | `Scripts/Core/GameRules.cs`, `CharacterColors`; `Scripts/Customization/PlayerAppearance.cs` | Cambia la paleta compartida y comprueba UI y materiales. Los colores de aspecto se asignan por identificador al ejecutar. |
| Símbolos del pecho | Preview, `ChestSymbol/Symbol_NOVA`, `Symbol_PIXEL`, `Symbol_BYTE`, `Symbol_ECHO` | Cada grupo contiene piezas editables. PlayerAppearance activa solo el símbolo seleccionado. |
| Manos y botas | Preview, `Model/LeftArm/Glove`, `RightArm/Glove`, `LeftLeg/Boot`, `RightLeg/Boot` | Ajusta formas y materiales manteniendo la cápsula física independiente. |
| Prendas | Preview, `Clothing/EngineerVest`, `ProgrammerHoodie` | La prenda se selecciona por índice: 0 clásico, 1 ingeniero, 2 programador. No cambies el collider del jugador al cambiar ropa. |
| Audífonos | Preview, `AccessorySockets/HeadSocket` | Edita banda y copas. Se activa con accesorio 1. |
| Mochila | Preview, `AccessorySockets/BackSocket` | Ajusta panel y cuerpo. Se activa con accesorio 2. |
| Corona | Preview, `AccessorySockets/Crown` | Ajusta banda y puntas. Se activa con accesorio 3. |
| Animaciones | `Generated/Animations/AC_Softwarito.controller` y archivos `ANIM_Softwarito_*.anim` | Modifica clips y transiciones en Animator. El parámetro Action corresponde a `Scripts/Player/SoftwaritoAnimationState.cs`. El pase final procedural está en `PlayerAnimationController.SelectState` y `AnimatePose`; coordina ambos sistemas. |
| Vestidor | `Scripts/UI/GameUI.cs`, `BuildWardrobe`, `CreatePreviews`, `SetAppearance` | Cambia tarjetas, selección, rotación y previsualización. La apariencia se guarda con PlayerPrefs y se solicita al servidor en sala. |

### Agregar un personaje

1. Duplica una variante visual conservando proporciones, jerarquía y Animator.
2. Añade nombre y color a `GameRules.CharacterNames` y `CharacterColors`.
3. Actualiza `CharacterCount`, validación `ValidAppearance`, claves de selección de `GameUI` y activación de símbolos en PlayerAppearance. Actualmente están preparados para cuatro y deben ampliarse de manera coordinada.
4. Añade el grupo `ChestSymbol/Symbol_NOMBRE` al prefab base y actualiza el listado del vestidor.
5. Prueba identificadores inválidos y conexión con la misma versión del juego en todos los equipos. No añadas ventajas físicas por aspecto.

### Agregar una prenda

1. Crea la malla como hija de `Clothing` en el prefab base.
2. Ajusta su tamaño para que no atraviese el torso, incluso al correr, caer y celebrar.
3. Añade el nombre a `GameRules.OutfitNames`, amplía la validación de índices y el ciclo de selección en `GameUI.BuildWardrobe`.
4. Activa el grupo correspondiente desde `PlayerAppearance.Update`. Solo se transmite su índice.

### Agregar un accesorio

1. Coloca el recurso bajo el socket apropiado sin duplicar el personaje completo.
2. Añade su nombre a `AccessoryNames`, amplía `AccessoryCount`, `ValidAppearance` y el ciclo del vestidor.
3. Añade la activación en PlayerAppearance y comprueba que sea compatible con casco y prendas.
4. Prueba la selección desde dos clientes y guarda las preferencias. Todos deben tener el mismo catálogo.

## Movimiento, carrera y niveles

| Cambio | Ruta, componente y parámetro |
|---|---|
| Velocidad | `Assets/SoftwareGuys/Settings/SO_GameSettings.asset`, `GameSettings.speed`. Simulada por `PlayerMovement.FixedUpdate`. |
| Aceleración y control aéreo | Mismo asset, `acceleration`, `airControl`. |
| Salto y gravedad | Mismo asset, `jumpSpeed`, `gravity`, `coyoteTime`, `jumpBuffer`. Prueba distancias después de cambiarlos. |
| Cámara | `Scripts/Camera/PlayerCameraController.cs`; preferencias `sensitivity` y `distance` del menú Configuración. `Yaw`, `pitch` y SphereCast controlan giro y colisiones. |
| Fuerza de impactos | Prefabs de nivel, componente `NetworkObstacleController.impact`. |
| Velocidad de obstáculos | Mismo componente, `speed`, `distance`, `axis`, `offset`, `kind`. Usa valores idénticos en todos los equipos. |
| Dificultad | Tamaños, separación y velocidades en los prefabs de nivel. `CourseBuilder.sectionLength` y `trackWidth` son parámetros del generador, no una sustitución automática de los prefabs ya horneados. |
| Checkpoints | `Generated/Prefabs/PF_Level01.prefab` o `PF_Level02.prefab`, objetos `Checkpoint_0` a `Checkpoint_9`, componente `CourseTrigger` con `kind=Checkpoint` e índices consecutivos desde cero. |
| Reaparición | `SO_GameSettings.asset`, `respawnDelay`; lógica en `PlayerNetworkController.Die` y `Update`. La posición se toma del checkpoint, con un metro adicional para el jugador. |
| Meta | Prefab de nivel, `FinishLine_Trigger`, `CourseTrigger.kind=Finish`. Debe quedar después del último checkpoint. |
| Mapa diurno | `Generated/Prefabs/PF_Level01.prefab`. Abre Prefab Mode y edita los grupos de secciones, plataformas, islas y obstáculos. |
| Mapa nocturno | `Generated/Prefabs/PF_Level02.prefab`. Incluye agua, obstáculos intermitentes, cañones y elevación final. |
| Iluminación y cielo | Bootstrap `Sun`, `Main Camera`; ajustes diurno/nocturno en `CourseBuilder.Show`. |
| Agua y vacío | Prefab de nivel, `WaterDeathZone`, `CourseTrigger.kind=Death`. La posición inferior a -5 también dispara muerte. |
| Pelotas y pool | Bootstrap `ProjectilePool.projectilePrefab`; `Generated/Prefabs/PF_PaddedBall.prefab`; capacidad 16 en `Scripts/Obstacles/ProjectilePool.cs`. |
| Máximo de jugadores | `SO_GameSettings.asset`, `maxPlayers`, rango 2–4; Bootstrap `SoftwareGuysNetworkManager.maxConnections`. Mantén los cuatro puntos de salida. |
| IP y puerto | Campos del menú; preferencias `ip`, `port`; Bootstrap `KcpTransport.Port`, valor inicial 7777. |
| Reglas de victoria | `Scripts/Race/NetworkRaceManager.cs`, `RegisterFinish`; exige todos los checkpoints, carrera activa y llegada no registrada. |
| Cuenta regresiva | `SO_GameSettings.asset`, `countdown`; estado `Countdown` y `startTime` en NetworkRaceManager. |
| Tiempo límite y plazo final | `SO_GameSettings.asset`, `raceLimit` y `finishGrace`. |

Las escenas `Scenes/Level01_CloudCodeRace.unity` y `Scenes/Level02_NeonWaterChallenge.unity` son vistas de edición de los recorridos. El juego de Bootstrap consume los **prefabs** de nivel referenciados por CourseBuilder: edita esos prefabs para que los cambios lleguen a la partida. Si cambias una vista de escena, aplica esos cambios al prefab que utiliza Bootstrap antes de compilar.

### Agregar otro nivel

La versión actual valida dos índices de nivel. Para ampliarla:

1. Duplica un prefab de recorrido y crea sus checkpoints consecutivos, zona de muerte y meta.
2. Amplía `GameRules.LevelNames`, `CourseBuilder.levelTemplates` y su validación.
3. Actualiza `NetworkRaceManager.SelectLevel`, el selector de sala en `GameUI.BuildLobby` y cualquier array que limite el mapa a 0 o 1.
4. Referencia el nuevo prefab en CourseBuilder de Bootstrap y añade su audio/iluminación.
5. Prueba el circuito completo y la selección sincronizada con varios jugadores. No basta con crear otra escena.

## Interfaces, sonido y educación

| Cambio | Ruta y punto de edición |
|---|---|
| Menú principal | `Scripts/UI/GameUI.cs`, `BuildMenu`. Canvas con resolución base 1280×720 y anclajes normalizados. |
| Logotipo y corona | `GameUI.BuildMenu`, texto TMP `SOFTWARE GUYS`; `Scripts/UI/CrownGraphic.cs` dibuja la corona sin depender de un glifo. No hay texto incrustado en una imagen. |
| Botones y colores | `GameUI.Action`, campos `navy`, `purple`, `gold`, `cyan`. |
| Sala | `GameUI.BuildLobby`, `LobbyMapLabel`; plataformas en `CourseBuilder.BuildLobby`. |
| HUD | `GameUI.BuildHud` y sección de actualización de `hud`, `countdown`, `tip` en Update. |
| Resultados y podio | `GameUI.BuildResults`; posiciones físicas en `NetworkRaceManager.FinishRace`. |
| Configuración | `GameUI.BuildSettings`; persistencia con PlayerPrefs. No uses Time.timeScale para pausar la red. |
| Música | `Audio/Music/MUS_Menu.wav`, `MUS_Lobby.wav`, `MUS_CloudCode.wav`, `MUS_NeonWater.wav`; Bootstrap `GameAudio` referencias de AudioClip. |
| Sonidos | `Audio/SoundEffects/SFX_0.wav` a `SFX_18.wav`; `GameAudio.effects` y `Effect`. Índices 0–18: salto, checkpoint, agua, respawn, victoria, impacto, botón, paso, aterrizaje, cuenta regresiva, BIT, derrota, martillo, rodillo, trampolín, puerta, llegada, caída al vacío y preparado. Generador reproducible: `Tools/GenerateAudio.py`. |
| Mezclador | `Audio/AudioMixers/SoftwareGuys.mixer`, grupos Music y Effects. El volumen general usa AudioListener; música, efectos y BIT usan fuentes y preferencias de volumen independientes. |
| Conceptos de BIT | `Settings/SO_EducationalTipDatabase.asset`, array `tips`. Mantén al menos 25 conceptos sin convertir el juego en examen. |
| Modelo de BIT | `Scripts/Education/EducationalRobotController.cs`, `Setup`. Usa el prefab Preview a través de una cámara y textura propias, fuera del mundo jugable. |
| Pasos y aterrizajes | `Scripts/Audio/PlayerAudioController.cs`, AudioSource espacial y temporización `nextStep`. Reutiliza efectos con otro tono. |
| Frecuencia de BIT | `SO_GameSettings.asset`, `tipInterval`; duración visual en `GameUI.Update`, `tipUntil`. La activación se cambia desde Configuración. |
| Compilación | Menú Software Guys > Build Windows, implementación `Editor/SoftwareGuysProjectSetup.BuildWindows`. Salida `Builds/Windows/SoftwareGuys/SoftwareGuys.exe`. |

## Verificaciones después de editar

Ejecuta las pruebas EditMode desde Test Runner y una partida de práctica. Para cambios de red, prueba host más uno, dos y tres clientes. Revisa que el jugador no avance antes de la cuenta regresiva, que las caídas vuelvan al checkpoint y que ningún cliente pueda saltarse el orden o asignarse un resultado. Registra pruebas pendientes o fallidas en REPORTE_DE_PRUEBAS.md.

## Interfaz renovada y ratón

El menú principal se construye en `GameUI.BuildMenu`; los datos de nombre/IP/puerto están en `BuildConnection`. `Action` y `FixedAction` crean los botones; `MenuButtonFeedback` controla hover y pulsación. `FrontendBackdropGraphic` y `CrownGraphic` son decorativos y no reciben raycasts. Toda corona requiere CanvasRenderer.

`CourseBuilder.LobbyPosition` define tanto el lugar del personaje como el del pedestal. `WardrobePosition` define el centro de la plataforma grande del vestidor. Mantén esas funciones como única referencia de colocación. `FrontendStageAnchor` alinea las etiquetas con el escenario mediante la cámara.

Para verificar que no vuelva el bloqueo del ratón, usa Software Guys > Run Tests. La prueba de clic entra en Play para que Unity renderice realmente el Canvas antes del raycast. El XML queda en `Evidence/Tests/ui-update-editmode.xml`.

## Pinchos, derribos y nuevos detalles

Edita los niveles que usa el juego en `Assets/SoftwareGuys/Generated/Prefabs/PF_Level01.prefab` y `PF_Level02.prefab`. El grupo `V2_ArtAndHazards` contiene esta actualización. Las escenas de nivel originales conservan su instantánea anterior; los prefabs son la fuente de los circuitos durante la partida.

- `TimedSpikeTrap`: ciclo, aviso, duración activa y desfase.
- `ImpactHazard`: fuerza horizontal, elevación, tiempo de derribo y dirección. Las mazas son las más fuertes.
- `HazardMotion`: giro, péndulo o pistón, con tiempo compartido entre jugadores.
- `LevelMood`: cielo y ambiente del nivel. Materiales y mallas persistidos en `Generated/DangerUpdate`.
- `PlayerAnimationController`: poses interpoladas y giro visual alrededor de la cadera. Mantiene las rutas de ropa y accesorios.

`Software Guys > Upgrade Traps And Maps` añade el grupo si falta. La compilación Windows también lo comprueba. Si existe la revisión actual, conserva sus cambios; no duplica trampas en cada build. Antes de modificar esta actualización hay una copia de los prefabs y scripts previos en `.internal/danger-before`.
