## Mundos diferentes, personaje y música — 7 de diciembre de 2026

El personaje y sus accesorios/collider usan escala uniforme 0,85. Isla Aventura conserva 537 m y suma 21 zonas de pinchos retráctiles; sus otras familias son mazas de péndulo y tiburones. Fábrica Lunar es un recorrido nuevo de 618 m con trazado en zigzag, bloques metálicos y torres de neón; usa pinchos laterales, prensas, rodillos, láseres, puente pulsante y ascensores. No contiene los peligros del circuito de día ni decoración tropical.

Las dos carreras tienen música propia en bucle: 60 segundos para el día y aproximadamente 70 segundos para la noche. Se añadieron diagnósticos de reproducción y salida de audio. La primera ejecución de esta versión vuelve a activar un volumen musical que estuviera en cero; después se respetan los ajustes del jugador.

Se mantienen los 40 consejos de BIT en partida, las banderas y la computadora final. El repositorio se prepara con Assets, Packages y ProjectSettings; Build y cachés permanecen locales.

---

## Consejos en carrera, más parkour y computadora de victoria — 6 de diciembre de 2026

Las 40 explicaciones educativas de BIT aparecen en pantalla durante la partida, con 10 segundos para leerlas y un saludo inicial único. Se retiró el taller y sus botones.

Ambos circuitos incluyen 42 plataformas que reemplazan los siete tramos continuos y un recorrido final de 18 plataformas separadas. La meta se extendió de 441 a 537 metros. Los caminos de equilibrio también tienen huecos. Se mantienen las banderas y las trampas. Una computadora 3D de Kenney Furniture Kit, con pantalla, teclado y ratón, representa el premio de victoria: tocar su zona final con todas las banderas activa la llegada. La posición durante el último tramo se calcula hasta la computadora.

Fuentes de las explicaciones: CONSEJOS_DE_BIT.md. Procedencia del nuevo modelo: Assets/ThirdParty/Kenney/furniture-kit/SOURCE.json y License.txt.

Las secciones siguientes son historial de versiones anteriores.

---

## Taller educativo de BIT — 6 de diciembre de 2026

BIT ahora enseña cómo hicimos el juego con 40 lecciones: 3D, mallas, texturas, materiales, programación, variables, condiciones, funciones, controles, física, animación, cámara, luces, audio, interfaz, recursos, red, pruebas y compilación. El saludo «Hola, ingeniero» aparece solo en el encabezado inicial y no se repite en el cuerpo. Después, el encabezado indica el tema. Cada mensaje sigue visible 10 segundos.

«Aprende con BIT», en el menú y la pausa, permite leer cada idea, un ejemplo del juego y una actividad. Fuentes oficiales y catálogo completo: APRENDE_CON_BIT.md.

---

## Nubes descargadas, BIT y carrera sin límite — 6 de diciembre de 2026

Los dos circuitos usan ocho texturas 2K originales del paquete Clouds with Transparency, de WickedInsignia, descargado de OpenGameArt y publicado como CC0. Se retiraron las nubes anteriores hechas con geometría. Los archivos originales, su licencia, URL y hash del ZIP están en Assets/ThirdParty/WickedInsignia/Clouds. Las texturas se renderizan sobre tarjetas transparentes bajo el recorrido, con un tinte suave en la noche.

BIT saluda «¡Hola, ingeniero!» y cada consejo permanece 10 segundos, con intervalos de 38 segundos. El cronómetro registra la marca; no hay límite de carrera antes del primer ganador. Cuando llega el primero, los demás conservan 30 segundos para completar la carrera, o se muestran resultados antes si todos llegan. No se termina una carrera sin al menos una llegada válida.

Las siguientes secciones conservan el historial de versiones anteriores.

---

## Nubes y tiburones voladores — versión actual, 6 de diciembre de 2026

Se retiraron todos los portales y el mar de ambos circuitos. Hay bancos de nubes debajo de las plataformas. Los doce tiburones por mapa cruzan de lado a lado en línea recta, con altura y profundidad constantes; el contacto derriba y lanza al personaje. Sus trayectorias quedan separadas al menos ocho metros de las banderas. Se conservaron las demás trampas, los assets descargados, los controles al inicio y BIT ocasional.

Las referencias posteriores a agua y portales pertenecen al historial de versiones anteriores.

---

## Interfaz, assets y portales - 6 de diciembre de 2026

