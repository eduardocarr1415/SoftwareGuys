## Salas por código en la red del celular - 9 de diciembre de 2026

- EditMode: **100/100 aprobadas**. Resultado `Evidence/Tests/lan-rooms-editmode.xml`. Se añadieron pruebas de formato de códigos, generación aleatoria, máscara de subred, compatibilidad de versión, estado de sala y serialización con Mirror.
- Menús: Crear sala pide solo el nombre. Unirse pide nombre y código. Se quitaron los campos de IP y puerto. La sala muestra el código y permite copiarlo.
- Conexión real: dos procesos se unieron desde el menú mediante búsqueda local y código. Mirror autenticó al jugador y completó las dos rondas con puntuaciones y puestos sincronizados.
- Negativos: búsqueda cancelada, código inexistente con timeout y conexión directa sin código rechazada antes de crear un jugador. Se comprobaron los mensajes de estado.
- La búsqueda usa Network Discovery de Mirror. Envía consultas al broadcast general, a los broadcasts de las interfaces activas y a loopback para las pruebas en el mismo equipo. Las respuestas solo se aceptan si coinciden el código y el protocolo.
- Un autenticador de Mirror valida código y versión en el servidor. El código es una invitación local y no sustituye un relay de Internet ni oculta las direcciones dentro del tráfico de red.
- Se verificaron los menús en capturas reales. Guía de uso incluida en la raíz del ejecutable y dentro del ZIP.
- Límites: las instancias de prueba corrieron en una sola PC. Falta la sesión física en el punto de acceso del celular. Algunos puntos de acceso aíslan a los clientes y algunos firewalls impiden el tráfico.
- Resumen sin direcciones de red: `Evidence/Tests/lan-rooms-runtime.json`. Capturas `Rooms_Create.png`, `Rooms_Join.png` y `Rooms_Host_Code.png`.

---

## Puesto visible por encima de los gorros - 8 de diciembre de 2026

- El número calcula la parte superior de la cabeza y del accesorio visible. Se coloca por encima con margen y se actualiza después de las animaciones y de la cámara.
- Tamaño visual 0,58 frente al 0,48 de la revisión anterior. Dígitos blanco celeste con emisión suave y un borde azul oscuro fino. Sin placa rectangular y sin sombras.
- Prueba en ejecución: los doce accesorios se revisaron en los dos mundos. El borde inferior del número queda a más de 0,1 unidades por encima del gorro activo. Se capturaron corona, mago y conejo de día y de noche.
- Diagnóstico completo individual con cero fallos. Resumen: `Evidence/Tests/rank-headwear-runtime.json`. No se añadió una prueba unitaria para este ajuste visual.

---

## Trampas superables y ambiente informático - 7 de diciembre de 2026

- EditMode: **85/85 aprobadas**. Resultado `Evidence/Tests/fair-course-editmode.xml`.
- Día: se retiraron los paneles antiguos y se colocaron 44 trampas sobre plataformas concretas. Sus huellas quedan dentro de la base y fuera de las zonas de bandera. Los paneles dejan un paso lateral.
- Noche: 41 placas digitales de pinchos, cuatro puertas laterales, cinco prensas, tres rodillos bajos y seis láseres. Cada trampa fija registra su plataforma de apoyo y un carril de paso. Se conservaron los tres descansos del puente y los ascensores.
- Geometría: los tests comprueban que el carril no invade el volumen de la trampa, incluido el recorrido de sus pistones. También comprueban que los paneles no sobresalen ni flotan. Los rodillos tienen menos de una unidad de altura de impacto y menos de 3,2 unidades de ancho.
- En juego: el personaje recorrió el carril lateral de una trampa en cada mapa sin golpe ni caída. Esto valida esas maniobras y no equivale a completar cada salto del circuito de principio a fin.
- Enemigos: los tres virus usan una figura de malware hecha con píxeles. Los robots malos mueven brazos y piernas durante la patrulla. Los golpes reales de ambas clases mantienen el lanzamiento y derribo.
- Puesto: número reducido al 48 % del tamaño visual anterior y sin la placa de fondo. El HUD conserva la clasificación sincronizada.
- BIT: 64 mensajes distintos y cortos sin comas. Se midieron todos en la tarjeta real del HUD y caben. El catálogo incluye Mirror, KCP, programación, redes, arte y herramientas utilizadas. Se conserva el siguiente mensaje entre rondas y partidas.
- Música: se verificó el cambio de CloudCode a **CyberNight**, nueva pista original de 80 segundos a 96 BPM. Reproducción activa y señal de audio no nula en ambos circuitos.
- Se conserva el campeonato de dos rondas, sus puntos acumulados, la reaparición inmediata y los cinco emotes equipados. La prueba de red utiliza host y cliente locales; no reemplaza una sesión en dos equipos físicos.
- Registro resumido: `Evidence/Tests/fair-course-runtime.json`. Diagnóstico final local: `fair-visual-host.log` y `fair-visual-client.log`.
- Evidencias visuales: `Fair_Trap_Lane_{0,1}.png`, `Fair_Small_Transparent_Rank_{0,1}.png`, `Fair_BIT_Mirror.png` y las capturas actuales de los enemigos. Informe completo Word/PDF actualizado y revisado en sus ocho páginas.

