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

# Actualización: nubes y tiburones voladores — 6 de diciembre de 2026

Esta revisión sustituye el mar y los portales de revisiones anteriores. Los dos circuitos flotan sobre bancos de nubes; no hay portales. Cada circuito tiene 12 tiburones que cruzan horizontalmente a altura fija, de lado a lado, y derriban y lanzan al personaje al chocar. Se conservan las plataformas, las demás trampas y los assets Kenney. Los controles aparecen al inicio y BIT aparece solo por momentos. Abre Bootstrap para jugar en Unity.

Las secciones siguientes conservan el historial del proyecto; las referencias antiguas al agua o a portales ya no describen la versión actual.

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

# Historial

## 0.1.1 — Interfaz e interacción

- Corregida la corona sin CanvasRenderer que interrumpía GraphicRaycaster y bloqueaba el ratón.
- Decoración excluida de los raycasts; clics, campos y deslizadores verificados en Unity.
- Menú renovado, botones con hover y pulsación, formularios independientes y configuración en dos paneles.
- Alineación compartida entre Softwaritos y pedestales, escenario de vestidor propio y colores de plataformas según el jugador.
- Cámara de menú más cercana y salida de carrera adelantada para evitar que el arco tape la vista.


## 0.1.0 — 3 de diciembre de 2026

- Inicio de proyecto en una carpeta vacía, usando Unity 6000.3.26f1.
- Lectura del prompt, DOCX, sus seis anexos visuales y PDF; exclusión de la organización del equipo por instrucción del usuario.
- Integración de Mirror 96.11.6 y KCP, conservando licencias y metadatos originales.
- Softwaritos modulares, cuatro colores y emblemas, tres prendas y cuatro opciones de accesorios.
- Movimiento autoritativo, cámara, estados de carrera, sala, cuenta regresiva, checkpoints, reaparición y resultados.
- Dos recorridos editables con obstáculos y reloj compartido.
- Interfaz española, vestidor, preferencias, BIT con 25 conceptos y audio original.
- Herramientas de editor, pruebas de reglas y diagnósticos de varias instancias.
- Integración de 23 acciones expresivas con el parámetro Action, avatar BIT renderizado en el HUD, cuatro composiciones y 19 efectos conectados a eventos.

Los resultados efectivos de compilación y pruebas se mantienen en REPORTE_DE_PRUEBAS.md. Este historial no equivale a una certificación de todas las funcionalidades pedidas.

## Trampas y acabado visual — diciembre de 2026

Se añadieron 19 conjuntos de trampas al circuito diurno y 21 al nocturno, conservando sus diez checkpoints. Cada circuito contiene 13 paneles de nueve pinchos retráctiles; además hay barras con pinchos, mazas pendulares y pistones laterales. Los paneles avisan en ámbar durante 1,1 s y activan los pinchos durante 1,45 s en ciclos de 5,4 s, con desfases para evitar que todo se active a la vez.

Los impactos se resuelven en el servidor. Las trampas nuevas lanzan a 31–42 m/s horizontales y 14–18 m/s hacia arriba, con 1,7 s de derribo y 0,65 s de protección contra golpes repetidos. Durante el derribo el control normal no cancela el impulso. Las caídas conservan la reaparición en el checkpoint. Los valores son velocidades del juego, no distancias garantizadas: paredes, suelo y otros obstáculos afectan la trayectoria.

Las animaciones ahora interpolan poses, coordinan brazos y piernas con el desplazamiento, mantienen los pies quietos en reposo y giran el cuerpo alrededor de la cadera durante el derribo. Ropa y accesorios siguen el movimiento. Se suavizaron salto, aterrizaje, recuperación y gestos.

Los prefabs de nivel incorporan nubes redondeadas, árboles con copas curvas, islas facetadas, agua animada, flechas de recorrido, bordes de color y halos de checkpoint. El mapa nocturno añade cielo estrellado, aros y balizas de neón. Los modelos y shaders nuevos se generan dentro del proyecto, sin compras ni dependencias gráficas externas.