- Marcador de carrera compacto con tarjetas claras y de color; se retiró la franja oscura que ocupaba toda la parte superior.
- Los controles aparecen durante la salida y los primeros cinco segundos de carrera. Espacio o Enter pueden ocultarlos antes, una vez iniciada la carrera. La información completa sigue disponible en Cómo jugar.
- BIT aparece a los 15 segundos durante 5,5 segundos y vuelve cada 38 segundos. Fuera de ese intervalo se ocultan tanto su tarjeta como el robot. Saluda, flota suavemente y comparte pistas alegres y explicaciones cortas sobre Unity, programación y el juego.
- Cámara más amplia: ajuste inicial de distancia mínima de 8,25 y campo de visión de 76 grados. Ambos se pueden ajustar en el menú. La cámara se recoloca al pasar por un portal para evitar atravesar el escenario con la vista. Se apartó el cartel de salida del encuadre.
- Recursos reales descargados de **Kenney UI Pack 2.0** y **Platformer Kit 4.1**, con sus licencias CC0 incluidas. Se usan en tarjetas, teclas, árboles, flores, rocas, banderas, estrellas, flechas y sierras. Los personajes Softwaritos se conservan.
- Catorce sierras móviles adicionales entre los dos circuitos. Ocho puertas de portal en Isla Aventura y seis en Fiesta Lunar, enlazadas por pares, con interior animado, efecto de partículas y protección contra bucles. Las salidas permanecen antes de las banderas y fuera del alcance de las barras giratorias.

Los archivos actuales están en GAMERFEST y el ejecutable en `Builds/Windows/SoftwareGuys`. Las capturas de esta revisión comienzan por `HUD_` dentro de `Evidence`.


## Actualización Fiesta Parkour — 4 de diciembre de 2026

- **Isla Aventura** y **Fiesta Lunar**: dos circuitos reconstruidos de unos 440 metros, con diez banderas. Tramos de salto, equilibrio, islas móviles, mazas, puertas, escalones y desafío final. Los obstáculos de cada tramo quedan separados y las zonas de reaparición están despejadas.
- Noche más clara, plataformas visibles, estrellas pequeñas, agua menos brillante y cámara inicialmente más elevada. Se retiraron los grandes aros situados en medio del recorrido.
- Rangos de avance: **Novato → Junior → Pro → Senior**. Los consejos de la carrera son pistas breves para jugar; las definiciones de programación anteriores ya no se muestran durante la partida.
- Vestidor: 12 colores, cuatro diseños (liso, rayas, lunares y dos colores), siete prendas y 12 opciones de accesorio. Incluye gorra, gorro de lana, vaquero, mago, conejo, pirata, visera y flor. Todo es gratuito y se guarda localmente.
- Cinco gestos con **1: Saludo · 2: Baile loco · 3: Robot · 4: Victoria · 5: Aplausos**. Se pueden probar con los botones del vestidor. Durante la carrera se sincronizan con los demás jugadores y se interrumpen al moverse o recibir un impacto.
- Doce tiburones caricaturescos animados por circuito: saltan cerca de los bordes y sus contactos causan un lanzamiento. Sin sangre ni desmembramientos.

Los modelos, atuendos, tiburones y poses nuevos son originales del proyecto. Las referencias a otros juegos describen el estilo buscado, sin incorporar sus archivos de personajes o animaciones.

# Estado del desarrollo

Actualizado: 3 de diciembre de 2026. Este proyecto empezó en una carpeta vacía. Se siguió el prompt aportado y se excluyó la organización del equipo del PDF, tal como pidió el usuario.

## Integrado

- Proyecto Unity 6000.3.26f1 con Mirror 96.11.6, KCP y recursos TMP incluidos.
- Menú, sala, práctica individual, selección de los dos mapas y personalización con preferencias locales.
- Cuatro Softwaritos de una familia visual propia, con casco, visor, ojos, emblemas, prendas y accesorios modulares.
- Movimiento Rigidbody del servidor, aceleración, control aéreo, saltos con buffer y coyote time, cámara local con prevención de colisiones.
- Sala para 2–4 participantes, preparados e inicio restringido al host, cuenta regresiva común y bloqueo antes de la salida.
- Dos recorridos de diez secciones, obstáculos periódicos con NetworkTime, cañones y pelotas reutilizables.
- Checkpoints consecutivos, muerte por agua o vacío, reaparición, clasificación por tramo, meta y tiempos validados por el servidor.
- Resultados, podio, celebración, participantes que no terminan y regreso a la sala para otra carrera.
- BIT 3D con 25 conceptos en ScriptableObject, sonido propio y opción para desactivarlo.
- Cuatro composiciones originales y 19 efectos, pasos y aterrizajes, AudioMixer y volúmenes independientes de música, efectos y BIT.
- Veintitrés estados expresivos conectados: idle, caminar, correr, idle divertido, respiración, mirada, saludo, aceleración, frenado, salto, caída, aterrizaje, tropiezo, equilibrio, golpe, empuje, recuperación, muerte al vacío, muerte al agua, reaparición, victoria, baile y tristeza.
- Herramientas conservadoras de generación, assets editables y compilación Windows de 64 bits.
- Documentación española y registro de licencias.

## Evidencia disponible