Las revisiones siguientes son históricas.

---

## Campeonato de dos rondas - 7 de diciembre de 2026

- EditMode: **79/79 aprobadas**, incluidas las cinco comprobaciones nuevas de puntos, desempates, equipamiento de emotes, secuencia del puente y peligros nocturnos. Resultado: `Evidence/Tests/championship-editmode.xml`.
- Reaparición: se comprueba en la misma llamada que vuelve a la bandera, sin estado de muerte, derribo ni espera de reaparición. No se bloquea el control por el filtro que evita contar dos veces la misma caída.
- Clasificación: servidor recalcula el puesto cada 0,1 segundos. Dos adelantamientos opuestos cambian el líder; los números de píxeles y el HUD usan el mismo estado sincronizado.
- Noche: 32 trampas principales (10 puertas, 8 prensas, 5 rodillos, 9 láseres) y seis patrullas adicionales (3 virus, 3 robots). Colisiones reales con virus y robot aplicaron lanzamiento y derribo. El puente avanza hacia la salida, con ciclo de 14,5 s, apoyo de 10,5 s y tres bloques de descanso permanentes.
- Campeonato: día, tabla intermedia, noche y podio por suma de puntos. La primera llegada no cierra la ronda por tiempo; se espera a todos los participantes conectados. La prueba invierte el orden de llegada en la noche y verifica el resultado acumulado.
- Emotes: doce identificadores reproducibles, selección de cinco teclas en menú, intercambio de duplicados, validación y persistencia. Poses procedurales propias, sin archivos importados de Fortnite.
- Windows: compilación correcta. Host y cliente locales verificaron el campeonato completo y la recepción de puntos y puestos; una galería individual también finalizó con cero fallos. Registros locales `championship-gallery.log`, `championship-verified-host.log` y `championship-verified-client.log`. Resumen: `Evidence/Tests/championship-runtime.json` (51 comprobaciones host y 2 del cliente). Los intentos de arranque simultáneo que agotaron el plazo no se consideran evidencia aprobada.
- Límites: los diagnósticos registran banderas desde el servidor para probar llegada y puntuación; **no acreditan una partida manual completa**. Sigue pendiente probar en dos computadoras físicas y ajustar dificultad con usuarios.
- Informe integral: `Informes/Informe_Software_Guys.docx` y `.pdf`, ocho páginas. Incluye herramientas, arquitectura, arte, física, red, enseñanza, audio, controles, distribución y licencias.

Las secciones siguientes son evidencia histórica; los requisitos sustituidos (computadora de victoria, espera de muerte, taller y mapas independientes) no describen la versión actual.

---

## Personaje, música y mundos diferentes — 7 de diciembre de 2026

- Compilación Windows: Succeeded. EditMode: 74/74 aprobadas.
- Personaje: escala uniforme 0,85 en los prefabs de jugador y apariencia, incluidos accesorios y colisión. La vista de selección mantiene su zoom de presentación.
- Día: Isla Aventura, 537 m; 21 nuevas zonas de pinchos retráctiles, para un total de 27. Mantiene mazas de péndulo y doce tiburones. Se retiraron sierras, barras giratorias y pistones laterales de este mapa.
- Noche: Fábrica Lunar, reconstruida con otra ruta de 618 m, bloques cuadrados, torres de datos y borde de neón. Tiene cinco puertas laterales con pinchos, cinco prensas, tres rodillos de pinchos, seis láseres, un puente pulsante de ocho bloques y ascensores. No tiene tiburones, mazas ni pinchos de suelo del día. Cada circuito conserva diez banderas y la computadora de victoria.
- Música: pistas originales distintas de 60 y 69,8 segundos en bucle. Se verificaron AudioSource reproduciendo, volumen y salida DSP no nula durante los dos niveles. Se añadieron precarga y prioridad para la música; la comprobación final toma varias muestras y no depende de una instantánea de audio. El primer intento diurno se conserva en IntentosFallidos.
- En ejecución: consejos de BIT dentro de la partida, salto real entre plataformas, lanzamiento por una trampa exclusiva de cada mapa y victoria mediante el trigger de la computadora, tras registrar las banderas de diagnóstico. No se afirma haber completado manualmente cada recorrido de principio a fin.
- Host y cliente locales: inicio, reglas de autoridad, emotes, apariencia, golpes, reaparición, resultados y segunda carrera. La prueba en dos equipos físicos sigue pendiente.
- Evidencias: distinct-worlds-editmode.xml y distinct-worlds-{gallery,host,client}.log. Capturas World_Day_Overview.png, World_Night_Overview.png y World_Small_Player_{0,1}.png.

---

## Pruebas: consejos en partida, plataformas separadas y computadora de victoria — 6 de diciembre de 2026

- Windows: Succeeded. EditMode: 71/71 aprobadas.
- Interfaz: retirados el taller y sus botones. Las 40 explicaciones aparecen en el recuadro de BIT mientras se juega; se comprobó que todas caben. Capturas reales de 3D, programación y gravedad: Evidence/BIT_InGame_{1,6,11}.png. Se conserva la lectura de diez segundos y el saludo inicial único.
- Geometría: ambos mapas incluyen 42 plataformas que sustituyen los siete tramos continuos y 18 plataformas en el tramo final. Las pruebas usan los tamaños y transformaciones de los colliders para comprobar huecos abiertos; no hay suelo escondido bajo los saltos finales. La llegada está en z=537.
- Física en ejecución: se hizo un salto real y se verificó el aterrizaje en la plataforma siguiente, en los dos niveles. Esto comprueba ese salto; no equivale a terminar a mano todo el circuito.
- Computadora: se verificó su modelo descargado. Tocar la zona de llegada sin banderas no gana; tocarla con todas las banderas registradas activa la victoria, en ambos mapas. Las banderas de esa prueba se registran por diagnóstico para comprobar la regla de llegada.
- Host y cliente locales: inicio, autoridad, emotes, colores, derribo, reaparición, resultados y segunda carrera verificados. La prueba final se inició con el host ya escuchando. El primer arranque simultáneo agotó el plazo de conexión y quedó conservado en IntentosFallidos. No sustituye una prueba LAN en dos computadoras físicas.
- Se corrigieron dos comprobaciones de prefabs sin escena: cálculo de bounds de colliders e inclusión de padres inactivos. Los XML iniciales se conservan en Evidence/Tests/IntentosFallidos.
- Evidencias: Evidence/Tests/parkour-computer-editmode.xml, parkour-computer-{gallery,host,client}.log; Evidence/Parkour_Final_{Play,Path}_{0,1}.png y Victory_Computer_{0,1}.png.

---

## Pruebas del taller educativo de BIT — 6 de diciembre de 2026