Se han ejecutado pruebas EditMode, conexiones reales de varias instancias sobre loopback y recorridos con controles automáticos que usan la física del juego. Los resultados exactos, fallos corregidos y límites están en REPORTE_DE_PRUEBAS.md. Las capturas de `Evidence` proceden del motor en ejecución; la pantalla de resultados de la galería usa una prueba interna de reglas, no una carrera humana.

## Trabajo restante para cumplir todo el acabado solicitado

1. **Prueba entre equipos físicos:** las conexiones locales no sustituyen una prueba LAN universitaria con latencia, firewall y desconexiones reales.
2. **Revisión artística con el usuario:** los modelos y escenarios son tridimensionales y propios, pero el acabado no se considera idéntico a las imágenes conceptuales. Falta una pasada artística más detallada en nubes, vegetación, agua, ornamentación y UI.
3. **Animación:** los 23 estados están conectados a condiciones del juego y disponen de clips y transiciones editables. Necesitan revisión humana de suavidad y expresividad. La muerte al agua usa agitación, ojos de sorpresa, desplazamiento del modelo hacia abajo y partículas; su acabado puede elaborarse más.
4. **Prendas:** sistema integrado; falta revisión exhaustiva de intersecciones en todas las combinaciones y poses.
5. **Duración y dificultad:** el controlador automático completó las pistas en tiempos menores a la duración orientativa del prompt. Falta calibración con jugadores para los objetivos de 3–5 y 4–6 minutos. Las plataformas intermitentes del mapa nocturno produjeron más caídas que el resto.
6. **Sonido:** cuatro composiciones y 19 efectos están conectados al juego, con música distinta de sala y señales de BIT, derrota y obstáculos. Falta evaluación por escucha y ajuste del balance en los equipos de la feria.
7. **Optimización:** reutilización de malla/materiales, pool de proyectiles, sombras configurables y frecuencia de mensajes limitada están implementados. No se ha certificado 60 FPS en computadoras universitarias ni ejecutado un perfil completo de CPU/GPU/red.
8. **Opcionales:** no hay campeonato, descubrimiento LAN, migración de host, predicción/reconciliación ni relay de Internet.

No se presenta esta versión como el cumplimiento final de todos los criterios artísticos y de validación. Sí contiene un juego integrado y compilable, con ambos recorridos y red real, que puede seguir modificándose desde Unity.

## Continuar

Abre Bootstrap, prueba la compilación con otra computadora, ajusta los prefabs de nivel y amplía las animaciones. Usa GUIA_DE_MODIFICACIONES.md para localizar parámetros y MAPA_DEL_PROYECTO.md para las responsabilidades de cada script. Conserva las pruebas ya realizadas y añade resultados reales, sin sustituir pendientes por aprobaciones supuestas.

## Actualización 0.1.1 de presentación

El proyecto activo y sus cambios están en la carpeta GAMERFEST solicitada. Se renovaron menú, conexión, vestidor, sala y ajustes; se corrigieron la interacción del ratón y la alineación de personajes y pedestales. Se verificó la interacción mediante el control real de Unity, además de añadir regresiones de la corona y los raycasts. El acabado puede seguir afinándose, pero el bloqueo del ratón comunicado por el usuario fue reproducido y corregido.

## Trampas y acabado visual — diciembre de 2026

Se añadieron 19 conjuntos de trampas al circuito diurno y 21 al nocturno, conservando sus diez checkpoints. Cada circuito contiene 13 paneles de nueve pinchos retráctiles; además hay barras con pinchos, mazas pendulares y pistones laterales. Los paneles avisan en ámbar durante 1,1 s y activan los pinchos durante 1,45 s en ciclos de 5,4 s, con desfases para evitar que todo se active a la vez.

Los impactos se resuelven en el servidor. Las trampas nuevas lanzan a 31–42 m/s horizontales y 14–18 m/s hacia arriba, con 1,7 s de derribo y 0,65 s de protección contra golpes repetidos. Durante el derribo el control normal no cancela el impulso. Las caídas conservan la reaparición en el checkpoint. Los valores son velocidades del juego, no distancias garantizadas: paredes, suelo y otros obstáculos afectan la trayectoria.

Las animaciones ahora interpolan poses, coordinan brazos y piernas con el desplazamiento, mantienen los pies quietos en reposo y giran el cuerpo alrededor de la cadera durante el derribo. Ropa y accesorios siguen el movimiento. Se suavizaron salto, aterrizaje, recuperación y gestos.

Los prefabs de nivel incorporan nubes redondeadas, árboles con copas curvas, islas facetadas, agua animada, flechas de recorrido, bordes de color y halos de checkpoint. El mapa nocturno añade cielo estrellado, aros y balizas de neón. Los modelos y shaders nuevos se generan dentro del proyecto, sin compras ni dependencias gráficas externas.