- Windows: compilación Succeeded. EditMode: 69/69 aprobadas.
- Catálogo: 40 mensajes distintos de hasta 99 caracteres, con ejemplo del proyecto y una actividad en cada tarjeta. Se revisaron conceptos con documentación oficial de Unity, Microsoft y Mirror; catálogo y fuentes en APRENDE_CON_BIT.md.
- Saludo: una sola aparición de «Hola, ingeniero» en la primera intervención; el cuerpo explica Unity. Los encabezados siguientes muestran el tema, incluso después de recorrer todo el catálogo.
- Ejecución real: las 40 tarjetas caben sin desbordamiento. Botones de siguiente, anterior y volver probados con sus eventos de interfaz. Capturas reales de Unity, 3D, programación y gravedad.
- Se conserva la duración de lectura de 10 segundos, el intervalo de 38 segundos y la opción para desactivar las apariciones. El taller manual permanece disponible.
- Los dos mapas se ejecutaron con sus nubes descargadas, tiburones y sierras; la galería verificó sus trayectorias y colisiones. No se modificaron las reglas de red ni el final de la carrera sin límite antes del ganador.
- Evidencias: Evidence/Tests/bit-learning-editmode.xml, bit-learning-gallery.log; Evidence/BIT_Learning_{0,1,6,11}.png y BIT_Ingeniero_Extended.png.

---

## Pruebas: nubes descargadas, BIT y carrera sin límite — 6 de diciembre de 2026

- Compilación de Windows: Succeeded.
- EditMode: 69/69 aprobadas. Los dos mapas usan las texturas originales descargadas; cada nube referencia un PNG de WickedInsignia, permanece debajo del recorrido y no usa las esferas anteriores.
- Se verificó por hash el ZIP de origen y se compararon los ocho PNG importados byte por byte con el archivo original.
- BIT muestra «¡Hola, ingeniero!» y el consejo sigue visible después de ocho segundos de lectura, dentro de su intervalo de diez segundos. Se oculta después.
- Host y cliente locales: al forzar un plazo antiguo vencido, la carrera sigue activa si no hay ganador; tampoco termina al comprobar llegadas vacías. Se mantienen las validaciones de banderas, emotes, colores, derribo, reaparición y segunda carrera. No sustituye una prueba LAN en dos equipos físicos.
- Ambos mapas: tiburones en línea recta y contacto real que lanza al personaje, sierras funcionales, sin mar ni portales.
- Capturas reales: Evidence/RealCloud_Game_0.png, RealCloud_Game_1.png, RealCloud_Course_0.png, RealCloud_Course_1.png y BIT_Ingeniero_Extended.png.
- Evidencias: Evidence/Tests/real-clouds-editmode.xml y real-clouds-{host,client,gallery}.log.

---

## Pruebas de nubes y tiburones voladores — 6 de diciembre de 2026

- Compilación de Windows: Succeeded.
- EditMode: 68/68 pruebas aprobadas. Comprueban ausencia de mar y portales, nubes debajo del recorrido, doce tiburones por mapa, trayectoria horizontal de ida y vuelta y separación de las banderas.
- Ejecución real de ambos mapas: la altura y la profundidad del tiburón permanecen constantes; los contactos reales del collider derriban y lanzan al jugador. Las sierras descargadas conservan su colisión.
- Se verificaron controles al inicio, BIT ocasional y ausencia de paneles vacíos.
- Host y cliente locales: inicio sincronizado, cinco emotes, colores, derribo, reaparición, resultados y segunda carrera; sin fallos en estos diagnósticos. No sustituye una prueba LAN en dos equipos físicos.
- Capturas reales: Evidence/Cloud_Course_0.png, Cloud_Course_1.png, Cloud_Flying_Shark_0.png y Cloud_Flying_Shark_1.png.
- Evidencia automatizada: Evidence/Tests/cloud-flight-editmode.xml y cloud-flight-{host,client,gallery}.log.

---

# Reporte de pruebas

Fecha: 3 de diciembre de 2026. Entorno: Unity 6000.3.26f1, Windows x86_64, Mirror 96.11.6 y KCP. Las pruebas de red usan procesos reales del ejecutable en la misma computadora, con IP 127.0.0.1.

## Pruebas de Unity

Regresión de interfaz anterior: **29 aprobadas, 0 fallidas, 0 omitidas**. XML: `Evidence/Tests/ui-update-editmode.xml`. Incluye los 27 casos previos y dos regresiones de interfaz; la comprobación del clic entra en Play para renderizar el Canvas.

Se comprueban orden y límites de checkpoints, nombres, IP y puerto, rechazo de entradas no finitas o fuera de magnitud, identificadores de aspecto, cantidad de conceptos de BIT, recursos TMP, autoridad del transform del prefab, Rigidbody y movimiento, checkpoints y meta de ambos niveles, orientación exterior de las normales de malla y existencia de clips editables para las acciones expresivas.

Estas pruebas no sustituyen jugar ni revisar visualmente la interfaz.

## Red

Ejecuciones previas de host más un cliente y host más tres clientes: conexión, preparado, cuenta regresiva e inicio sincronizados, registro de cuatro apariencias diferentes en la sala de cuatro, rechazo de salto de checkpoint y llegada sin progreso, muerte/reaparición en checkpoint, clasificación ordenada, regreso a sala y segunda carrera aprobados en los logs correspondientes.

Las llamadas internas usadas para probar meta y resultados recorren la lógica del servidor sin simular físicamente toda la pista. Se distinguen de las pruebas siguientes.

La compilación de entrega se probó nuevamente con la siguiente matriz. Todos los participantes son procesos independientes y las conexiones usan KCP real sobre loopback.

| Sesión | Mapa | Inicio común | Apariencias | Reglas y reaparición | Resultados, sala y nueva carrera |
|---|---|---|---|---|---|
| Host + 1 cliente | Cloud Code Race | Aprobado en ambos procesos | Identificadores 0 y 1 | Aprobado en servidor | Aprobado |
| Host + 2 clientes | Neon Water Challenge | Aprobado en tres procesos | Identificadores 0, 1 y 2 | Aprobado en servidor | Aprobado |
| Host + 3 clientes | Cloud Code Race | Aprobado en cuatro procesos | Identificadores 0, 1, 2 y 3 | Aprobado en servidor | Aprobado |

Los clientes también intentaron cambiar de mapa e iniciar antes de prepararse: el servidor rechazó sus permisos y la sala permaneció sin cambios. Las pruebas ampliadas verifican empuje, recuperación, muerte al vacío y muerte al agua. Los archivos `final-host*.log` y `final-client*.log` se conservan en `Evidence/Tests`.

En una repetición de la sesión de tres participantes, al lanzar todos los procesos simultáneamente, un cliente no conectó, el host agotó la espera de participantes y otro diagnóstico lanzó una excepción al cerrarse el host. Ese intento se registra como **fallido**, conservado en `Evidence/Tests/IntentosFallidos`. Se añadió una comprobación nula en la espera del diagnóstico y se repitió arrancando primero el servidor: **aprobado**. Los nueve logs de las sesiones aceptadas no contienen marcadores de fallo ni excepciones. No se atribuye ese intento a una prueba LAN física ni se elimina su evidencia.

## Recorridos con física y entradas

| Circuito | Resultado observado | Tiempo del servidor | Caídas | Alcance |
|---|---|---|---|---|
| Cloud Code Race | Llegada válida tras los diez checkpoints en orden | 41,76 s | 0 | Control automático con movimiento y saltos; sin teletransportar ni asignar checkpoints |
| Neon Water Challenge | Llegada válida tras los diez checkpoints en orden | 86,27 s | 12 | Misma física; las caídas activaron reaparición normal |

Logs: `Evidence/Tests/run-day.log` y `run-night.log`. Se ejecutaron con los estados animados y el audio ampliados. Después se corrigió la selección de animación de muerte del trigger diurno y la espera de desconexión del diagnóstico, sin cambiar distancias ni reglas de movimiento. Son ejecuciones concretas de un controlador automático sencillo, no medidas de duración con personas ni aprobación de la dificultad. Los tiempos orientativos del prompt necesitan calibración adicional.

## Visual

Se generaron y revisaron seis capturas reales desde el motor: menú, vestidor, sala, carrera diurna, resultados y carrera nocturna. Se detectaron y corrigieron texto invertido en carteles, glifos de corona/indicador no disponibles, recursos TMP ausentes en el primer build, shader de partículas eliminado por stripping y cielo diurno presente en el mapa nocturno. El podio se incorporó tras revisar la captura de resultados.

Las capturas finales están en `Evidence`. Las imágenes conceptuales de los anexos y la hoja generada no se presentan como capturas del juego.

## Fallos encontrados durante el desarrollo

- Módulos Terrain, Physics2D y UnityWebRequest requeridos por componentes incluidos en Mirror: habilitados en el manifest, sin editar Mirror.
- Recursos TMP ausentes en la primera compilación: incorporados desde los recursos oficiales del paquete UGUI.
- Efecto de partículas con shader no incluido en el ejecutable: se añadió fallback a un shader utilizado por el juego.
- Una excepción del Reset de NetworkTransform al añadirlo programáticamente en editor: el prefab conserva target explícito y dirección ServerToClient, verificados por pruebas y ejecución.

Los primeros builds con estos fallos no se consideran versiones de entrega validadas.

## Pendientes

- Conexión entre dos computadoras físicas, red universitaria, firewall e Internet/NAT.
- Pruebas humanas de cámara, saltos, impactos y dificultad de principio a fin.
- Todas las combinaciones de prendas y accesorios durante todas las animaciones.
- Revisión humana de las 23 acciones animadas y del acabado de la secuencia de hundimiento.
- Audio evaluado por escucha, balance de canales y efectos específicos faltantes.
- Resoluciones adicionales, rendimiento en hardware universitario y perfiles CPU/GPU/red.
- Validación de atajos y condiciones límite del recorrido con jugadores humanos.

No se inventan capturas, resultados de LAN física ni mediciones de FPS.

## Actualización de interfaz 0.1.1

La reproducción en el editor de GAMERFEST confirmó MissingComponentException en LogoCrown: al no tener CanvasRenderer, GraphicRaycaster interrumpía el procesamiento del puntero. Se añadió el componente requerido y se excluyeron los gráficos decorativos de los raycasts.

Pruebas con ratón real en Unity: abrir vestidor, seleccionar PIXEL, confirmar, abrir ajustes, arrastrar y restaurar el volumen, guardar ajustes, abrir Crear partida, editar y restaurar el nombre, crear y abandonar sala, abrir práctica, marcar preparado, iniciar la carrera y abrir la pausa. Todas esas acciones se observaron funcionando.

La primera regresión automatizada produjo 28 aprobadas y una fallida porque se intentó consultar un Canvas sin renderizar en EditMode. Se trasladó esa prueba a una secuencia que entra en Play y espera un cuadro antes de comprobar el raycast; el resultado definitivo fue **29 aprobadas y cero fallidas**, conservado en el nuevo XML. Las pruebas anteriores de red siguen registradas y no se presentan como repetidas por este rediseño.

La compilación Windows de la actualización terminó correctamente. La galería de ocho pantallas se ejecutó sin excepciones. La prueba final de host más un cliente pasó inicio sincronizado, apariencias, permisos, checkpoints, impactos, las dos muertes, reaparición, resultados, regreso a sala y segunda carrera. Logs: `Evidence/Tests/ui-host.log`, `ui-client.log` y `ui-gallery.log`. Un primer intento del script de preparación agotó sus 15 segundos antes de lanzar al cliente; se conservó en IntentosFallidos y la repetición con una espera de preparación mayor pasó.

La salida de los circuitos se adelantó cinco metros en esta actualización para dejar el arco detrás de la cámara. Los tiempos de recorrido de la tabla anterior corresponden a la posición de salida previa; no se repitieron recorridos completos como parte del rediseño de interfaz.

## Verificación de trampas y animaciones — 3 de diciembre de 2026

**38 pruebas aprobadas, cero fallidas** en `Evidence/Tests/danger-editmode.xml`: conserva las pruebas anteriores, comprueba los tiempos activos y seguros de los pinchos, la geometría de sus puntas, los cuerpos físicos de las trampas, las mallas persistidas y los diez checkpoints en ambos circuitos. El primer intento dio 36/38 porque la comprobación de cuerpos físicos excluía padres inactivos al consultar el prefab como asset; se corrigió esa consulta y se conserva el intento en `IntentosFallidos/danger-prefab-inactive.xml`.

El build Windows terminó con **Succeeded**. La sesión real de host y cliente aprobó inicio sincronizado, permisos, identidad, rechazo de checkpoints saltados y meta inválida, animaciones de golpe/recuperación, conservación del impulso durante el derribo, protección contra impactos repetidos, las dos muertes, reaparición, resultados, regreso a sala y segunda carrera. Logs: `danger-host.log` y `danger-client.log`.

La galería ejecutó ambos mapas. Al colocar al jugador dentro del volumen real de una maza, se observó activación del derribo y velocidad superior a 25 m/s en ambos circuitos. Los dos casos están registrados como PASS en `danger-gallery.log`; las capturas 15 y 16 muestran el resultado real del impacto. Las capturas 09–14 muestran el recorrido y los obstáculos desde el ejecutable. La primera galería no cerraba la carrera antes de pedir el mapa siguiente; fue corregida y repetida. Su log se conserva en IntentosFallidos, y las imágenes nocturnas finales corresponden realmente al mapa 1.

No se detectaron marcadores FAIL ni excepciones de referencia/componente en los tres logs definitivos. Estas pruebas verifican comportamiento y red local entre procesos; no equivalen a una partida en dos computadoras físicas. Los recorridos automáticos completos y sus tiempos anteriores corresponden al diseño previo. La dificultad de principio a fin con estas nuevas trampas requiere pruebas con personas.

## Fiesta Parkour — verificación del 4 de diciembre de 2026

**49 pruebas aprobadas, cero fallidas**, en `Evidence/Tests/party-editmode.xml`. Incluyen límites de nuevos colores/prendas/accesorios, los cuatro rangos, validación de cinco emotes, 25 pistas sin términos técnicos de programación, los dos mapas más largos, doce tiburones por mapa, banderas ordenadas, separación entre pinchos y reaparición, ausencia de grandes halos en el camino, persistencia de mallas, grupos de ropa/gorros sin duplicaciones y desactivación de los gorros no elegidos. Conservan además las regresiones de controles, reglas e interfaz anteriores.

La primera prueba de emotes intentaba usar Awake en EditMode y no establecía la instancia de carrera; se extrajo la validación de permisos y se comprobó su integración en la sesión de red. La primera prueba de selección de gorros usaba SendMessage en contenido de prefab inactivo y generó una aserción de Unity; se sustituyó esa invocación de prueba y se repitió. Los XML de intentos iniciales se conservan en `Evidence/Tests/IntentosFallidos`.

La revisión de capturas detectó gorros y prendas duplicados por la herencia de prefabs. Se procesa primero el prefab base y se eliminan únicamente las adiciones duplicadas de sus variantes. Las pruebas y capturas posteriores confirman un solo grupo de gorros y solo la opción seleccionada visible. También se corrigió el sentido de giro de los brazos para que el casco no oculte las manos en los gestos, y se ajustó el aplauso frente al cuerpo.

La prueba de **host y cliente locales** confirmó los cinco emotes en el jugador remoto, su color personalizado, el bloqueo de cambios de estilo durante la carrera y la cancelación del baile al moverse. Pasó además inicio sincronizado, autoridad, rechazo de salto de banderas y llegada inválida, golpes, impulso sostenido, protección ante impactos repetidos, ambas muertes, reaparición, resultados, retorno a sala y segunda carrera. Logs: `party-final-host.log` y `party-final-client.log`.

Se probó con ratón real en Unity la apertura del vestidor, selección y restauración del color, cambio a gorra, regreso al accesorio anterior, botón de Robot, confirmación, práctica, selección de Fiesta Lunar, preparado e inicio de la carrera. Las capturas del ejecutable en `Evidence/Party_*.png` muestran tres estilos de vestidor, cinco gestos, ambos recorridos, sus vistas de juego y tiburones animados. La noche mantiene su ambiente lunar con plataformas y personajes claramente más visibles.

El build Windows final terminó con **Succeeded**. Las definiciones técnicas históricas se conservan en los recursos/documentación del proyecto y no se muestran como consejos durante la carrera. Los consejos de juego provienen de `PartyTips`. Los modelos, trajes y poses son propios; no se descargaron archivos de los juegos de referencia.

Alcance: las pruebas de red se hicieron entre procesos de esta computadora, no en dos equipos físicos. Los tiempos de recorrido documentados antes pertenecen al trazado anterior. La dificultad y duración de los nuevos circuitos requieren calibración con jugadores; no se presentan las capturas de diagnóstico ni las llamadas de servidor como recorridos completos jugados. No se midió una tasa de FPS.

## Interfaz y portales - verificación del 6 de diciembre de 2026

**68 pruebas aprobadas, cero fallidas**, conservadas en `Evidence/Tests/hud-portals-editmode.xml`. Incluyen las 49 pruebas previas y 19 casos sobre la ventana de controles, aparición y ocultación de BIT, estados que no permiten portales, banderas requeridas, espera entre transportes, parejas recíprocas, posición de salidas antes de la bandera y fuera del alcance de las barras giratorias, cámara despejada al salir, presencia real de meshes Kenney dentro de ambos niveles, sprites cargados desde Resources, licencias y ausencia de gráficos decorativos que bloqueen el ratón.

La galería final del ejecutable comprobó que los controles iniciales desaparecen, que el robot y su tarjeta se muestran dentro de su intervalo y desaparecen completos al terminar. En ambos mapas se colocó al jugador en el volumen real de un portal y se verificó transporte, conservación del checkpoint y protección contra bucles. También se verificó que el contacto físico con una sierra descargada provoca derribo e impulso. Log: `hud-portals-delivery-gallery.log`. Las capturas `HUD_Controls`, `HUD_Clean`, `HUD_BIT_Happy`, `HUD_BIT_Hidden`, `HUD_Portal_Play` y `HUD_Portal_Assets` proceden del motor, no de una imagen conceptual.

La revisión visual detectó un cartel de salida delante de la cámara ampliada; se desplazó detrás del encuadre y se repitió la galería. Los árboles redondos anteriores se sustituyeron por los descargados, evitando superposiciones. Se separaron las sierras de los aros de entrada y las salidas de las barras.

El host y un cliente locales aprobaron inicio, permisos, estilos, cinco emotes, cancelación por movimiento, banderas, llegada, impactos, muertes, reaparición, resultados, regreso y segunda carrera. Además, el servidor rechazó un portal sin la bandera previa, mantuvo el avance al transportar y bloqueó el bucle; el cliente observó la posición transportada del jugador remoto. Logs definitivos: `hud-delivery-host.log` y `hud-delivery-client.log`.

La primera comprobación remota elegía el primer aro devuelto por la búsqueda de objetos, cuyo orden difería entre procesos. Se conservó ese intento en IntentosFallidos, se eligió un orden estable y se comprobó la proximidad a cualquiera de las salidas válidas durante el tiempo de portal. La repetición aprobó. No se interpreta ese fallo inicial de diagnóstico como una medición de rendimiento o de red física.

Se descargaron los dos ZIP desde los endpoints del sitio oficial de Kenney. Las licencias originales CC0 y los hashes de archivo constan en Assets/ThirdParty/Kenney. El build final terminó con Succeeded. No se modificó Mirror ni se compraron activos. Estas pruebas son entre procesos locales; quedan pendientes juego humano prolongado, calibración de dificultad y una sesión en dos computadoras físicas.
